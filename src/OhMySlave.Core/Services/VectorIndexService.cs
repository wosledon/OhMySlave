using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 向量索引服务接口
/// </summary>
public interface IVectorIndex
{
    /// <summary>
    /// 添加文档到索引
    /// </summary>
    Task AddAsync(string id, string content, MemoryType type, IEnumerable<string> tags);
    
    /// <summary>
    /// 从索引中删除文档
    /// </summary>
    Task DeleteAsync(string id);
    
    /// <summary>
    /// 语义搜索
    /// </summary>
    Task<List<MemorySearchResult>> SearchAsync(string query, string? agentId = null, int topK = 10);
    
    /// <summary>
    /// 重建索引
    /// </summary>
    Task RebuildIndexAsync(IEnumerable<Memory> memories);
}

/// <summary>
/// 内存向量索引实现
/// </summary>
public class InMemoryVectorIndex : IVectorIndex
{
    private readonly IEmbeddingService _embeddingService;
    private readonly ConcurrentDictionary<string, IndexedMemory> _index = new();
    private readonly ILogger<InMemoryVectorIndex> _logger;

    public InMemoryVectorIndex(
        IEmbeddingService embeddingService,
        ILogger<InMemoryVectorIndex> logger)
    {
        _embeddingService = embeddingService;
        _logger = logger;
    }

    public async Task AddAsync(string id, string content, MemoryType type, IEnumerable<string> tags)
    {
        var vector = await _embeddingService.GenerateEmbeddingAsync(content);
        
        _index[id] = new IndexedMemory
        {
            Id = id,
            Content = content,
            Type = type,
            Tags = tags.ToList(),
            Vector = vector,
            CreatedAt = DateTime.UtcNow
        };
        
        _logger?.LogDebug("Added memory {Id} to vector index", id);
    }

    public Task DeleteAsync(string id)
    {
        _index.TryRemove(id, out _);
        _logger?.LogDebug("Removed memory {Id} from vector index", id);
        return Task.CompletedTask;
    }

    public async Task<List<MemorySearchResult>> SearchAsync(string query, string? agentId = null, int topK = 10)
    {
        var queryVector = await _embeddingService.GenerateEmbeddingAsync(query);

        // ✅ 修复：正确的 agentId 过滤逻辑
        IEnumerable<IndexedMemory> memoriesToSearch = _index.Values;
        
        if (!string.IsNullOrEmpty(agentId))
        {
            // 根据 agentId 过滤记忆
            memoriesToSearch = memoriesToSearch.Where(m => 
                m.Tags.Contains(agentId) || 
                m.Id.StartsWith(agentId + "-") ||
                m.Content.Contains(agentId, StringComparison.OrdinalIgnoreCase));
        }

        var documents = memoriesToSearch
            .Select(m => new EmbeddingDocument
            {
                Id = m.Id,
                Content = m.Content,
                Vector = m.Vector,
                Metadata = new Dictionary<string, object>
                {
                    ["type"] = m.Type.ToString(),
                    ["tags"] = string.Join(",", m.Tags),
                    ["created_at"] = m.CreatedAt
                }
            });

        var results = await _embeddingService.SearchSimilarAsync(queryVector, documents, topK);

        return results.Select(r =>
        {
            var metadata = r.Metadata ?? new Dictionary<string, object>();
            return new MemorySearchResult
            {
                MemoryId = r.Id,
                Content = r.Content,
                Type = Enum.TryParse<MemoryType>(metadata.GetValueOrDefault("type", "Context")?.ToString(), true, out var type) ? type : MemoryType.Context,
                Similarity = r.Similarity,
                Tags = metadata.GetValueOrDefault("tags", "")?.ToString()?.Split(',').ToList() ?? new List<string>(),
                CreatedAt = metadata.GetValueOrDefault("created_at") is DateTime dt ? dt : DateTime.UtcNow
            };
        }).ToList();
    }

    public async Task RebuildIndexAsync(IEnumerable<Memory> memories)
    {
        _index.Clear();
        
        var memoryList = memories.ToList();
        _logger?.LogInformation("Rebuilding vector index with {Count} memories", memoryList.Count);
        
        foreach (var memory in memoryList)
        {
            await AddAsync(memory.Id, memory.Content, ParseMemoryType(memory.Type), 
                memory.Tags?.Split(',', StringSplitOptions.RemoveEmptyEntries) ?? Enumerable.Empty<string>());
        }
        
        _logger?.LogInformation("Vector index rebuilt with {Count} documents", _index.Count);
    }

    private static MemoryType ParseMemoryType(string type)
    {
        return Enum.TryParse<MemoryType>(type, true, out var result) 
            ? result 
            : MemoryType.Context;
    }

    private class IndexedMemory
    {
        public string Id { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        public MemoryType Type { get; set; }
        public List<string> Tags { get; set; } = new();
        public float[] Vector { get; set; } = Array.Empty<float>();
        public DateTime CreatedAt { get; set; }
    }
}
