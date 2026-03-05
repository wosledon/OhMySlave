using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 徽章服务接口
/// </summary>
public interface IBadgeService
{
    /// <summary>
    /// 获取用户所有徽章
    /// </summary>
    Task<IEnumerable<Badge>> GetUserBadgesAsync(string userId);
    
    /// <summary>
    /// 授予用户徽章
    /// </summary>
    Task<Badge> AwardBadgeAsync(string userId, BadgeType badgeType, string? description = null);
    
    /// <summary>
    /// 检查并授予成就徽章
    /// </summary>
    Task CheckAndAwardAchievementsAsync(string userId);
    
    /// <summary>
    /// 获取所有可用徽章类型
    /// </summary>
    IEnumerable<BadgeTypeInfo> GetAvailableBadgeTypes();
}

/// <summary>
/// 徽章类型
/// </summary>
public enum BadgeType
{
    // 新手系列
    FirstTask,          // 完成第一个任务
    FirstTeam,          // 创建第一个团队
    
    // 任务完成系列
    TaskMaster10,       // 完成 10 个任务
    TaskMaster50,       // 完成 50 个任务
    TaskMaster100,      // 完成 100 个任务
    
    // 团队管理系列
    TeamBuilder3,       // 创建 3 个团队
    TeamBuilder5,       // 创建 5 个团队
    
    // 效率系列
    SpeedDemon,         // 快速完成任务
    NightOwl,           // 深夜工作
    
    // 特殊成就
    EarlyAdopter,       // 早期使用者
    PowerUser           // 高级用户
}

/// <summary>
/// 徽章类型信息
/// </summary>
public class BadgeTypeInfo
{
    public BadgeType Type { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public int Points { get; set; }
}
