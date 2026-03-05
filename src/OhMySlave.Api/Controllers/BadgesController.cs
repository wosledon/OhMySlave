using Microsoft.AspNetCore.Mvc;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Api.Controllers;

/// <summary>
/// 徽章管理 API
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class BadgesController : ControllerBase
{
    private readonly IBadgeService _badgeService;

    public BadgesController(IBadgeService badgeService)
    {
        _badgeService = badgeService;
    }

    /// <summary>
    /// 获取所有可用徽章类型
    /// </summary>
    [HttpGet("types")]
    public async Task<ActionResult<IEnumerable<BadgeTypeInfo>>> GetBadgeTypes()
    {
        var types = _badgeService.GetAvailableBadgeTypes();
        return Ok(types);
    }

    /// <summary>
    /// 获取用户的徽章
    /// </summary>
    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<Badge>>> GetUserBadges(string userId)
    {
        var badges = await _badgeService.GetUserBadgesAsync(userId);
        return Ok(badges);
    }

    /// <summary>
    /// 授予用户徽章（管理员功能）
    /// </summary>
    [HttpPost("award")]
    public async Task<ActionResult<Badge>> AwardBadge([FromBody] AwardBadgeRequest request)
    {
        try
        {
            var badge = await _badgeService.AwardBadgeAsync(request.UserId, request.BadgeType, request.Description);
            return CreatedAtAction(nameof(GetUserBadges), new { userId = request.UserId }, badge);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// 检查并授予成就徽章
    /// </summary>
    [HttpPost("user/{userId}/check")]
    public async Task<IActionResult> CheckAchievements(string userId)
    {
        await _badgeService.CheckAndAwardAchievementsAsync(userId);
        return Ok(new { message = "成就检查完成" });
    }
}

/// <summary>
/// 授予徽章请求
/// </summary>
public class AwardBadgeRequest
{
    public string UserId { get; set; } = string.Empty;
    public BadgeType BadgeType { get; set; }
    public string? Description { get; set; }
}
