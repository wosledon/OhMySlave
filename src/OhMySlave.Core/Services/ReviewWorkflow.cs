using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 评审 - 修改循环工作流实现
/// </summary>
public class ReviewWorkflow : IReviewWorkflow
{
    public int MaxRounds { get; set; } = 3;

    private readonly IAgentOrchestratorService _orchestratorService;
    private readonly IMessageBus _messageBus;
    private readonly IRepository<AgentTask> _taskRepository;
    private readonly ILogger<ReviewWorkflow> _logger;

    public ReviewWorkflow(
        IAgentOrchestratorService orchestratorService,
        IMessageBus messageBus,
        IRepository<AgentTask> taskRepository,
        ILogger<ReviewWorkflow> logger)
    {
        _orchestratorService = orchestratorService;
        _messageBus = messageBus;
        _taskRepository = taskRepository;
        _logger = logger;
    }

    public async Task<ReviewResult> ExecuteAsync(
        string taskId,
        string content,
        ReviewCriteria criteria,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting review workflow for task {TaskId}", taskId);

        ReviewResult? lastResult = null;

        for (int round = 1; round <= MaxRounds; round++)
        {
            _logger.LogInformation("Review round {Round}/{MaxRounds} for task {TaskId}", round, MaxRounds, taskId);

            // 执行评审
            var reviewResult = await ReviewAsync(taskId, content, criteria, cancellationToken);
            
            // 正常化结果：如果分数达到最低要求，即使 LLM 返回 approved=false，也视为通过
            if (!reviewResult.Approved && reviewResult.Score >= criteria.MinScore)
            {
                reviewResult.Approved = true;
            }
            
            lastResult = reviewResult;

            // 检查是否通过
            if (reviewResult.Approved)
            {
                _logger.LogInformation("Review approved for task {TaskId} with score {Score}", taskId, reviewResult.Score);
                return reviewResult;
            }

            // 如果没有通过且还有轮次，进行修改
            if (round < MaxRounds && reviewResult.RequiredChanges.Any())
            {
                _logger.LogWarning("Review failed, requesting revisions. Required changes: {Changes}",
                    reviewResult.RequiredChanges);

                content = await ReviseAsync(taskId, content, reviewResult, cancellationToken);
            }
        }

        // 达到最大轮次仍未通过
        _logger.LogWarning("Review workflow completed without approval for task {TaskId}", taskId);
        
        // 只有在达到最大轮次且没有其他问题时，才设置最大轮次消息
        if (lastResult == null)
        {
            return new ReviewResult { Approved = false, Summary = "Max rounds reached" };
        }
        
        // 只有当结果不是由于错误（如任务未找到）时，才添加轮次信息
        // 检查摘要是否已经包含轮次或错误信息
        if (lastResult.Summary != null && 
            !lastResult.Summary.Contains("not found", StringComparison.OrdinalIgnoreCase) &&
            !lastResult.Summary.Contains("Failed to parse", StringComparison.OrdinalIgnoreCase) &&
            (string.IsNullOrEmpty(lastResult.Summary) || !lastResult.Summary.Contains("rounds", StringComparison.OrdinalIgnoreCase)))
        {
            lastResult.Summary = $"Review completed without approval after max rounds: {lastResult.Summary}";
        }
        
        return lastResult;
    }

    private async Task<ReviewResult> ReviewAsync(
        string taskId,
        string content,
        ReviewCriteria criteria,
        CancellationToken cancellationToken)
    {
        // 构建评审提示
        var prompt = $@"Please review the following content against these criteria:

Requirements:
{string.Join("\n", criteria.Requirements)}

Checkpoints:
{string.Join("\n", criteria.Checkpoints)}

Standards:
{string.Join("\n", criteria.Standards.Select(kvp => $"{kvp.Key}: {kvp.Value}"))}

Content to review:
{content}

Please provide:
1. Approval status (approved/rejected)
2. Comments
3. Required changes (if any)
4. Score (0-100)
5. Summary

Respond in JSON format:
{{
    ""approved"": true/false,
    ""comments"": [""comment1"", ""comment2""],
    ""requiredChanges"": [""change1"", ""change2""],
    ""score"": 85,
    ""summary"": ""brief summary""
}}";

        // 获取任务以找到关联的团队
        var task = await GetTaskAsync(taskId);
        if (task == null)
        {
            _logger.LogError("Task {TaskId} not found for review", taskId);
            return new ReviewResult
            {
                Approved = false,
                Summary = $"Task {taskId} not found",
                Score = 0
            };
        }

        // 使用 Reviewer Agent 执行评审 - 传递 teamId 而非 taskId
        var result = await _orchestratorService.ExecuteTaskAsync(
            task.TeamId,  // ✅ 修复：传递 teamId
            prompt,
            null,
            cancellationToken);

        // 解析评审结果
        try
        {
            var options = new System.Text.Json.JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };
            var reviewResult = System.Text.Json.JsonSerializer.Deserialize<ReviewResult>(result.Result ?? "{}", options);
            return reviewResult ?? new ReviewResult { Approved = false, Summary = "Failed to parse review" };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse review result");
            return new ReviewResult
            {
                Approved = false,
                Summary = $"Failed to parse review: {ex.Message}",
                Score = 0
            };
        }
    }

    private async Task<string> ReviseAsync(
        string taskId,
        string content,
        ReviewResult reviewResult,
        CancellationToken cancellationToken)
    {
        var prompt = $@"Please revise the content based on the following review feedback:

Original Content:
{content}

Review Comments:
{string.Join("\n", reviewResult.Comments)}

Required Changes:
{string.Join("\n", reviewResult.RequiredChanges)}

Please provide the revised content addressing all the required changes.";

        // 获取任务以找到关联的团队
        var task = await GetTaskAsync(taskId);
        if (task == null)
        {
            _logger.LogError("Task {TaskId} not found for revision", taskId);
            return content;
        }

        // 使用 Editor Agent 执行修改 - 传递 teamId 而非 taskId
        var result = await _orchestratorService.ExecuteTaskAsync(
            task.TeamId,  // ✅ 修复：传递 teamId
            prompt,
            null,
            cancellationToken);

        return result.Result ?? content;
    }

    /// <summary>
    /// 获取任务
    /// </summary>
    private async Task<AgentTask?> GetTaskAsync(string taskId)
    {
        return await _taskRepository.GetByIdAsync(taskId);
    }
}
