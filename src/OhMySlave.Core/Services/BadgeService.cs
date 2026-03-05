using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 徽章服务实现
/// </summary>
public class BadgeService : IBadgeService
{
    private readonly IRepository<Badge> _badgeRepository;
    private readonly IRepository<User> _userRepository;
    private readonly IRepository<AgentTask> _taskRepository;
    private readonly IRepository<AgentTeam> _teamRepository;
    private readonly ILogger<BadgeService> _logger;

    public BadgeService(
        IRepository<Badge> badgeRepository,
        IRepository<User> userRepository,
        IRepository<AgentTask> taskRepository,
        IRepository<AgentTeam> teamRepository,
        ILogger<BadgeService> logger)
    {
        _badgeRepository = badgeRepository;
        _userRepository = userRepository;
        _taskRepository = taskRepository;
        _teamRepository = teamRepository;
        _logger = logger;
    }

    public async Task<IEnumerable<Badge>> GetUserBadgesAsync(string userId)
    {
        var badges = await _badgeRepository.GetAllAsync();
        return badges.Where(b => b.UserId == userId).OrderByDescending(b => b.AwardedAt);
    }

    public async Task<Badge> AwardBadgeAsync(string userId, BadgeType badgeType, string? description = null)
    {
        // 检查是否已经拥有该徽章
        var existing = await GetUserBadgesAsync(userId);
        if (existing.Any(b => b.BadgeType == badgeType.ToString()))
        {
            _logger.LogInformation("User {UserId} already has badge {BadgeType}", userId, badgeType);
            throw new InvalidOperationException($"User already has badge {badgeType}");
        }

        var badge = new Badge
        {
            UserId = userId,
            BadgeType = badgeType.ToString(),
            Description = description ?? GetBadgeInfo(badgeType).Description,
            AwardedAt = DateTime.UtcNow
        };

        await _badgeRepository.AddAsync(badge);
        
        // 更新用户积分
        var user = await _userRepository.GetByIdAsync(userId);
        if (user != null)
        {
            user.Points += GetBadgeInfo(badgeType).Points;
            await _userRepository.UpdateAsync(user);
        }

        _logger.LogInformation("Awarded badge {BadgeType} to user {UserId}", badgeType, userId);
        return badge;
    }

    public async Task CheckAndAwardAchievementsAsync(string userId)
    {
        var userBadges = await GetUserBadgesAsync(userId);
        var badgeTypes = userBadges.Select(b => b.BadgeType).ToList();

        // 获取用户统计数据
        var tasks = (await _taskRepository.GetAllAsync()).Where(t => t.UserId == userId).ToList();
        var teams = (await _teamRepository.GetAllAsync()).Where(t => t.OwnerId == userId).ToList();

        var completedTasks = tasks.Count(t => t.Status == Core.Enums.TaskStatusEnum.Completed);
        var teamCount = teams.Count;

        // 检查新手系列
        if (!badgeTypes.Contains(BadgeType.FirstTask.ToString()) && completedTasks >= 1)
            await AwardBadgeAsync(userId, BadgeType.FirstTask, "完成了第一个任务");

        if (!badgeTypes.Contains(BadgeType.FirstTeam.ToString()) && teamCount >= 1)
            await AwardBadgeAsync(userId, BadgeType.FirstTeam, "创建了第一个团队");

        // 检查任务完成系列
        if (!badgeTypes.Contains(BadgeType.TaskMaster10.ToString()) && completedTasks >= 10)
            await AwardBadgeAsync(userId, BadgeType.TaskMaster10, "完成了 10 个任务");

        if (!badgeTypes.Contains(BadgeType.TaskMaster50.ToString()) && completedTasks >= 50)
            await AwardBadgeAsync(userId, BadgeType.TaskMaster50, "完成了 50 个任务");

        if (!badgeTypes.Contains(BadgeType.TaskMaster100.ToString()) && completedTasks >= 100)
            await AwardBadgeAsync(userId, BadgeType.TaskMaster100, "完成了 100 个任务");

        // 检查团队管理系列
        if (!badgeTypes.Contains(BadgeType.TeamBuilder3.ToString()) && teamCount >= 3)
            await AwardBadgeAsync(userId, BadgeType.TeamBuilder3, "创建了 3 个团队");

        if (!badgeTypes.Contains(BadgeType.TeamBuilder5.ToString()) && teamCount >= 5)
            await AwardBadgeAsync(userId, BadgeType.TeamBuilder5, "创建了 5 个团队");

        // ✅ 修复：检查特殊成就 - EarlyAdopter
        // 早期使用者：在 2024 年 12 月 31 日之前注册的用户
        if (!badgeTypes.Contains(BadgeType.EarlyAdopter.ToString()))
        {
            var user = await _userRepository.GetByIdAsync(userId);
            if (user != null && user.CreatedAt <= new DateTime(2024, 12, 31, 23, 59, 59, DateTimeKind.Utc))
            {
                await AwardBadgeAsync(userId, BadgeType.EarlyAdopter, "早期使用者");
            }
        }

        // 检查速度成就
        if (!badgeTypes.Contains(BadgeType.SpeedDemon.ToString()))
        {
            var fastTask = tasks.FirstOrDefault(t => 
                t.Status == Core.Enums.TaskStatusEnum.Completed &&
                t.StartedAt.HasValue &&
                t.CompletedAt.HasValue &&
                (t.CompletedAt - t.StartedAt)?.TotalMinutes <= 1);
            
            if (fastTask != null)
            {
                await AwardBadgeAsync(userId, BadgeType.SpeedDemon, "1 分钟内完成任务");
            }
        }

        // 检查夜猫子成就
        if (!badgeTypes.Contains(BadgeType.NightOwl.ToString()))
        {
            var nightTask = tasks.FirstOrDefault(t =>
                t.Status == Core.Enums.TaskStatusEnum.Completed &&
                t.CompletedAt.HasValue &&
                (t.CompletedAt.Value.Hour >= 0 && t.CompletedAt.Value.Hour < 6));
            
            if (nightTask != null)
            {
                await AwardBadgeAsync(userId, BadgeType.NightOwl, "深夜 0-6 点完成任务");
            }
        }

        // 检查超级用户成就
        if (!badgeTypes.Contains(BadgeType.PowerUser.ToString()) && badgeTypes.Count >= 10)
        {
            await AwardBadgeAsync(userId, BadgeType.PowerUser, "获得 10 个以上徽章");
        }
    }

    public IEnumerable<BadgeTypeInfo> GetAvailableBadgeTypes()
    {
        return new List<BadgeTypeInfo>
        {
            new() { Type = BadgeType.FirstTask, Name = "初出茅庐", Description = "完成第一个任务", Icon = "🎯", Points = 10 },
            new() { Type = BadgeType.FirstTeam, Name = "团队建设", Description = "创建第一个团队", Icon = "👥", Points = 10 },
            new() { Type = BadgeType.TaskMaster10, Name = "任务达人", Description = "完成 10 个任务", Icon = "⭐", Points = 25 },
            new() { Type = BadgeType.TaskMaster50, Name = "任务专家", Description = "完成 50 个任务", Icon = "🌟", Points = 50 },
            new() { Type = BadgeType.TaskMaster100, Name = "任务大师", Description = "完成 100 个任务", Icon = "💫", Points = 100 },
            new() { Type = BadgeType.TeamBuilder3, Name = "团队 builder", Description = "创建 3 个团队", Icon = "🏗️", Points = 25 },
            new() { Type = BadgeType.TeamBuilder5, Name = "团队大师", Description = "创建 5 个团队", Icon = "🏰", Points = 50 },
            new() { Type = BadgeType.SpeedDemon, Name = "速度恶魔", Description = "1 分钟内完成任务", Icon = "⚡", Points = 30 },
            new() { Type = BadgeType.NightOwl, Name = "夜猫子", Description = "深夜 0-6 点完成任务", Icon = "🦉", Points = 15 },
            new() { Type = BadgeType.EarlyAdopter, Name = "早期使用者", Description = "项目早期用户", Icon = "🚀", Points = 50 },
            new() { Type = BadgeType.PowerUser, Name = "超级用户", Description = "获得 10 个以上徽章", Icon = "👑", Points = 100 }
        };
    }

    private BadgeTypeInfo GetBadgeInfo(BadgeType type)
    {
        return GetAvailableBadgeTypes().First(b => b.Type == type);
    }
}
