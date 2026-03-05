using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 任务服务接口
/// </summary>
public interface ITaskService
{
    /// <summary>
    /// 获取所有任务
    /// </summary>
    Task<IEnumerable<AgentTask>> GetAllAsync(string? teamId = null, string? userId = null);
    
    /// <summary>
    /// 获取任务详情
    /// </summary>
    Task<AgentTask?> GetByIdAsync(string id);
    
    /// <summary>
    /// 创建任务
    /// </summary>
    Task<AgentTask> CreateAsync(AgentTask task);
    
    /// <summary>
    /// 更新任务
    /// </summary>
    Task UpdateAsync(AgentTask task);
    
    /// <summary>
    /// 删除任务
    /// </summary>
    Task DeleteAsync(string id);
    
    /// <summary>
    /// 取消任务
    /// </summary>
    Task<bool> CancelAsync(string id);
    
    /// <summary>
    /// 重试任务
    /// </summary>
    Task<AgentTask> RetryAsync(string id);
    
    /// <summary>
    /// 获取任务日志
    /// </summary>
    Task<IEnumerable<Log>> GetLogsAsync(string taskId);
    
    /// <summary>
    /// 获取任务统计
    /// </summary>
    Task<TaskStatistics> GetStatisticsAsync(string? teamId = null, DateTime? startDate = null, DateTime? endDate = null);
}

/// <summary>
/// 任务统计
/// </summary>
public class TaskStatistics
{
    public int Total { get; set; }
    public int Pending { get; set; }
    public int Processing { get; set; }
    public int Completed { get; set; }
    public int Failed { get; set; }
    public double AvgDuration { get; set; }
    public double TotalCost { get; set; }
    public double SuccessRate => Total > 0 ? (double)Completed / Total * 100 : 0;
}
