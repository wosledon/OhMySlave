namespace OhMySlave.Core.Entities;

/// <summary>
/// 任务实体
/// </summary>
public class AgentTask
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TeamId { get; set; } = string.Empty;
    public string? UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Enums.TaskStatusEnum Status { get; set; } = Enums.TaskStatusEnum.Pending;
    public int Priority { get; set; } = 0;
    public string? Result { get; set; }
    public string? Error { get; set; }
    public DateTime? StartedAt { get; set; }
    public DateTime? CompletedAt { get; set; }
    public double Cost { get; set; } = 0;
    public string? Metadata { get; set; } // JSON
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public AgentTeam Team { get; set; } = null!;
    public User? User { get; set; }
    public ICollection<Log> Logs { get; set; } = new List<Log>();
}
