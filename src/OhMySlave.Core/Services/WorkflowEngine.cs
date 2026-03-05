using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 图工作流引擎接口
/// </summary>
public interface IWorkflowEngine
{
    Task<WorkflowExecutionContext> ExecuteAsync(
        WorkflowGraph graph,
        string taskId,
        Dictionary<string, object>? inputData = null,
        CancellationToken cancellationToken = default);
    
    Task<WorkflowExecutionContext> GetStatusAsync(string taskId);
    Task CancelAsync(string taskId);
}

/// <summary>
/// 图工作流引擎实现
/// </summary>
public class WorkflowEngine : IWorkflowEngine
{
    private readonly IAgentOrchestratorService _orchestratorService;
    private readonly IToolRegistry _toolRegistry;
    private readonly ILogger<WorkflowEngine> _logger;
    
    private readonly ConcurrentDictionary<string, WorkflowExecutionContext> _runningWorkflows = new();
    private readonly ConcurrentDictionary<string, CancellationTokenSource> _cancellationTokens = new();

    public WorkflowEngine(
        IAgentOrchestratorService orchestratorService,
        IToolRegistry toolRegistry,
        ILogger<WorkflowEngine> logger)
    {
        _orchestratorService = orchestratorService;
        _toolRegistry = toolRegistry;
        _logger = logger;
    }

    public async Task<WorkflowExecutionContext> ExecuteAsync(
        WorkflowGraph graph,
        string taskId,
        Dictionary<string, object>? inputData = null,
        CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Starting workflow execution: {WorkflowName} for task {TaskId}", graph.Name, taskId);

        var context = new WorkflowExecutionContext
        {
            TaskId = taskId,
            Graph = graph,
            Status = WorkflowStatus.Running,
            StartTime = DateTime.UtcNow
        };

        // 复制 graph.Variables 到上下文
        foreach (var kvp in graph.Variables)
        {
            context.Variables[kvp.Key] = kvp.Value;
        }

        if (inputData != null)
        {
            foreach (var kvp in inputData)
            {
                context.Variables[kvp.Key] = kvp.Value;
            }
        }
        
        _runningWorkflows[taskId] = context;
        _cancellationTokens[taskId] = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        
        try
        {
            var startNode = graph.GetStartNode();
            if (startNode == null)
            {
                throw new InvalidOperationException("No start node found in workflow graph");
            }
            
            await ExecuteNodeAsync(startNode, context, _cancellationTokens[taskId].Token);
            
            context.Status = WorkflowStatus.Completed;
            context.EndTime = DateTime.UtcNow;
            _logger.LogInformation("Workflow completed: {WorkflowName} for task {TaskId}", graph.Name, taskId);
        }
        catch (OperationCanceledException)
        {
            context.Status = WorkflowStatus.Cancelled;
            context.EndTime = DateTime.UtcNow;
            _logger.LogWarning("Workflow cancelled: {WorkflowName} for task {TaskId}", graph.Name, taskId);
        }
        catch (Exception ex)
        {
            context.Status = WorkflowStatus.Failed;
            context.EndTime = DateTime.UtcNow;
            _logger.LogError(ex, "Workflow failed: {WorkflowName} for task {TaskId}", graph.Name, taskId);
        }
        finally
        {
            _runningWorkflows.TryRemove(taskId, out _);
            _cancellationTokens.TryRemove(taskId, out _);
        }
        
        return context;
    }

    public Task<WorkflowExecutionContext> GetStatusAsync(string taskId)
    {
        if (_runningWorkflows.TryGetValue(taskId, out var context))
        {
            return Task.FromResult(context);
        }
        throw new KeyNotFoundException($"Workflow execution not found for task {taskId}");
    }

    public async Task CancelAsync(string taskId)
    {
        if (_cancellationTokens.TryRemove(taskId, out var cts))
        {
            cts.Cancel();
            await Task.Delay(100); // 等待取消完成
        }
    }

    private async Task ExecuteNodeAsync(
        WorkflowNode node,
        WorkflowExecutionContext context,
        CancellationToken cancellationToken)
    {
        if (cancellationToken.IsCancellationRequested)
        {
            throw new OperationCanceledException();
        }
        
        _logger.LogDebug("Executing node: {NodeName} ({NodeType})", node.Name, node.Type);
        context.ExecutedNodes.Add(node.Id);
        
        try
        {
            var result = node.Type switch
            {
                WorkflowNodeType.Agent => await ExecuteAgentNodeAsync(node, context, cancellationToken),
                WorkflowNodeType.Condition => await ExecuteConditionNodeAsync(node, context, cancellationToken),
                WorkflowNodeType.Parallel => await ExecuteParallelNodeAsync(node, context, cancellationToken),
                WorkflowNodeType.Sequence => await ExecuteSequenceNodeAsync(node, context, cancellationToken),
                WorkflowNodeType.Input => await ExecuteInputNodeAsync(node, context, cancellationToken),
                WorkflowNodeType.Output => await ExecuteOutputNodeAsync(node, context, cancellationToken),
                _ => throw new NotSupportedException($"Node type {node.Type} is not supported")
            };
            
            context.NodeResults[node.Id] = result;
            
            // 执行后继节点
            var successors = context.Graph.GetSuccessors(node.Id);
            var edges = context.Graph.GetOutgoingEdges(node.Id);
            
            foreach (var successor in successors)
            {
                var edge = edges.FirstOrDefault(e => e.To == successor.Id);
                
                // 检查边的条件
                if (edge != null && !string.IsNullOrEmpty(edge.Condition))
                {
                    if (!EvaluateCondition(edge.Condition, context))
                    {
                        continue; // 跳过不满足条件的分支
                    }
                }
                
                await ExecuteNodeAsync(successor, context, cancellationToken);
            }
        }
        catch (Exception ex)
        {
            context.ErrorNodes.Add(node.Id);
            
            if (!node.SkipOnFailure)
            {
                throw;
            }
            
            _logger.LogWarning(ex, "Node {NodeName} failed but configured to skip on failure", node.Name);
        }
    }

    private async Task<object> ExecuteAgentNodeAsync(
        WorkflowNode node,
        WorkflowExecutionContext context,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(node.AgentId))
        {
            throw new InvalidOperationException($"Agent node {node.Name} has no AgentId configured");
        }

        // 准备输入
        var input = PrepareNodeInput(node, context);

        // 获取团队 ID - 从上下文变量中获取
        var teamId = context.Variables.GetValueOrDefault("teamId")?.ToString()
            ?? context.Variables.GetValueOrDefault("TeamId")?.ToString()
            ?? throw new InvalidOperationException("TeamId not found in workflow context");

        _logger.LogDebug("ExecuteAgentNodeAsync: teamId={TeamId}", teamId);

        // 执行 Agent - ✅ 修复：传递 teamId 而非 taskId
        var inputText = input?.ToString() ?? string.Empty;
        var result = await _orchestratorService.ExecuteTaskAsync(
            teamId,
            inputText,
            null,
            cancellationToken);

        _logger.LogDebug("ExecuteAgentNodeAsync: result.Success={Success}, result.Result={Result}", result.Success, result.Result);

        // 保存输出
        SaveNodeOutput(node, context, result.Result);

        return result;
    }

    private async Task<object> ExecuteConditionNodeAsync(
        WorkflowNode node,
        WorkflowExecutionContext context,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(node.Condition))
        {
            throw new InvalidOperationException($"Condition node {node.Name} has no condition configured");
        }
        
        var result = EvaluateCondition(node.Condition, context);
        return result;
    }

    private async Task<object> ExecuteParallelNodeAsync(
        WorkflowNode node,
        WorkflowExecutionContext context,
        CancellationToken cancellationToken)
    {
        var successors = context.Graph.GetSuccessors(node.Id);
        var tasks = successors.Select(s => ExecuteNodeAsync(s, context, cancellationToken));
        await Task.WhenAll(tasks);
        
        return new { Completed = true };
    }

    private async Task<object> ExecuteSequenceNodeAsync(
        WorkflowNode node,
        WorkflowExecutionContext context,
        CancellationToken cancellationToken)
    {
        var successors = context.Graph.GetSuccessors(node.Id);
        foreach (var successor in successors)
        {
            await ExecuteNodeAsync(successor, context, cancellationToken);
        }
        
        return new { Completed = true };
    }

    private async Task<object> ExecuteInputNodeAsync(
        WorkflowNode node,
        WorkflowExecutionContext context,
        CancellationToken cancellationToken)
    {
        // 输入节点从配置中获取值
        if (node.Config.TryGetValue("value", out var value))
        {
            return value;
        }
        
        if (node.Config.TryGetValue("variable", out var varName))
        {
            return context.Variables.GetValueOrDefault(varName?.ToString() ?? string.Empty);
        }
        
        return new { };
    }

    private async Task<object> ExecuteOutputNodeAsync(
        WorkflowNode node,
        WorkflowExecutionContext context,
        CancellationToken cancellationToken)
    {
        // 输出节点收集最终结果
        var output = new Dictionary<string, object>();
        
        foreach (var mapping in node.OutputMappings)
        {
            if (context.Variables.TryGetValue(mapping, out var value))
            {
                output[mapping] = value;
            }
        }
        
        return output;
    }

    private object? PrepareNodeInput(WorkflowNode node, WorkflowExecutionContext context)
    {
        if (!node.InputMappings.Any())
        {
            return null;
        }
        
        var input = new Dictionary<string, object>();
        foreach (var mapping in node.InputMappings)
        {
            // 从变量中获取
            if (context.Variables.TryGetValue(mapping, out var value))
            {
                input[mapping] = value;
            }
            
            // 从前置节点结果中获取
            if (context.NodeResults.TryGetValue(mapping, out var nodeResult))
            {
                input[mapping] = nodeResult;
            }
        }
        
        return input;
    }

    private void SaveNodeOutput(WorkflowNode node, WorkflowExecutionContext context, object? output)
    {
        foreach (var mapping in node.OutputMappings)
        {
            context.Variables[mapping] = output ?? new { };
        }
    }

    private bool EvaluateCondition(string condition, WorkflowExecutionContext context)
    {
        // 简单的条件评估（实际项目可使用表达式引擎）
        // 支持格式：{{variable}} == value
        
        var evaluated = condition;
        foreach (var kvp in context.Variables)
        {
            evaluated = evaluated.Replace($"{{{{{kvp.Key}}}}}", kvp.Value?.ToString() ?? "null");
        }
        
        // 简单评估
        if (evaluated.Contains("=="))
        {
            var parts = evaluated.Split("==");
            return parts[0].Trim() == parts[1].Trim();
        }
        
        if (evaluated.Contains("!="))
        {
            var parts = evaluated.Split("!=");
            return parts[0].Trim() != parts[1].Trim();
        }
        
        return bool.TryParse(evaluated, out var result) && result;
    }
}
