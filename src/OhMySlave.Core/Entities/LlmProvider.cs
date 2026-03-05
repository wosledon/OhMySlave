using OhMySlave.Core.Enums;

namespace OhMySlave.Core.Entities;

/// <summary>
/// LLM 提供商实体
/// </summary>
public class LlmProvider
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string Name { get; set; } = string.Empty;
    public LlmProviderType ProviderType { get; set; }
    public string? ApiKey { get; set; } // 加密存储
    public string? BaseUrl { get; set; }
    public string? DefaultModel { get; set; }
    public bool IsEnabled { get; set; } = true;
    public string? Config { get; set; } // JSON 扩展配置
    public int Priority { get; set; } = 0;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    // 导航属性
    public ICollection<Agent> Agents { get; set; } = new List<Agent>();
}
