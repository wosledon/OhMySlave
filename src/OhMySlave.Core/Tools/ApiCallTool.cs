using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Tools;

/// <summary>
/// HTTP API 调用工具
/// </summary>
public class ApiCallTool : ITool
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<ApiCallTool> _logger;

    public string Name => "api_call";
    public string Description => "调用 HTTP API 接口，支持 GET/POST/PUT/DELETE 等方法。";

    public ApiCallTool(IHttpClientFactory httpClientFactory, ILogger<ApiCallTool> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<ToolResult> ExecuteAsync(string input, AgentContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var config = System.Text.Json.JsonSerializer.Deserialize<ApiCallConfig>(input);
            if (config == null || string.IsNullOrEmpty(config.Url))
            {
                return ToolResult.Fail("Invalid input: missing URL");
            }

            using var httpClient = CreateClient(config);
            
            var response = config.Method.ToLower() switch
            {
                "get" => await httpClient.GetAsync(config.Url, cancellationToken),
                "post" => await httpClient.PostAsync(config.Url, CreateContent(config), cancellationToken),
                "put" => await httpClient.PutAsync(config.Url, CreateContent(config), cancellationToken),
                "delete" => await httpClient.DeleteAsync(config.Url, cancellationToken),
                "patch" => await httpClient.PatchAsync(config.Url, CreateContent(config), cancellationToken),
                _ => throw new ArgumentException($"Unsupported HTTP method: {config.Method}")
            };

            var content = await response.Content.ReadAsStringAsync(cancellationToken);
            
            if (response.IsSuccessStatusCode)
            {
                return ToolResult.Ok(content, new Dictionary<string, object>
                {
                    ["status_code"] = (int)response.StatusCode,
                    ["headers"] = response.Headers.ToDictionary(h => h.Key, h => string.Join(", ", h.Value))
                });
            }
            else
            {
                return ToolResult.Fail($"API call failed: {response.StatusCode} - {content}");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing API call");
            return ToolResult.Fail($"API call error: {ex.Message}");
        }
    }

    private HttpClient CreateClient(ApiCallConfig config)
    {
        var client = _httpClientFactory.CreateClient();
        client.Timeout = TimeSpan.FromSeconds(config.TimeoutSeconds > 0 ? config.TimeoutSeconds : 30);

        // 设置请求头
        if (config.Headers != null)
        {
            foreach (var header in config.Headers)
            {
                client.DefaultRequestHeaders.TryAddWithoutValidation(header.Key, header.Value);
            }
        }

        // 如果没有设置 Content-Type，默认使用 JSON
        if (config.Headers == null || !config.Headers.ContainsKey("Content-Type"))
        {
            client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        }

        return client;
    }

    private HttpContent? CreateContent(ApiCallConfig config)
    {
        if (config.Body == null) return null;

        // 检查是否是 JSON
        if (config.Headers?.ContainsKey("Content-Type") == true &&
            config.Headers["Content-Type"].Contains("application/json"))
        {
            return new StringContent(config.Body, System.Text.Encoding.UTF8, "application/json");
        }

        // 尝试解析为 JSON
        try
        {
            var json = System.Text.Json.JsonSerializer.Serialize(System.Text.Json.JsonSerializer.Deserialize<object>(config.Body));
            return new StringContent(json, System.Text.Encoding.UTF8, "application/json");
        }
        catch
        {
            // 如果不是 JSON，作为纯文本发送
            return new StringContent(config.Body, System.Text.Encoding.UTF8, "text/plain");
        }
    }

    private class ApiCallConfig
    {
        public string Url { get; set; } = string.Empty;
        public string Method { get; set; } = "GET";
        public string? Body { get; set; }
        public Dictionary<string, string>? Headers { get; set; }
        public int TimeoutSeconds { get; set; } = 30;
    }
}
