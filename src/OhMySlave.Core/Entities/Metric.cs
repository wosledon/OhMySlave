namespace OhMySlave.Core.Entities;

/// <summary>
/// 指标实体
/// </summary>
public class Metric
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string? TeamId { get; set; }
    public string MetricType { get; set; } = string.Empty;
    public double Value { get; set; }
    public DateTime RecordedAt { get; set; } = DateTime.UtcNow;
    public string? Metadata { get; set; } // JSON

    // 导航属性
    public AgentTeam? Team { get; set; }
}
