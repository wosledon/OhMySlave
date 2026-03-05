namespace OhMySlave.Core.Entities;

/// <summary>
/// 记忆实体
/// </summary>
public class Memory
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string AgentId { get; set; } = string.Empty;
    public string? TaskId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string Type { get; set; } = "Context";  // Fact, Experience, Skill, Context
    public int Importance { get; set; } = 5;
    public string Tags { get; set; } = string.Empty;  // CSV
    public int AccessCount { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastAccessedAt { get; set; }
}
