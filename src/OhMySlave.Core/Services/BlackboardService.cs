using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 共享黑板实现
/// </summary>
public class TaskBlackboard : IBlackboard, IDisposable
{
    private readonly string _taskId;
    private readonly ConcurrentDictionary<string, BlackboardItem> _items = new();
    private readonly ConcurrentDictionary<string, List<Action<BlackboardItem>>> _subscribers = new();
    private readonly BlackboardConfig? _config;
    private readonly ILogger<TaskBlackboard>? _logger;
    private readonly Timer? _cleanupTimer;

    public string TaskId => _taskId;

    public TaskBlackboard(
        string taskId,
        BlackboardConfig? config = null,
        ILogger<TaskBlackboard>? logger = null)
    {
        _taskId = taskId;
        _config = config;
        _logger = logger;

        // 启动清理定时器
        if (_config?.ItemTtl.HasValue == true)
        {
            _cleanupTimer = new Timer(CleanupExpiredItems, null, _config.ItemTtl.Value, _config.ItemTtl.Value);
        }
    }

    public void Write(string key, object value, string agentId)
    {
        var item = new BlackboardItem
        {
            Key = key,
            Value = value,
            Type = InferType(value),
            CreatedBy = agentId,
            CreatedAt = DateTime.UtcNow,
            Metadata = new Dictionary<string, object>
            {
                ["agentId"] = agentId
            }
        };

        _items.AddOrUpdate(key, item, (_, existing) =>
        {
            existing.Value = value;
            existing.Type = item.Type;
            existing.UpdatedAt = DateTime.UtcNow;
            return existing;
        });

        _logger?.LogDebug("Blackboard write: {Key} by {AgentId}", key, agentId);
        NotifySubscribers(key, item);

        // 检查数量限制
        if (_config?.MaxItems > 0 && _items.Count > _config.MaxItems)
        {
            var oldest = _items.Values.OrderBy(i => i.CreatedAt).FirstOrDefault();
            if (oldest != null)
            {
                _items.TryRemove(oldest.Key, out _);
            }
        }
    }

    public T? Read<T>(string key)
    {
        if (_items.TryGetValue(key, out var item))
        {
            if (item.Value is T typedValue)
            {
                return typedValue;
            }
            
            // 尝试转换
            try
            {
                if (item.Value is System.Text.Json.JsonElement jsonElement)
                {
                    return System.Text.Json.JsonSerializer.Deserialize<T>(jsonElement.GetRawText());
                }
            }
            catch { }
        }

        return default;
    }

    public List<BlackboardItem> GetAll()
    {
        return _items.Values.OrderByDescending(i => i.CreatedAt).ToList();
    }

    public List<BlackboardItem> GetByType(string type)
    {
        return _items.Values.Where(i => i.Type == type).ToList();
    }

    public void Delete(string key)
    {
        if (_items.TryRemove(key, out var item))
        {
            _logger?.LogDebug("Blackboard delete: {Key}", key);
            NotifySubscribers(key, item);
        }
    }

    public void Clear()
    {
        _items.Clear();
        _logger?.LogInformation("Blackboard cleared for task {TaskId}", _taskId);
    }

    public void Subscribe(string key, Action<BlackboardItem> callback)
    {
        _subscribers.AddOrUpdate(key, new List<Action<BlackboardItem>> { callback }, (_, list) =>
        {
            list.Add(callback);
            return list;
        });
    }

    private void NotifySubscribers(string key, BlackboardItem item)
    {
        if (_subscribers.TryGetValue(key, out var callbacks))
        {
            foreach (var callback in callbacks)
            {
                try
                {
                    callback(item);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error notifying subscriber for key {Key}", key);
                }
            }
        }
    }

    private void CleanupExpiredItems(object? state)
    {
        if (_config?.ItemTtl.HasValue != true) return;

        var now = DateTime.UtcNow;
        var ttl = _config.ItemTtl.Value;
        
        // ✅ 修复：安全地获取过期键
        var expiredKeys = _items.Values
            .Where(i => now - i.CreatedAt > ttl)
            .Select(i => i.Key)
            .ToList();

        foreach (var key in expiredKeys)
        {
            if (_items.TryRemove(key, out _))
            {
                _logger?.LogDebug("Removed expired item: {Key}", key);
            }
        }

        if (expiredKeys.Any())
        {
            _logger?.LogDebug("Cleaned up {Count} expired items", expiredKeys.Count);
        }
    }

    private static string InferType(object value)
    {
        return value switch
        {
            string => "text",
            int or long or float or double or decimal => "number",
            bool => "boolean",
            System.Collections.IList => "list",
            System.Collections.IDictionary => "map",
            DateTime => "datetime",
            _ => "object"
        };
    }

    public void Dispose()
    {
        _cleanupTimer?.Dispose();
    }
}

/// <summary>
/// 黑板管理器 - 管理多个任务的黑板
/// </summary>
public class BlackboardManager
{
    private readonly ConcurrentDictionary<string, IBlackboard> _blackboards = new();
    private readonly BlackboardConfig? _defaultConfig;
    private readonly ILogger<BlackboardManager>? _logger;

    public BlackboardManager(
        BlackboardConfig? defaultConfig = null,
        ILogger<BlackboardManager>? logger = null)
    {
        _defaultConfig = defaultConfig;
        _logger = logger;
    }

    public IBlackboard GetOrCreate(string taskId)
    {
        return _blackboards.GetOrAdd(taskId, id =>
        {
            _logger?.LogDebug("Creating blackboard for task {TaskId}", id);
            return new TaskBlackboard(id, _defaultConfig, null);
        });
    }

    public bool Remove(string taskId)
    {
        if (_blackboards.TryRemove(taskId, out var blackboard))
        {
            blackboard.Clear();
            if (blackboard is IDisposable disposable)
            {
                disposable.Dispose();
            }
            _logger?.LogInformation("Removed blackboard for task {TaskId}", taskId);
            return true;
        }
        return false;
    }

    public List<string> ListTasks()
    {
        return _blackboards.Keys.ToList();
    }
}
