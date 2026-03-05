namespace OhMySlave.Core.Interfaces;

/// <summary>
/// LLM 客户端工厂接口
/// </summary>
public interface ILlmClientFactory
{
    /// <summary>
    /// 根据提供商 ID 创建 LLM 客户端
    /// </summary>
    Task<ILlmClient> CreateClientAsync(string providerId, CancellationToken cancellationToken = default);

    /// <summary>
    /// 根据提供商类型创建 LLM 客户端
    /// </summary>
    ILlmClient CreateClient(Enums.LlmProviderType providerType, string apiKey, string? baseUrl = null);
}

/// <summary>
/// LLM 客户端接口
/// </summary>
public interface ILlmClient
{
    /// <summary>
    /// 默认模型名称
    /// </summary>
    string? DefaultModel { get; }

    /// <summary>
    /// 发送聊天请求
    /// </summary>
    Task<LlmResponse> ChatAsync(LlmRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// 测试连接
    /// </summary>
    Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// 获取可用模型列表
    /// </summary>
    Task<IEnumerable<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default);
}

/// <summary>
/// LLM 请求
/// </summary>
public class LlmRequest
{
    public string Model { get; set; } = string.Empty;
    public List<ChatMessage> Messages { get; set; } = new();
    public double Temperature { get; set; } = 0.7;
    public int? MaxTokens { get; set; }
    public bool Stream { get; set; }
    public Func<string, Task>? StreamCallback { get; set; }
}

/// <summary>
/// LLM 响应
/// </summary>
public class LlmResponse
{
    public string Content { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public UsageInfo Usage { get; set; } = new();
    public double Cost { get; set; }
}

/// <summary>
/// 聊天消息
/// </summary>
public class ChatMessage
{
    public string Role { get; set; } = "user"; // system, user, assistant
    public string Content { get; set; } = string.Empty;
    
    public static ChatMessage System(string content) => new() { Role = "system", Content = content };
    public static ChatMessage User(string content) => new() { Role = "user", Content = content };
    public static ChatMessage Assistant(string content) => new() { Role = "assistant", Content = content };
}

/// <summary>
/// Token 使用信息
/// </summary>
public class UsageInfo
{
    public int PromptTokens { get; set; }
    public int CompletionTokens { get; set; }
    public int TotalTokens { get; set; }
}
