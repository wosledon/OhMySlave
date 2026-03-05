using System.Text.Json;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 指标服务实现
/// </summary>
public class MetricService : IMetricService
{
    private readonly IRepository<Metric> _metricRepository;
    private readonly IRepository<AgentTask> _taskRepository;
    private readonly IRepository<AgentTeam> _teamRepository;
    private readonly ILogger<MetricService> _logger;

    public MetricService(
        IRepository<Metric> metricRepository,
        IRepository<AgentTask> taskRepository,
        IRepository<AgentTeam> teamRepository,
        ILogger<MetricService> logger)
    {
        _metricRepository = metricRepository;
        _taskRepository = taskRepository;
        _teamRepository = teamRepository;
        _logger = logger;
    }

    public async Task RecordMetricAsync(string teamId, string metricType, double value, string? metadata = null)
    {
        var metric = new Metric
        {
            TeamId = teamId,
            MetricType = metricType,
            Value = value,
            Metadata = metadata,
            RecordedAt = DateTime.UtcNow
        };

        await _metricRepository.AddAsync(metric);
    }

    public async Task<IEnumerable<Metric>> GetTeamMetricsAsync(string teamId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var metrics = await _metricRepository.GetAllAsync();
        var query = metrics.Where(m => m.TeamId == teamId);

        if (startDate.HasValue)
            query = query.Where(m => m.RecordedAt >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(m => m.RecordedAt <= endDate.Value);

        return query.OrderByDescending(m => m.RecordedAt);
    }

    public async Task<MetricStatistics> GetStatisticsAsync(string teamId, DateTime? startDate = null, DateTime? endDate = null)
    {
        var tasks = await _taskRepository.GetAllAsync();
        var query = tasks.Where(t => t.TeamId == teamId);

        if (startDate.HasValue)
            query = query.Where(t => t.CreatedAt >= startDate.Value);

        if (endDate.HasValue)
            query = query.Where(t => t.CreatedAt <= endDate.Value);

        var taskList = query.ToList();
        var completedTasks = taskList.Where(t => t.Status == TaskStatusEnum.Completed).ToList();
        var failedTasks = taskList.Where(t => t.Status == TaskStatusEnum.Failed).ToList();
        var pendingTasks = taskList.Where(t => t.Status == TaskStatusEnum.Pending).ToList();
        var processingTasks = taskList.Where(t => t.Status == TaskStatusEnum.Processing).ToList();

        // 计算趋势数据（按天）
        var trends = taskList
            .GroupBy(t => t.CreatedAt.Date)
            .OrderBy(g => g.Key)
            .Select(g => new MetricTrend
            {
                Date = g.Key,
                TaskCount = g.Count(),
                AvgDuration = g.Where(t => t.CompletedAt.HasValue && t.StartedAt.HasValue).Any()
                    ? g.Where(t => t.CompletedAt.HasValue && t.StartedAt.HasValue)
                        .Average(t => (t.CompletedAt - t.StartedAt)?.TotalSeconds ?? 0)
                    : 0,
                TotalCost = g.Sum(t => t.Cost)
            })
            .TakeLast(30) // 最近 30 天
            .ToList();

        return new MetricStatistics
        {
            TotalTasks = taskList.Count,
            Completed = completedTasks.Count,
            Failed = failedTasks.Count,
            Pending = pendingTasks.Count,
            Processing = processingTasks.Count,
            AvgDuration = completedTasks.Any()
                ? completedTasks.Average(t => (t.CompletedAt - t.StartedAt)?.TotalSeconds ?? 0)
                : 0,
            TotalCost = taskList.Sum(t => t.Cost),
            AvgCost = taskList.Any() ? taskList.Average(t => t.Cost) : 0,
            TotalAgents = 0, // 团队级别统计不需要 Agent 数
            SuccessRate = taskList.Any() ? (double)completedTasks.Count / taskList.Count * 100 : 0,
            Trends = trends
        };
    }

    public async Task<OverallMetrics> GetOverallMetricsAsync(DateTime? startDate = null, DateTime? endDate = null)
    {
        var teams = await _teamRepository.GetAllAsync();
        var tasks = await _taskRepository.GetAllAsync();

        var query = tasks;
        if (startDate.HasValue)
            query = query.Where(t => t.CreatedAt >= startDate.Value);
        if (endDate.HasValue)
            query = query.Where(t => t.CreatedAt <= endDate.Value);

        var taskList = query.ToList();
        var completedTasks = taskList.Where(t => t.Status == TaskStatusEnum.Completed).ToList();

        // 计算各团队指标
        var topTeams = teams
            .Select(team => new TeamMetric
            {
                TeamId = team.Id,
                TeamName = team.Name,
                TaskCount = taskList.Count(t => t.TeamId == team.Id),
                AvgDuration = taskList
                    .Where(t => t.TeamId == team.Id && t.CompletedAt.HasValue && t.StartedAt.HasValue).Any()
                    ? taskList
                        .Where(t => t.TeamId == team.Id && t.CompletedAt.HasValue && t.StartedAt.HasValue)
                        .Average(t => (t.CompletedAt - t.StartedAt)?.TotalSeconds ?? 0)
                    : 0,
                SuccessRate = taskList.Any(t => t.TeamId == team.Id)
                    ? (double)taskList.Count(t => t.TeamId == team.Id && t.Status == TaskStatusEnum.Completed) /
                      taskList.Count(t => t.TeamId == team.Id) * 100
                    : 0
            })
            .OrderByDescending(t => t.TaskCount)
            .Take(5)
            .ToList();

        return new OverallMetrics
        {
            TotalTeams = teams.Count(),
            TotalTasks = taskList.Count,
            TotalAgents = teams.Sum(t => t.Agents?.Count ?? 0), // 计算总 Agent 数
            TotalCost = taskList.Sum(t => t.Cost),
            AvgSuccessRate = taskList.Any() ? (double)completedTasks.Count / taskList.Count * 100 : 0,
            TopTeams = topTeams
        };
    }
}
