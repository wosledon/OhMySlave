using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Services;

/// <summary>
/// 内存消息总线实现
/// </summary>
public class InMemoryMessageBus : IMessageBus
{
    // 每个 Agent 的消息队列
    private readonly ConcurrentDictionary<string, ConcurrentQueue<AgentMessage>> _queues = new();
    
    // 订阅者
    private readonly ConcurrentDictionary<string, List<Action<AgentMessage>>> _subscribers = new();
    
    private readonly ILogger<InMemoryMessageBus> _logger;

    public InMemoryMessageBus(ILogger<InMemoryMessageBus> logger)
    {
        _logger = logger;
    }

    public Task SendAsync(AgentMessage message)
    {
        // 发送给特定 Agent
        var queue = _queues.GetOrAdd(message.To, _ => new ConcurrentQueue<AgentMessage>());
        queue.Enqueue(message);
        
        _logger?.LogDebug("Message sent from {From} to {To}: {Type}", 
            message.From, message.To, message.Type);
        
        // 通知订阅者
        if (_subscribers.TryGetValue(message.To, out var handlers))
        {
            foreach (var handler in handlers)
            {
                try
                {
                    handler(message);
                }
                catch (Exception ex)
                {
                    _logger?.LogError(ex, "Error notifying message handler");
                }
            }
        }
        
        return Task.CompletedTask;
    }

    public Task BroadcastAsync(string taskId, AgentMessage message)
    {
        message.To = "All";
        
        // 广播给所有 Agent
        foreach (var queue in _queues.Values)
        {
            queue.Enqueue(message);
        }
        
        _logger?.LogDebug("Message broadcast to task {TaskId}: {Type}", taskId, message.Type);
        
        return Task.CompletedTask;
    }

    public Task<List<AgentMessage>> ReceiveAsync(string agentId, int limit = 50)
    {
        var messages = new List<AgentMessage>();
        
        if (_queues.TryGetValue(agentId, out var queue))
        {
            while (messages.Count < limit && queue.TryDequeue(out var message))
            {
                messages.Add(message);
            }
        }
        
        return Task.FromResult(messages);
    }

    public Task MarkAsReadAsync(string messageId, string agentId)
    {
        // 在实际实现中可能需要持久化
        return Task.CompletedTask;
    }

    public void Subscribe(string agentId, Action<AgentMessage> handler)
    {
        _subscribers.AddOrUpdate(agentId, 
            new List<Action<AgentMessage>> { handler },
            (_, list) =>
            {
                list.Add(handler);
                return list;
            });
        
        _logger?.LogDebug("Agent {AgentId} subscribed to messages", agentId);
    }

    public void Unsubscribe(string agentId)
    {
        _subscribers.TryRemove(agentId, out _);
        _queues.TryRemove(agentId, out _);
        
        _logger?.LogDebug("Agent {AgentId} unsubscribed from messages", agentId);
    }
}
