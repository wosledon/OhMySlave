namespace OhMySlave.Core.Entities;

/// <summary>
/// 团队模板实体
/// </summary>
public class TeamTemplate
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Category { get; set; }
    public string? Icon { get; set; }
    public string TeamConfig { get; set; } = string.Empty; // JSON 团队配置
    public bool IsBuiltIn { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
