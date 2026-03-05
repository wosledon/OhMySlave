namespace OhMySlave.Core.Interfaces;

/// <summary>
/// Agent 编排服务接口
/// </summary>
public interface IAgentOrchestratorService
{
    /// <summary>
    /// 执行任务
    /// </summary>
    Task<ExecutionResult> ExecuteTaskAsync(
        string teamId,
        string taskDescription,
        string? userId = null,
        CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 取消正在执行的任务
    /// </summary>
    Task<bool> CancelTaskAsync(string taskId);
    
    /// <summary>
    /// 获取任务执行状态
    /// </summary>
    Task<ExecutionStatus?> GetTaskStatusAsync(string taskId);
}

/// <summary>
/// 执行结果
/// </summary>
public class ExecutionResult
{
    public string TaskId { get; set; } = string.Empty;
    public bool Success { get; set; }
    public string? Result { get; set; }
    public string? Error { get; set; }
    public double Cost { get; set; }
    public TimeSpan Duration { get; set; }
    public List<AgentExecutionStep> Steps { get; set; } = new();
}

/// <summary>
/// Agent 执行步骤
/// </summary>
public class AgentExecutionStep
{
    public int Order { get; set; }
    public string AgentId { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public string? Input { get; set; }
    public string? Output { get; set; }
    public string? Error { get; set; }
    public TimeSpan Duration { get; set; }
    public double Cost { get; set; }
    public DateTime ExecutedAt { get; set; }
}

/// <summary>
/// 执行状态
/// </summary>
public class ExecutionStatus
{
    public string TaskId { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty; // Pending, Running, Completed, Failed, Cancelled
    public int CurrentStep { get; set; }
    public int TotalSteps { get; set; }
    public string? CurrentAgentName { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
}
