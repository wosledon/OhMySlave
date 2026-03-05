namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 工具执行结果
/// </summary>
public class ToolResult
{
    public bool Success { get; set; }
    public string? Output { get; set; }
    public string? Error { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
    
    public static ToolResult Ok(string output, Dictionary<string, object>? metadata = null)
        => new() { Success = true, Output = output, Metadata = metadata };
    
    public static ToolResult Fail(string error)
        => new() { Success = false, Error = error };
}

/// <summary>
/// Agent 上下文
/// </summary>
public class AgentContext
{
    public string TaskId { get; set; } = string.Empty;
    public string AgentId { get; set; } = string.Empty;
    public string AgentName { get; set; } = string.Empty;
    public Dictionary<string, object>? Variables { get; set; }
    public IBlackboard? Blackboard { get; set; }
    public IMemoryStore? Memory { get; set; }
}

/// <summary>
/// 工具接口
/// </summary>
public interface ITool
{
    string Name { get; }
    string Description { get; }
    Task<ToolResult> ExecuteAsync(string input, AgentContext context, CancellationToken cancellationToken = default);
}

/// <summary>
/// 工具注册表
/// </summary>
public interface IToolRegistry
{
    void Register(ITool tool);
    ITool? GetTool(string name);
    List<ITool> ListTools();
    Task<ToolResult> ExecuteToolAsync(string name, string input, AgentContext context, CancellationToken cancellationToken = default);
}
