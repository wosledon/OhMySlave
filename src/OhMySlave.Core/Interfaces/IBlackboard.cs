namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 共享黑板接口
/// </summary>
public interface IBlackboard
{
    string TaskId { get; }
    
    // 写入数据
    void Write(string key, object value, string agentId);
    
    // 读取数据
    T? Read<T>(string key);
    
    // 获取所有数据
    List<BlackboardItem> GetAll();
    
    // 获取特定类型的数据
    List<BlackboardItem> GetByType(string type);
    
    // 删除数据
    void Delete(string key);
    
    // 清空
    void Clear();
    
    // 订阅变化
    void Subscribe(string key, Action<BlackboardItem> callback);
}

/// <summary>
/// 黑板数据项
/// </summary>
public class BlackboardItem
{
    public string Key { get; set; } = string.Empty;
    public object? Value { get; set; }
    public string Type { get; set; } = "data";
    public string CreatedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    
    // 元数据
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// 黑板配置
/// </summary>
public class BlackboardConfig
{
    public int MaxItems { get; set; } = 1000;
    public TimeSpan? ItemTtl { get; set; }
    public bool PersistToFile { get; set; }
    public string? PersistPath { get; set; }
}
