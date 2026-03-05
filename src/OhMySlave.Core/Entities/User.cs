namespace OhMySlave.Core.Entities;

/// <summary>
/// 用户实体
/// </summary>
public class User
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Username { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? AvatarUrl { get; set; }
    public int BadgeLevel { get; set; } = 1;
    public int Points { get; set; } = 0;
    public string? Settings { get; set; } // JSON 配置
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public ICollection<Badge> Badges { get; set; } = new List<Badge>();
    public ICollection<AgentTask> Tasks { get; set; } = new List<AgentTask>();
}
