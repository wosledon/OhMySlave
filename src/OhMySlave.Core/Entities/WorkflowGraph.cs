namespace OhMySlave.Core.Entities;

/// <summary>
/// 工作流节点类型
/// </summary>
public enum WorkflowNodeType
{
    Agent,          // Agent 执行节点
    Condition,      // 条件判断节点
    Parallel,       // 并行节点
    Sequence,       // 顺序节点
    Loop,           // 循环节点
    Input,          // 输入节点
    Output          // 输出节点
}

/// <summary>
/// 工作流节点
/// </summary>
public class WorkflowNode
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public WorkflowNodeType Type { get; set; }
    public string? AgentId { get; set; }  // Agent 类型节点使用
    public string? Condition { get; set; }  // 条件类型节点使用
    public Dictionary<string, object> Config { get; set; } = new();
    public List<string> InputMappings { get; set; } = new();
    public List<string> OutputMappings { get; set; } = new();
    
    // 执行控制
    public int? MaxRetries { get; set; }
    public int? TimeoutSeconds { get; set; }
    public bool SkipOnFailure { get; set; }
}

/// <summary>
/// 工作流边
/// </summary>
public class WorkflowEdge
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string From { get; set; } = string.Empty;
    public string To { get; set; } = string.Empty;
    public string? Condition { get; set; }  // 条件表达式，为空则始终执行
    public string? Label { get; set; }  // 边的标签（用于条件分支）
}

/// <summary>
/// 工作流图
/// </summary>
public class WorkflowGraph
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<WorkflowNode> Nodes { get; set; } = new();
    public List<WorkflowEdge> Edges { get; set; } = new();
    public Dictionary<string, object> Variables { get; set; } = new();
    
    // 获取起始节点
    public WorkflowNode? GetStartNode()
    {
        var startNode = Nodes.FirstOrDefault(n => 
            !Edges.Any(e => e.To == n.Id));
        return startNode;
    }
    
    // 获取节点的输出边
    public List<WorkflowEdge> GetOutgoingEdges(string nodeId)
    {
        return Edges.Where(e => e.From == nodeId).ToList();
    }
    
    // 获取节点的后继节点
    public List<WorkflowNode> GetSuccessors(string nodeId)
    {
        var edgeIds = Edges.Where(e => e.From == nodeId).Select(e => e.To);
        return Nodes.Where(n => edgeIds.Contains(n.Id)).ToList();
    }
}

/// <summary>
/// 工作流执行上下文
/// </summary>
public class WorkflowExecutionContext
{
    public string TaskId { get; set; } = string.Empty;
    public WorkflowGraph Graph { get; set; } = new();
    public Dictionary<string, object> Variables { get; set; } = new();
    public Dictionary<string, object> NodeResults { get; set; } = new();
    public List<string> ExecutedNodes { get; set; } = new();
    public List<string> ErrorNodes { get; set; } = new();
    public DateTime StartTime { get; set; } = DateTime.UtcNow;
    public DateTime? EndTime { get; set; }
    public WorkflowStatus Status { get; set; } = WorkflowStatus.Running;
}

/// <summary>
/// 工作流状态
/// </summary>
public enum WorkflowStatus
{
    Pending,
    Running,
    Completed,
    Failed,
    Cancelled
}
