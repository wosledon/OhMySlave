using OhMySlave.Core.Enums;

namespace OhMySlave.Core.Entities;

/// <summary>
/// Agent 团队实体
/// </summary>
public class AgentTeam
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? OwnerId { get; set; }
    public string? TemplateId { get; set; }
    public WorkflowType WorkflowType { get; set; } = WorkflowType.Sequential;
    public string? WorkflowConfig { get; set; } // JSON 工作流配置
    public TeamStatus Status { get; set; } = TeamStatus.Active;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public ICollection<Agent> Agents { get; set; } = new List<Agent>();
    public ICollection<AgentTask> Tasks { get; set; } = new List<AgentTask>();
    public ICollection<Metric> Metrics { get; set; } = new List<Metric>();
}
