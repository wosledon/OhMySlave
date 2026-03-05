using System.Collections.Concurrent;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;
using OhMySlave.Db.Data;

namespace OhMySlave.Db.Services;

/// <summary>
/// 记忆存储实现（内存 + SQLite）
/// </summary>
public class MemoryStore : IMemoryStore, IDisposable
{
    // 短期记忆存储在内存中
    private readonly ConcurrentDictionary<string, ConcurrentQueue<Memory>> _shortTermMemories = new();

    // 长期记忆存储在 SQLite
    private readonly AppDbContext _dbContext;
    private readonly ILogger<MemoryStore> _logger;

    public MemoryStore(
        AppDbContext dbContext,
        ILogger<MemoryStore> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    #region 短期记忆

    public Task AddShortTermAsync(string taskId, Core.Entities.Memory memory)
    {
        var queue = _shortTermMemories.GetOrAdd(taskId, _ => new ConcurrentQueue<Core.Entities.Memory>());
        queue.Enqueue(memory);
        
        _logger?.LogDebug("Added short-term memory for task {TaskId}", taskId);
        return Task.CompletedTask;
    }

    public Task<List<Core.Entities.Memory>> GetShortTermAsync(string taskId, int limit = 50)
    {
        if (!_shortTermMemories.TryGetValue(taskId, out var queue))
        {
            return Task.FromResult(new List<Core.Entities.Memory>());
        }

        var memories = queue.OrderByDescending(m => m.CreatedAt).Take(limit).ToList();
        return Task.FromResult(memories);
    }

    public Task ClearShortTermAsync(string taskId)
    {
        _shortTermMemories.TryRemove(taskId, out _);
        _logger?.LogDebug("Cleared short-term memories for task {TaskId}", taskId);
        return Task.CompletedTask;
    }

    #endregion

    #region 长期记忆

    public async Task AddLongTermAsync(string agentId, Core.Entities.Memory memory)
    {
        memory.AgentId = agentId;

        var entity = new Core.Entities.Memory
        {
            Id = memory.Id,
            AgentId = agentId,
            TaskId = memory.TaskId,
            Content = memory.Content,
            Type = memory.Type,
            Importance = memory.Importance,
            Tags = memory.Tags,
            CreatedAt = memory.CreatedAt,
            AccessCount = memory.AccessCount
        };

        _dbContext.Memories.Add(entity);
        await _dbContext.SaveChangesAsync();

        _logger?.LogInformation("Added long-term memory for agent {AgentId}", agentId);
    }

    public async Task<List<Memory>> GetLongTermAsync(string agentId, int limit = 100)
    {
        var entities = await _dbContext.Memories
            .Where(m => m.AgentId == agentId)
            .OrderByDescending(m => m.CreatedAt)
            .Take(limit)
            .ToListAsync();

        return entities.Select(e => new Core.Entities.Memory
        {
            Id = e.Id,
            AgentId = e.AgentId,
            TaskId = e.TaskId,
            Content = e.Content,
            Type = e.Type,
            Importance = e.Importance,
            Tags = e.Tags,
            CreatedAt = e.CreatedAt,
            AccessCount = e.AccessCount
        }).ToList();
    }

    public async Task<List<Core.Entities.Memory>> SearchAsync(string agentId, string query, int limit = 10)
    {
        // 简单关键词搜索（实际项目可使用向量搜索）
        var keywords = query.ToLower().Split(' ', StringSplitOptions.RemoveEmptyEntries);

        var entities = await _dbContext.Memories
            .Where(m => m.AgentId == agentId)
            .Where(m => keywords.Any(k => m.Content.ToLower().Contains(k)))
            .OrderByDescending(m => m.Importance)
            .ThenByDescending(m => m.AccessCount)
            .Take(limit)
            .ToListAsync();

        // 更新访问计数
        foreach (var entity in entities)
        {
            entity.AccessCount++;
            entity.LastAccessedAt = DateTime.UtcNow;
        }
        await _dbContext.SaveChangesAsync();

        return entities.Select(e => new Core.Entities.Memory
        {
            Id = e.Id,
            AgentId = e.AgentId,
            TaskId = e.TaskId,
            Content = e.Content,
            Type = e.Type,
            Importance = e.Importance,
            Tags = e.Tags,
            CreatedAt = e.CreatedAt,
            AccessCount = e.AccessCount,
            LastAccessedAt = e.LastAccessedAt
        }).ToList();
    }

    public async Task DeleteMemoryAsync(string memoryId)
    {
        var memory = await _dbContext.Memories.FindAsync(memoryId);
        if (memory != null)
        {
            _dbContext.Memories.Remove(memory);
            await _dbContext.SaveChangesAsync();
            _logger?.LogInformation("Deleted memory {MemoryId}", memoryId);
        }
    }

    #endregion

    #region 统计

    public async Task<MemoryStats> GetStatsAsync(string agentId)
    {
        var longTermCount = await _dbContext.Memories.CountAsync(m => m.AgentId == agentId);
        var shortTermCount = _shortTermMemories.Values.Sum(q => q.Count);

        var typeDistribution = await _dbContext.Memories
            .Where(m => m.AgentId == agentId)
            .GroupBy(m => m.Type)
            .ToDictionaryAsync(g => g.Key, g => g.Count());

        return new MemoryStats
        {
            TotalCount = longTermCount + shortTermCount,
            ShortTermCount = shortTermCount,
            LongTermCount = longTermCount,
            TypeDistribution = typeDistribution.ToDictionary(
                k => ParseMemoryType(k.Key), 
                v => v.Value)
        };
    }

    #endregion

    public async Task<List<MemorySearchResult>> SemanticSearchAsync(string agentId, string query, int topK = 10)
    {
        // 降级方案：关键词搜索
        // 注：如果需要完整的语义搜索，可以注入 IEmbeddingService 和 IVectorIndex
        var keywordResults = await SearchAsync(agentId, query, topK);
        return keywordResults.Select(m => new MemorySearchResult
        {
            MemoryId = m.Id,
            Content = m.Content,
            Type = MemoryType.Context,
            Similarity = 0.5,
            Tags = new List<string>(),
            CreatedAt = m.CreatedAt
        }).ToList();
    }

    private static MemoryType ParseMemoryType(string type)
    {
        return Enum.TryParse<MemoryType>(type, true, out var result) 
            ? result 
            : MemoryType.Context;
    }

    public void Dispose()
    {
        _shortTermMemories.Clear();
    }
}
