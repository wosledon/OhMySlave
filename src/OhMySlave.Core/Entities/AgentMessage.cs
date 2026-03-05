namespace OhMySlave.Core.Entities;

/// <summary>
/// 消息类型
/// </summary>
public enum AgentMessageType
{
    Task,           // 任务分配
    Request,        // 请求帮助
    Response,       // 响应
    Information,    // 信息共享
    Command,        // 命令
    Status,         // 状态更新
    Complete,       // 完成通知
    Error           // 错误通知
}

/// <summary>
/// 消息优先级
/// </summary>
public enum MessagePriority
{
    Low = 0,
    Normal = 1,
    High = 2,
    Urgent = 3
}

/// <summary>
/// Agent 消息
/// </summary>
public class AgentMessage
{
    public string Id { get; set; } = Guid.NewGuid().ToString();
    public string From { get; set; } = string.Empty;  // Agent ID
    public string To { get; set; } = string.Empty;    // Agent ID or "All"
    public AgentMessageType Type { get; set; }
    public MessagePriority Priority { get; set; } = MessagePriority.Normal;
    
    // 内容
    public string Content { get; set; } = string.Empty;
    public string? Summary { get; set; }  // 内容摘要
    
    // 元数据
    public Dictionary<string, object>? Metadata { get; set; }
    
    // 上下文
    public string TaskId { get; set; } = string.Empty;
    public string ThreadId { get; set; } = string.Empty;  // 对话线程 ID
    public string? InReplyTo { get; set; }  // 回复的消息 ID
    
    // 时间戳
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    
    // 状态
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
}

/// <summary>
/// 消息总线接口
/// </summary>
public interface IMessageBus
{
    // 发送消息
    Task SendAsync(AgentMessage message);
    
    // 广播消息
    Task BroadcastAsync(string taskId, AgentMessage message);
    
    // 接收消息
    Task<List<AgentMessage>> ReceiveAsync(string agentId, int limit = 50);
    
    // 标记为已读
    Task MarkAsReadAsync(string messageId, string agentId);
    
    // 订阅消息
    void Subscribe(string agentId, Action<AgentMessage> handler);
    
    // 取消订阅
    void Unsubscribe(string agentId);
}
