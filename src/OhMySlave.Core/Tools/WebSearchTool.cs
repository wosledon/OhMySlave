using Microsoft.Extensions.Logging;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Tools;

/// <summary>
/// 网络搜索工具（使用 DuckDuckGo HTML 接口，无需 API Key）
/// </summary>
public class WebSearchTool : ITool
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WebSearchTool> _logger;

    public string Name => "web_search";
    public string Description => "在网络上搜索信息，返回搜索结果摘要。";

    public WebSearchTool(IHttpClientFactory httpClientFactory, ILogger<WebSearchTool> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<ToolResult> ExecuteAsync(string input, AgentContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var config = System.Text.Json.JsonSerializer.Deserialize<SearchConfig>(input);
            if (config == null || string.IsNullOrEmpty(config.Query))
            {
                return ToolResult.Fail("Invalid input: missing search query");
            }

            var client = _httpClientFactory.CreateClient();
            client.Timeout = TimeSpan.FromSeconds(config.TimeoutSeconds > 0 ? config.TimeoutSeconds : 10);

            // 使用 DuckDuckGo HTML 搜索
            var encodedQuery = Uri.EscapeDataString(config.Query);
            var url = $"https://html.duckduckgo.com/html/?q={encodedQuery}";

            var response = await client.GetAsync(url, cancellationToken);
            response.EnsureSuccessStatusCode();

            var html = await response.Content.ReadAsStringAsync(cancellationToken);
            var results = ParseSearchResults(html, config.MaxResults);

            return ToolResult.Ok(
                System.Text.Json.JsonSerializer.Serialize(results, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }),
                new Dictionary<string, object>
                {
                    ["query"] = config.Query,
                    ["result_count"] = results.Count
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing web search");
            return ToolResult.Fail($"Web search error: {ex.Message}");
        }
    }

    private List<SearchResult> ParseSearchResults(string html, int maxResults)
    {
        var results = new List<SearchResult>();
        
        // 简单的 HTML 解析（实际项目可使用 HtmlAgilityPack）
        var resultRegex = new System.Text.RegularExpressions.Regex(
            @"<a[^>]*href=""([^""]*)""[^>]*class=""result__a""[^>]*>(.*?)</a>",
            System.Text.RegularExpressions.RegexOptions.Singleline);

        var snippetRegex = new System.Text.RegularExpressions.Regex(
            @"<a[^>]*class=""result__snippet""[^>]*>(.*?)</a>",
            System.Text.RegularExpressions.RegexOptions.Singleline);

        var matches = resultRegex.Matches(html);
        foreach (System.Text.RegularExpressions.Match match in matches)
        {
            if (results.Count >= maxResults) break;

            var url = match.Groups[1].Value;
            var title = System.Text.RegularExpressions.Regex.Replace(match.Groups[2].Value, "<[^>]*>", "");

            // 尝试查找摘要
            var snippetMatch = snippetRegex.Match(html.Substring(match.Index, Math.Min(500, html.Length - match.Index)));
            var snippet = snippetMatch.Success 
                ? System.Text.RegularExpressions.Regex.Replace(snippetMatch.Groups[1].Value, "<[^>]*>", "") 
                : "";

            results.Add(new SearchResult
            {
                Title = title,
                Url = url,
                Snippet = snippet
            });
        }

        return results;
    }

    private class SearchConfig
    {
        public string Query { get; set; } = string.Empty;
        public int MaxResults { get; set; } = 5;
        public int TimeoutSeconds { get; set; } = 10;
    }

    private class SearchResult
    {
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public string Snippet { get; set; } = string.Empty;
    }
}
