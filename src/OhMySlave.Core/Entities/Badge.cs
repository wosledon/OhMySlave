namespace OhMySlave.Core.Entities;

/// <summary>
/// 徽章/成就实体
/// </summary>
public class Badge
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string UserId { get; set; } = string.Empty;
    public string BadgeType { get; set; } = string.Empty;
    public DateTime AwardedAt { get; set; } = DateTime.UtcNow;
    public string? Description { get; set; }

    // 导航属性
    public User User { get; set; } = null!;
}
