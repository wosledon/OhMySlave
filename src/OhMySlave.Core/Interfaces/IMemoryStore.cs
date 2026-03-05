namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 记忆类型
/// </summary>
public enum MemoryType
{
    Fact,       // 事实
    Experience, // 经验
    Skill,      // 技能
    Context     // 上下文
}

/// <summary>
/// 记忆存储接口
/// </summary>
public interface IMemoryStore
{
    // 短期记忆
    Task AddShortTermAsync(string taskId, Core.Entities.Memory memory);
    Task<List<Core.Entities.Memory>> GetShortTermAsync(string taskId, int limit = 50);
    Task ClearShortTermAsync(string taskId);
    
    // 长期记忆
    Task AddLongTermAsync(string agentId, Core.Entities.Memory memory);
    Task<List<Core.Entities.Memory>> GetLongTermAsync(string agentId, int limit = 100);
    Task<List<Core.Entities.Memory>> SearchAsync(string agentId, string query, int limit = 10);
    
    /// <summary>
    /// 语义搜索（向量相似度搜索）
    /// </summary>
    Task<List<MemorySearchResult>> SemanticSearchAsync(string agentId, string query, int topK = 10);
    
    Task DeleteMemoryAsync(string memoryId);
    
    // 统计
    Task<MemoryStats> GetStatsAsync(string agentId);
}

/// <summary>
/// 记忆统计
/// </summary>
public class MemoryStats
{
    public int TotalCount { get; set; }
    public int ShortTermCount { get; set; }
    public int LongTermCount { get; set; }
    public Dictionary<MemoryType, int> TypeDistribution { get; set; } = new();
}

/// <summary>
/// 记忆搜索结果
/// </summary>
public class MemorySearchResult
{
    public string MemoryId { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public MemoryType Type { get; set; }
    public double Similarity { get; set; }
    public List<string> Tags { get; set; } = new();
    public DateTime CreatedAt { get; set; }
}
