namespace OhMySlave.Core.Entities;

/// <summary>
/// Agent 实体
/// </summary>
public class Agent
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string TeamId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? SystemPrompt { get; set; }
    public string LlmProviderId { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public double Temperature { get; set; } = 0.7;
    public int? MaxTokens { get; set; }
    public string? Tools { get; set; } // JSON array
    public int OrderIndex { get; set; } = 0;
    public bool IsActive { get; set; } = true;

    // 导航属性
    public AgentTeam Team { get; set; } = null!;
    public LlmProvider LlmProvider { get; set; } = null!;
}
