using System.Collections.Concurrent;
using System.Diagnostics;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// Agent 编排服务实现
/// </summary>
public class AgentOrchestratorService : IAgentOrchestratorService
{
    private readonly IAgentTeamService _teamService;
    private readonly ILlmClientFactory _llmClientFactory;
    private readonly IRepository<AgentTask> _taskRepository;
    private readonly IRepository<Log> _logRepository;
    private readonly IRepository<Metric> _metricRepository;
    private readonly ILogger<AgentOrchestratorService> _logger;

    // 存储正在执行的任务
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _runningTasks = new();

    public AgentOrchestratorService(
        IAgentTeamService teamService,
        ILlmClientFactory llmClientFactory,
        IRepository<AgentTask> taskRepository,
        IRepository<Log> logRepository,
        IRepository<Metric> metricRepository,
        ILogger<AgentOrchestratorService> logger)
    {
        _teamService = teamService;
        _llmClientFactory = llmClientFactory;
        _taskRepository = taskRepository;
        _logRepository = logRepository;
        _metricRepository = metricRepository;
        _logger = logger;
    }

    public async Task<ExecutionResult> ExecuteTaskAsync(
        string teamId,
        string taskDescription,
        string? userId = null,
        CancellationToken cancellationToken = default)
    {
        var stopwatch = Stopwatch.StartNew();
        
        // 加载团队和 Agents
        var team = await _teamService.GetByIdWithAgentsAsync(teamId);
        if (team == null)
            throw new ArgumentException($"Team {teamId} not found");
        
        if (team.Status != TeamStatus.Active)
            throw new InvalidOperationException($"Team {team.Name} is not active");

        // 创建任务记录
        var task = new AgentTask
        {
            TeamId = teamId,
            UserId = userId,
            Title = taskDescription.Length > 500 ? taskDescription[..500] : taskDescription,
            Description = taskDescription,
            Status = TaskStatusEnum.Processing,
            StartedAt = DateTime.UtcNow
        };
        
        await _taskRepository.AddAsync(task);
        
        var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        _runningTasks[task.Id] = cts;

        try
        {
            var result = team.WorkflowType switch
            {
                WorkflowType.Sequential => await ExecuteSequentialAsync(team, task, cts.Token),
                WorkflowType.Parallel => await ExecuteParallelAsync(team, task, cts.Token),
                WorkflowType.GroupChat => await ExecuteGroupChatAsync(team, task, cts.Token),
                _ => throw new NotSupportedException($"Workflow type {team.WorkflowType} not supported")
            };

            task.Status = result.Success ? TaskStatusEnum.Completed : TaskStatusEnum.Failed;
            task.Result = result.Result;
            task.Error = result.Error;
            task.Cost = result.Cost;
            task.CompletedAt = DateTime.UtcNow;
            
            await _taskRepository.UpdateAsync(task);
            
            // 记录指标
            await RecordMetricsAsync(teamId, result);
            
            stopwatch.Stop();
            result.Duration = stopwatch.Elapsed;
            
            _logger.LogInformation(
                "Task {TaskId} completed with status {Status} in {Duration}",
                task.Id, task.Status, result.Duration);
            
            return result;
        }
        catch (OperationCanceledException)
        {
            task.Status = TaskStatusEnum.Failed;
            task.Error = "Task cancelled";
            task.CompletedAt = DateTime.UtcNow;
            await _taskRepository.UpdateAsync(task);
            
            stopwatch.Stop();
            return new ExecutionResult
            {
                TaskId = task.Id,
                Success = false,
                Error = "Task cancelled",
                Duration = stopwatch.Elapsed
            };
        }
        catch (Exception ex)
        {
            task.Status = TaskStatusEnum.Failed;
            task.Error = ex.Message;
            task.CompletedAt = DateTime.UtcNow;
            await _taskRepository.UpdateAsync(task);
            
            _logger.LogError(ex, "Task {TaskId} failed", task.Id);
            
            stopwatch.Stop();
            return new ExecutionResult
            {
                TaskId = task.Id,
                Success = false,
                Error = ex.Message,
                Duration = stopwatch.Elapsed
            };
        }
        finally
        {
            _runningTasks.TryRemove(task.Id, out _);
        }
    }

    public async Task<bool> CancelTaskAsync(string taskId)
    {
        if (_runningTasks.TryGetValue(taskId, out var cts))
        {
            cts.Cancel();
            _logger.LogInformation("Task {TaskId} cancelled", taskId);
            return true;
        }
        return false;
    }

    public async Task<ExecutionStatus?> GetTaskStatusAsync(string taskId)
    {
        var task = await _taskRepository.GetByIdAsync(taskId);
        if (task == null)
            return null;

        return new ExecutionStatus
        {
            TaskId = task.Id,
            Status = task.Status.ToString(),
            StartedAt = task.StartedAt,
            CompletedAt = task.CompletedAt
        };
    }

    /// <summary>
    /// 顺序执行工作流
    /// </summary>
    private async Task<ExecutionResult> ExecuteSequentialAsync(
        AgentTeam team,
        AgentTask task,
        CancellationToken cancellationToken)
    {
        var result = new ExecutionResult { TaskId = task.Id };
        var context = task.Description;
        var agents = team.Agents.Where(a => a.IsActive).OrderBy(a => a.OrderIndex).ToList();

        if (!agents.Any())
            throw new InvalidOperationException($"No active agents in team {team.Name}");

        foreach (var agent in agents)
        {
            if (cancellationToken.IsCancellationRequested)
                throw new OperationCanceledException();

            var step = new AgentExecutionStep
            {
                Order = agents.IndexOf(agent) + 1,
                AgentId = agent.Id,
                AgentName = agent.Name,
                Input = context,
                ExecutedAt = DateTime.UtcNow
            };

            try
            {
                var (output, cost, duration) = await ExecuteAgentAsync(agent, context, cancellationToken);
                step.Output = output;
                step.Cost = cost;
                step.Duration = duration;
                context = output;
                result.Cost += cost;
            }
            catch (Exception ex)
            {
                step.Error = ex.Message;
                result.Error = $"Agent {agent.Name} failed: {ex.Message}";
                result.Steps.Add(step);
                return result;
            }

            result.Steps.Add(step);
            
            // 记录日志
            await _logRepository.AddAsync(new Log
            {
                TaskId = task.Id,
                Level = LogLevelEnum.Info,
                Message = $"Agent {agent.Name} completed step {step.Order}",
                Timestamp = DateTime.UtcNow
            });
        }

        result.Success = true;
        result.Result = context;
        return result;
    }

    /// <summary>
    /// 并行执行工作流
    /// </summary>
    private async Task<ExecutionResult> ExecuteParallelAsync(
        AgentTeam team,
        AgentTask task,
        CancellationToken cancellationToken)
    {
        var result = new ExecutionResult { TaskId = task.Id };
        var agents = team.Agents.Where(a => a.IsActive).ToList();

        if (!agents.Any())
            throw new InvalidOperationException($"No active agents in team {team.Name}");

        // ✅ 修复：使用线程安全的方式累加成本
        var totalCost = 0.0;
        var costLock = new object();

        var tasks = agents.Select(async agent =>
        {
            if (cancellationToken.IsCancellationRequested)
                throw new OperationCanceledException();

            var step = new AgentExecutionStep
            {
                Order = agents.IndexOf(agent) + 1,
                AgentId = agent.Id,
                AgentName = agent.Name,
                Input = task.Description,
                ExecutedAt = DateTime.UtcNow
            };

            try
            {
                var (output, cost, duration) = await ExecuteAgentAsync(agent, task.Description, cancellationToken);
                step.Output = output;
                step.Cost = cost;
                step.Duration = duration;
                
                // ✅ 修复：使用锁保护共享资源
                lock (costLock)
                {
                    totalCost += cost;
                }
            }
            catch (Exception ex)
            {
                step.Error = ex.Message;
            }

            return step;
        });

        var steps = await Task.WhenAll(tasks);
        result.Steps.AddRange(steps);

        // 汇总所有结果
        var outputs = steps.Where(s => s.Output != null).Select(s => s.Output).ToList();
        result.Success = outputs.Any();
        result.Result = string.Join("\n\n---\n\n", outputs);
        result.Cost = totalCost; // ✅ 修复：设置总成本

        if (steps.Any(s => s.Error != null))
        {
            result.Error = $"Some agents failed: {string.Join(", ", steps.Where(s => s.Error != null).Select(s => $"{s.AgentName}: {s.Error}"))}";
        }

        return result;
    }

    /// <summary>
    /// 群聊执行工作流
    /// </summary>
    private async Task<ExecutionResult> ExecuteGroupChatAsync(
        AgentTeam team,
        AgentTask task,
        CancellationToken cancellationToken)
    {
        var result = new ExecutionResult { TaskId = task.Id };
        var agents = team.Agents.Where(a => a.IsActive).OrderBy(a => a.OrderIndex).ToList();

        if (!agents.Any())
            throw new InvalidOperationException($"No active agents in team {team.Name}");

        // 构建对话历史
        var messages = new List<ChatMessage>
        {
            ChatMessage.System($"You are in a group chat with the following agents: {string.Join(", ", agents.Select(a => $"{a.Name} ({a.Role})"))}. Collaborate to complete the task.")
        };

        // 添加用户任务
        messages.Add(ChatMessage.User(task.Description));

        var maxRounds = 5; // 最大对话轮数
        for (int round = 0; round < maxRounds; round++)
        {
            if (cancellationToken.IsCancellationRequested)
                throw new OperationCanceledException();

            foreach (var agent in agents)
            {
                var step = new AgentExecutionStep
                {
                    Order = result.Steps.Count + 1,
                    AgentId = agent.Id,
                    AgentName = agent.Name,
                    ExecutedAt = DateTime.UtcNow
                };

                try
                {
                    var (output, cost, duration) = await ExecuteAgentAsync(agent, messages, cancellationToken);
                    step.Output = output;
                    step.Cost = cost;
                    step.Duration = duration;
                    result.Cost += cost;
                    
                    messages.Add(ChatMessage.Assistant($"[{agent.Name}]: {output}"));
                    
                    // 检查是否完成任务
                    if (output.Contains("TASK_COMPLETE") || output.Contains("任务完成"))
                    {
                        result.Success = true;
                        result.Result = output;
                        result.Steps.Add(step);
                        return result;
                    }
                }
                catch (Exception ex)
                {
                    step.Error = ex.Message;
                    result.Steps.Add(step);
                    result.Error = $"Agent {agent.Name} failed: {ex.Message}";
                    return result;
                }

                result.Steps.Add(step);
            }
        }

        // 返回最后的对话总结
        result.Success = true;
        result.Result = string.Join("\n", messages.Where(m => m.Role == "assistant").Select(m => m.Content));
        return result;
    }

    /// <summary>
    /// 执行单个 Agent
    /// </summary>
    private async Task<(string output, double cost, TimeSpan duration)> ExecuteAgentAsync(
        Agent agent,
        string input,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        var llmClient = await _llmClientFactory.CreateClientAsync(agent.LlmProviderId, cancellationToken);

        var messages = new List<ChatMessage>();

        if (!string.IsNullOrEmpty(agent.SystemPrompt))
            messages.Add(ChatMessage.System(agent.SystemPrompt));

        messages.Add(ChatMessage.User(input));

        var request = new LlmRequest
        {
            Model = agent.ModelName,
            Messages = messages,
            Temperature = agent.Temperature,
            MaxTokens = agent.MaxTokens
        };

        var response = await llmClient.ChatAsync(request, cancellationToken);

        stopwatch.Stop();
        return (response.Content, response.Cost, stopwatch.Elapsed);
    }

    /// <summary>
    /// 执行单个 Agent（带对话历史）
    /// </summary>
    private async Task<(string output, double cost, TimeSpan duration)> ExecuteAgentAsync(
        Agent agent,
        List<ChatMessage> messages,
        CancellationToken cancellationToken)
    {
        var stopwatch = Stopwatch.StartNew();

        var llmClient = await _llmClientFactory.CreateClientAsync(agent.LlmProviderId, cancellationToken);
        
        var request = new LlmRequest
        {
            Model = agent.ModelName,
            Messages = messages,
            Temperature = agent.Temperature,
            MaxTokens = agent.MaxTokens
        };

        var response = await llmClient.ChatAsync(request, cancellationToken);
        
        stopwatch.Stop();
        return (response.Content, response.Cost, stopwatch.Elapsed);
    }

    /// <summary>
    /// 记录指标
    /// </summary>
    private async Task RecordMetricsAsync(string teamId, ExecutionResult result)
    {
        var metrics = new List<Metric>
        {
            new()
            {
                TeamId = teamId,
                MetricType = "task_duration",
                Value = result.Duration.TotalSeconds,
                RecordedAt = DateTime.UtcNow,
                Metadata = System.Text.Json.JsonSerializer.Serialize(new { taskId = result.TaskId })
            },
            new()
            {
                TeamId = teamId,
                MetricType = "task_cost",
                Value = result.Cost,
                RecordedAt = DateTime.UtcNow,
                Metadata = System.Text.Json.JsonSerializer.Serialize(new { taskId = result.TaskId })
            },
            new()
            {
                TeamId = teamId,
                MetricType = "agent_steps",
                Value = result.Steps.Count,
                RecordedAt = DateTime.UtcNow,
                Metadata = System.Text.Json.JsonSerializer.Serialize(new { taskId = result.TaskId })
            }
        };

        foreach (var metric in metrics)
        {
            await _metricRepository.AddAsync(metric);
        }
    }
}
