using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 指标服务接口
/// </summary>
public interface IMetricService
{
    /// <summary>
    /// 记录指标
    /// </summary>
    Task RecordMetricAsync(string teamId, string metricType, double value, string? metadata = null);
    
    /// <summary>
    /// 获取团队指标
    /// </summary>
    Task<IEnumerable<Metric>> GetTeamMetricsAsync(string teamId, DateTime? startDate = null, DateTime? endDate = null);
    
    /// <summary>
    /// 获取指标统计
    /// </summary>
    Task<MetricStatistics> GetStatisticsAsync(string teamId, DateTime? startDate = null, DateTime? endDate = null);
    
    /// <summary>
    /// 获取所有团队指标汇总
    /// </summary>
    Task<OverallMetrics> GetOverallMetricsAsync(DateTime? startDate = null, DateTime? endDate = null);
}

/// <summary>
/// 指标统计
/// </summary>
public class MetricStatistics
{
    public int TotalTasks { get; set; }
    public int Completed { get; set; }
    public int Failed { get; set; }
    public int Pending { get; set; }
    public int Processing { get; set; }
    public double AvgDuration { get; set; }
    public double TotalCost { get; set; }
    public double AvgCost { get; set; }
    public int TotalAgents { get; set; }
    public double SuccessRate { get; set; }
    public List<MetricTrend> Trends { get; set; } = new();
}

/// <summary>
/// 指标趋势
/// </summary>
public class MetricTrend
{
    public DateTime Date { get; set; }
    public int TaskCount { get; set; }
    public double AvgDuration { get; set; }
    public double TotalCost { get; set; }
}

/// <summary>
/// 整体指标
/// </summary>
public class OverallMetrics
{
    public int TotalTeams { get; set; }
    public int TotalTasks { get; set; }
    public int TotalAgents { get; set; }
    public double TotalCost { get; set; }
    public double AvgSuccessRate { get; set; }
    public List<TeamMetric> TopTeams { get; set; } = new();
}

/// <summary>
/// 团队指标
/// </summary>
public class TeamMetric
{
    public string TeamId { get; set; } = string.Empty;
    public string TeamName { get; set; } = string.Empty;
    public int TaskCount { get; set; }
    public double AvgDuration { get; set; }
    public double SuccessRate { get; set; }
}
