using OhMySlave.Core.Enums;

namespace OhMySlave.Core.Entities;

/// <summary>
/// 日志实体
/// </summary>
public class Log
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string? TaskId { get; set; }
    public LogLevelEnum Level { get; set; } = LogLevelEnum.Info;
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    // 导航属性
    public AgentTask? Task { get; set; }
}
