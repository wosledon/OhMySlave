using Microsoft.AspNetCore.Mvc;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Api.Controllers;

/// <summary>
/// 指标管理 API
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class MetricsController : ControllerBase
{
    private readonly IMetricService _metricService;
    private readonly IRepository<AgentTask> _taskRepository;

    public MetricsController(IMetricService metricService, IRepository<AgentTask> taskRepository)
    {
        _metricService = metricService;
        _taskRepository = taskRepository;
    }

    /// <summary>
    /// 获取团队指标
    /// </summary>
    [HttpGet("team/{teamId}")]
    public async Task<ActionResult<object>> GetTeamMetrics(
        string teamId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var metrics = await _metricService.GetTeamMetricsAsync(teamId, startDate, endDate);
        return Ok(metrics);
    }

    /// <summary>
    /// 获取团队统计
    /// </summary>
    [HttpGet("team/{teamId}/stats")]
    public async Task<ActionResult<object>> GetTeamStatistics(
        string teamId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var stats = await _metricService.GetStatisticsAsync(teamId, startDate, endDate);
        
        // 从任务服务获取状态分布
        var tasks = await _taskRepository.GetAllAsync();
        var teamTasks = tasks.Where(t => t.TeamId == teamId).ToList();
        if (startDate.HasValue)
            teamTasks = teamTasks.Where(t => t.CreatedAt >= startDate.Value).ToList();
        if (endDate.HasValue)
            teamTasks = teamTasks.Where(t => t.CreatedAt <= endDate.Value).ToList();

        return Ok(new
        {
            stats.TotalTasks,
            stats.AvgDuration,
            stats.TotalCost,
            stats.SuccessRate,
            Pending = teamTasks.Count(t => t.Status == Core.Enums.TaskStatusEnum.Pending),
            Processing = teamTasks.Count(t => t.Status == Core.Enums.TaskStatusEnum.Processing),
            Completed = teamTasks.Count(t => t.Status == Core.Enums.TaskStatusEnum.Completed),
            Failed = teamTasks.Count(t => t.Status == Core.Enums.TaskStatusEnum.Failed)
        });
    }

    /// <summary>
    /// 获取整体指标
    /// </summary>
    [HttpGet("overall")]
    public async Task<ActionResult<object>> GetOverallMetrics(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var metrics = await _metricService.GetOverallMetricsAsync(startDate, endDate);
        return Ok(new
        {
            metrics.TotalTeams,
            metrics.TotalTasks,
            metrics.TotalAgents,
            metrics.TotalCost,
            metrics.AvgSuccessRate,
            TopTeams = metrics.TopTeams.Select(t => new
            {
                t.TeamId,
                t.TeamName,
                t.TaskCount,
                t.AvgDuration,
                t.SuccessRate
            }).ToList()
        });
    }

    /// <summary>
    /// 记录指标
    /// </summary>
    [HttpPost]
    public async Task<IActionResult> RecordMetric([FromBody] RecordMetricRequest request)
    {
        await _metricService.RecordMetricAsync(request.TeamId, request.MetricType, request.Value, request.Metadata);
        return NoContent();
    }
}

/// <summary>
/// 记录指标请求
/// </summary>
public class RecordMetricRequest
{
    public string TeamId { get; set; } = string.Empty;
    public string MetricType { get; set; } = string.Empty;
    public double Value { get; set; }
    public string? Metadata { get; set; }
}
