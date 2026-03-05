using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// LLM 客户端工厂实现
/// </summary>
public class LlmClientFactory : ILlmClientFactory
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILlmProviderService _providerService;

    public LlmClientFactory(
        IHttpClientFactory httpClientFactory,
        ILlmProviderService providerService)
    {
        _httpClientFactory = httpClientFactory;
        _providerService = providerService;
    }

    public async Task<ILlmClient> CreateClientAsync(string providerId, CancellationToken cancellationToken = default)
    {
        var provider = await _providerService.GetByIdAsync(providerId);
        if (provider == null)
            throw new ArgumentException($"Provider {providerId} not found");

        var client = CreateClient(provider.ProviderType, provider.ApiKey, provider.BaseUrl);
        
        // 设置默认模型
        if (client is OpenAiClient openAiClient && !string.IsNullOrEmpty(provider.DefaultModel))
        {
            openAiClient.DefaultModel = provider.DefaultModel;
        }
        else if (client is AnthropicClient anthropicClient && !string.IsNullOrEmpty(provider.DefaultModel))
        {
            anthropicClient.DefaultModel = provider.DefaultModel;
        }
        else if (client is OllamaClient ollamaClient && !string.IsNullOrEmpty(provider.DefaultModel))
        {
            ollamaClient.DefaultModel = provider.DefaultModel;
        }
        
        return client;
    }

    public ILlmClient CreateClient(LlmProviderType providerType, string apiKey, string? baseUrl = null)
    {
        return providerType switch
        {
            LlmProviderType.OpenAI => new OpenAiClient(apiKey, baseUrl ?? "https://api.openai.com/v1"),
            LlmProviderType.Anthropic => new AnthropicClient(apiKey, baseUrl ?? "https://api.anthropic.com"),
            LlmProviderType.Ollama => new OllamaClient(baseUrl ?? "http://localhost:11434"),
            LlmProviderType.LMStudio => new OpenAiClient(apiKey, baseUrl ?? "http://localhost:1234/v1"),
            LlmProviderType.AzureOpenAI => throw new NotImplementedException("Azure OpenAI not implemented yet"),
            LlmProviderType.Google => throw new NotImplementedException("Google Gemini not implemented yet"),
            LlmProviderType.Custom => new OpenAiClient(apiKey, baseUrl ?? throw new ArgumentException("BaseUrl required for Custom provider")),
            _ => throw new ArgumentException($"Unknown provider type: {providerType}")
        };
    }
}

/// <summary>
/// OpenAI 兼容客户端（支持 OpenAI、LM Studio、Custom）
/// </summary>
public class OpenAiClient : ILlmClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;
    private readonly string _baseUrl;
    private static readonly JsonSerializerOptions JsonOptions = new() 
    { 
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping  // 允许 Unicode 字符正常显示
    };

    public OpenAiClient(string apiKey, string baseUrl)
    {
        _apiKey = apiKey;
        _baseUrl = baseUrl;
        _httpClient = new HttpClient
        {
            Timeout = TimeSpan.FromMinutes(5)  // 设置 5 分钟超时（AI 生成可能需要较长时间）
        };
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
    }

    public string? DefaultModel { get; set; } = "gpt-4o-mini";

    public async Task<LlmResponse> ChatAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        // 按照阿里云官方示例的格式构建请求体
        var payload = new
        {
            model = request.Model,
            messages = request.Messages,
            temperature = request.Temperature,
            max_tokens = request.MaxTokens ?? 4096,  // 默认增加到 4096
            stream = true  // ✅ 启用流式输出
        };

        // 使用 UTF8 编码序列化 JSON（官方示例方式）
        var jsonContent = System.Text.Json.JsonSerializer.Serialize(payload, JsonOptions);
        var content = new StringContent(jsonContent, System.Text.Encoding.UTF8, "application/json");

        // 构建完整的请求 URL（官方示例方式）
        var requestUrl = $"{_baseUrl.TrimEnd('/')}/chat/completions";
        
        // 记录详细的请求信息用于调试
        Console.WriteLine($"[OpenAiClient] 发送请求到：{requestUrl}");
        Console.WriteLine($"[OpenAiClient] 使用模型：{request.Model}");
        Console.WriteLine($"[OpenAiClient] BaseUrl: {_baseUrl}");
        Console.WriteLine($"[OpenAiClient] Authorization: Bearer {_apiKey.Substring(0, Math.Min(10, _apiKey.Length))}...");
        Console.WriteLine($"[OpenAiClient] 请求体：{jsonContent}");
        Console.WriteLine($"[OpenAiClient] 超时时间：{_httpClient.Timeout}");

        // 确保请求头正确设置（官方示例方式）
        _httpClient.DefaultRequestHeaders.Clear();
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        _httpClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

        // 创建 HTTP 请求消息（使用 SendAsync 而不是 PostAsync 以支持流式）
        var requestMessage = new HttpRequestMessage(HttpMethod.Post, requestUrl)
        {
            Content = content
        };

        // 发送请求并获取响应（使用 SendAsync 立即获取响应流）
        var response = await _httpClient.SendAsync(requestMessage, HttpCompletionOption.ResponseHeadersRead, cancellationToken);

        // 记录响应状态
        Console.WriteLine($"[OpenAiClient] 响应状态码：{response.StatusCode}");
        Console.WriteLine($"[OpenAiClient] 开始读取流式响应...");

        if (!response.IsSuccessStatusCode)
        {
            var errorContent = await response.Content.ReadAsStringAsync(cancellationToken);
            Console.WriteLine($"[OpenAiClient] 错误响应：{errorContent}");
            throw new HttpRequestException($"Response status code does not indicate success: {response.StatusCode}");
        }

        // 流式读取响应（SSE 格式）
        var contentBuilder = new StringBuilder();
        using var stream = await response.Content.ReadAsStreamAsync(cancellationToken);
        using var reader = new StreamReader(stream, System.Text.Encoding.UTF8);
        
        int chunkCount = 0;
        string? line;
        while ((line = await reader.ReadLineAsync()) != null)
        {
            if (line.StartsWith("data: "))
            {
                var data = line.Substring(6);
                if (data == "[DONE]")
                {
                    Console.WriteLine($"[OpenAiClient] 流式读取完成，共 {chunkCount} 个 chunk");
                    break;
                }
                
                try
                {
                    var chunk = System.Text.Json.JsonSerializer.Deserialize<OpenAiChatResponse>(data, JsonOptions);
                    var deltaContent = chunk?.Choices?.FirstOrDefault()?.Delta?.Content;
                    if (!string.IsNullOrEmpty(deltaContent))
                    {
                        contentBuilder.Append(deltaContent);
                        chunkCount++;
                        // 实时输出每个 chunk（调试用）
                        // Console.WriteLine($"[OpenAiClient] Chunk {chunkCount}: {deltaContent}");
                    }
                }
                catch (JsonException ex)
                {
                    Console.WriteLine($"[OpenAiClient] JSON 解析错误：{ex.Message}");
                    // 忽略解析错误，继续处理下一行
                }
            }
        }
        
        var responseContent = contentBuilder.ToString();
        Console.WriteLine($"[OpenAiClient] 响应内容长度：{responseContent.Length} 字符");
        Console.WriteLine($"[OpenAiClient] 响应内容：{responseContent.Substring(0, Math.Min(500, responseContent.Length))}...");

        // 创建返回结果（流式模式下没有 usage 信息）
        return new LlmResponse
        {
            Content = responseContent,
            Model = request.Model,
            Usage = new UsageInfo
            {
                PromptTokens = 0,
                CompletionTokens = 0,
                TotalTokens = 0
            },
            Cost = 0
        };
    }

    public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/models", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IEnumerable<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/models", cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<OpenAiModelsResponse>(JsonOptions, cancellationToken);
                return result?.Data?.Select(m => m.Id) ?? Enumerable.Empty<string>();
            }
        }
        catch { }
        return Enumerable.Empty<string>();
    }

    private double CalculateCost(OpenAiUsage? usage, string model)
    {
        if (usage == null) return 0;
        
        // 简化的成本计算（基于 OpenAI 定价）
        // 实际项目应该使用实时价格或配置
        var inputCostPerToken = model.ToLower() switch
        {
            var m when m.Contains("gpt-4o") => 0.000005,  // $5/1M tokens
            var m when m.Contains("gpt-4") => 0.00003,    // $30/1M tokens
            var m when m.Contains("gpt-3.5") => 0.0000015, // $1.5/1M tokens
            _ => 0.000001  // 默认 $1/1M tokens
        };
        
        var outputCostPerToken = model.ToLower() switch
        {
            var m when m.Contains("gpt-4o") => 0.000015,  // $15/1M tokens
            var m when m.Contains("gpt-4") => 0.00006,    // $60/1M tokens
            var m when m.Contains("gpt-3.5") => 0.000002, // $2/1M tokens
            _ => 0.000002  // 默认 $2/1M tokens
        };
        
        return (usage.PromptTokens * inputCostPerToken) + (usage.CompletionTokens * outputCostPerToken);
    }

    private class OpenAiChatResponse
    {
        public string Model { get; set; } = string.Empty;
        public List<OpenAiChoice> Choices { get; set; } = new();
        public OpenAiUsage? Usage { get; set; }
    }

    private class OpenAiChoice
    {
        public OpenAiMessage Message { get; set; } = new();
        public OpenAiDelta? Delta { get; set; }  // 流式模式使用
    }

    private class OpenAiMessage
    {
        public string Content { get; set; } = string.Empty;
    }

    private class OpenAiDelta
    {
        public string? Content { get; set; }
    }

    private class OpenAiUsage
    {
        public int PromptTokens { get; set; }
        public int CompletionTokens { get; set; }
        public int TotalTokens { get; set; }
    }

    private class OpenAiModelsResponse
    {
        public List<OpenAiModel> Data { get; set; } = new();
    }

    private class OpenAiModel
    {
        public string Id { get; set; } = string.Empty;
    }
}

/// <summary>
/// Anthropic Claude 客户端
/// </summary>
public class AnthropicClient : ILlmClient
{
    private readonly HttpClient _httpClient;
    private readonly string _apiKey;

    public AnthropicClient(string apiKey, string baseUrl)
    {
        _apiKey = apiKey;
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
        _httpClient.DefaultRequestHeaders.Add("x-api-key", apiKey);
        _httpClient.DefaultRequestHeaders.Add("anthropic-version", "2023-06-01");
    }

    public string? DefaultModel { get; set; } = "claude-3-5-sonnet-20241022";

    public async Task<LlmResponse> ChatAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        var systemMessage = request.Messages.FirstOrDefault(m => m.Role == "system")?.Content ?? string.Empty;
        var messages = request.Messages.Where(m => m.Role != "system").Select(m => new
        {
            role = m.Role,
            content = m.Content
        });

        var payload = new
        {
            model = request.Model,
            max_tokens = request.MaxTokens ?? 1024,
            system = systemMessage,
            messages = messages
        };

        var content = new StringContent(
            JsonSerializer.Serialize(payload),
            Encoding.UTF8,
            "application/json");

        var response = await _httpClient.PostAsync("/v1/messages", content, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<AnthropicResponse>(cancellationToken);
        
        return new LlmResponse
        {
            Content = result?.Content?.FirstOrDefault()?.Text ?? string.Empty,
            Model = result?.Model ?? request.Model,
            Usage = new UsageInfo
            {
                PromptTokens = result?.Usage?.InputTokens ?? 0,
                CompletionTokens = result?.Usage?.OutputTokens ?? 0,
                TotalTokens = (result?.Usage?.InputTokens ?? 0) + (result?.Usage?.OutputTokens ?? 0)
            },
            Cost = CalculateAnthropicCost(result?.Usage, request.Model)
        };
    }

    private double CalculateAnthropicCost(AnthropicUsage? usage, string model)
    {
        if (usage == null) return 0;
        
        // Claude 定价（基于官方价格）
        var inputCostPerToken = model.ToLower() switch
        {
            var m when m.Contains("claude-3-5-sonnet") => 0.000003,  // $3/1M tokens
            var m when m.Contains("claude-3-opus") => 0.000015,     // $15/1M tokens
            var m when m.Contains("claude-3-sonnet") => 0.000003,   // $3/1M tokens
            var m when m.Contains("claude-3-haiku") => 0.00000025,  // $0.25/1M tokens
            _ => 0.000003  // 默认 $3/1M tokens
        };
        
        var outputCostPerToken = model.ToLower() switch
        {
            var m when m.Contains("claude-3-5-sonnet") => 0.000015,  // $15/1M tokens
            var m when m.Contains("claude-3-opus") => 0.000075,     // $75/1M tokens
            var m when m.Contains("claude-3-sonnet") => 0.000015,   // $15/1M tokens
            var m when m.Contains("claude-3-haiku") => 0.00000125,  // $1.25/1M tokens
            _ => 0.000015  // 默认 $15/1M tokens
        };
        
        return (usage.InputTokens * inputCostPerToken) + (usage.OutputTokens * outputCostPerToken);
    }

    public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            // Anthropic 没有简单的测试端点，尝试一个简单的请求
            var payload = new
            {
                model = "claude-3-sonnet-20240229",
                max_tokens = 10,
                messages = new[] { new { role = "user", content = "Hi" } }
            };

            var content = new StringContent(
                JsonSerializer.Serialize(payload),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.PostAsync("/v1/messages", content, cancellationToken);
            return response.IsSuccessStatusCode || response.StatusCode == System.Net.HttpStatusCode.BadRequest;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IEnumerable<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default)
    {
        // Anthropic 没有模型列表 API，返回已知模型
        return await Task.FromResult(new[]
        {
            "claude-3-5-sonnet-20241022",
            "claude-3-opus-20240229",
            "claude-3-sonnet-20240229",
            "claude-3-haiku-20240307"
        });
    }

    private class AnthropicResponse
    {
        public string Model { get; set; } = string.Empty;
        public List<AnthropicContent> Content { get; set; } = new();
        public AnthropicUsage? Usage { get; set; }
    }

    private class AnthropicContent
    {
        public string Text { get; set; } = string.Empty;
    }

    private class AnthropicUsage
    {
        public int InputTokens { get; set; }
        public int OutputTokens { get; set; }
    }
}

/// <summary>
/// Ollama 客户端
/// </summary>
public class OllamaClient : ILlmClient
{
    private readonly HttpClient _httpClient;

    public OllamaClient(string baseUrl)
    {
        _httpClient = new HttpClient { BaseAddress = new Uri(baseUrl) };
    }

    public string? DefaultModel { get; set; } = "llama3.1";

    public async Task<LlmResponse> ChatAsync(LlmRequest request, CancellationToken cancellationToken = default)
    {
        var payload = new
        {
            model = request.Model,
            messages = request.Messages,
            stream = false,
            options = new
            {
                temperature = request.Temperature,
                num_predict = request.MaxTokens
            }
        };

        var response = await _httpClient.PostAsJsonAsync("/api/chat", payload, cancellationToken);
        response.EnsureSuccessStatusCode();

        var result = await response.Content.ReadFromJsonAsync<OllamaChatResponse>(cancellationToken);
        
        return new LlmResponse
        {
            Content = result?.Message?.Content ?? string.Empty,
            Model = result?.Model ?? request.Model,
            Usage = new UsageInfo
            {
                PromptTokens = result?.PromptEvalCount ?? 0,
                CompletionTokens = result?.EvalCount ?? 0,
                TotalTokens = (result?.PromptEvalCount ?? 0) + (result?.EvalCount ?? 0)
            },
            Cost = 0 // Ollama 本地运行，无成本
        };
    }

    public async Task<bool> TestConnectionAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tags", cancellationToken);
            return response.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public async Task<IEnumerable<string>> GetAvailableModelsAsync(CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _httpClient.GetAsync("/api/tags", cancellationToken);
            if (response.IsSuccessStatusCode)
            {
                var result = await response.Content.ReadFromJsonAsync<OllamaModelsResponse>(cancellationToken);
                return result?.Models?.Select(m => m.Name) ?? Enumerable.Empty<string>();
            }
        }
        catch { }
        return Enumerable.Empty<string>();
    }

    private class OllamaChatResponse
    {
        public string Model { get; set; } = string.Empty;
        public OllamaMessage Message { get; set; } = new();
        public int? PromptEvalCount { get; set; }
        public int? EvalCount { get; set; }
    }

    private class OllamaMessage
    {
        public string Content { get; set; } = string.Empty;
    }

    private class OllamaModelsResponse
    {
        public List<OllamaModel> Models { get; set; } = new();
    }

    private class OllamaModel
    {
        public string Name { get; set; } = string.Empty;
    }
}
