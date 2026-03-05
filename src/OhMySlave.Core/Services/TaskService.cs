using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 任务服务实现
/// </summary>
public class TaskService : ITaskService
{
    private readonly IRepository<AgentTask> _taskRepository;
    private readonly IRepository<Log> _logRepository;
    private readonly IAgentOrchestratorService _orchestratorService;
    private readonly ILogger<TaskService> _logger;

    public TaskService(
        IRepository<AgentTask> taskRepository,
        IRepository<Log> logRepository,
        IAgentOrchestratorService orchestratorService,
        ILogger<TaskService> logger)
    {
        _taskRepository = taskRepository;
        _logRepository = logRepository;
        _orchestratorService = orchestratorService;
        _logger = logger;
    }

    public async Task<IEnumerable<AgentTask>> GetAllAsync(string? teamId = null, string? userId = null)
    {
        var tasks = await _taskRepository.GetAllAsync();
        
        if (!string.IsNullOrEmpty(teamId))
            tasks = tasks.Where(t => t.TeamId == teamId);
        
        if (!string.IsNullOrEmpty(userId))
            tasks = tasks.Where(t => t.UserId == userId);
        
        return tasks.OrderByDescending(t => t.CreatedAt);
    }

    public async Task<AgentTask?> GetByIdAsync(string id)
    {
        return await _taskRepository.GetByIdAsync(id);
    }

    public async Task<AgentTask> CreateAsync(AgentTask task)
    {
        return await _taskRepository.AddAsync(task);
    }

    public async Task UpdateAsync(AgentTask task)
    {
        await _taskRepository.UpdateAsync(task);
    }

    public async Task DeleteAsync(string id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task != null)
            await _taskRepository.DeleteAsync(task);
    }

    public async Task<bool> CancelAsync(string id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null || task.Status != TaskStatusEnum.Processing)
            return false;

        var cancelled = await _orchestratorService.CancelTaskAsync(id);
        if (cancelled)
        {
            task.Status = TaskStatusEnum.Failed;
            task.Error = "Cancelled by user";
            task.CompletedAt = DateTime.UtcNow;
            await _taskRepository.UpdateAsync(task);
            
            await _logRepository.AddAsync(new Log
            {
                TaskId = id,
                Level = LogLevelEnum.Warning,
                Message = "Task cancelled by user",
                Timestamp = DateTime.UtcNow
            });
        }
        
        return cancelled;
    }

    public async Task<AgentTask> RetryAsync(string id)
    {
        var originalTask = await _taskRepository.GetByIdAsync(id);
        if (originalTask == null)
            throw new ArgumentException($"Task {id} not found");

        // 创建新任务
        var newTask = new AgentTask
        {
            TeamId = originalTask.TeamId,
            UserId = originalTask.UserId,
            Title = originalTask.Title,
            Description = originalTask.Description,
            Status = TaskStatusEnum.Pending,
            Priority = originalTask.Priority
        };

        await _taskRepository.AddAsync(newTask);

        // 记录日志
        await _logRepository.AddAsync(new Log
        {
            TaskId = newTask.Id,
            Level = LogLevelEnum.Info,
            Message = $"Task retried from original task {id}",
            Timestamp = DateTime.UtcNow
        });

        // ✅ 修复：异步执行任务，使用 CancellationToken.None 并改进错误处理
        _ = Task.Run(async () =>
        {
            var cts = new CancellationTokenSource();
            try
            {
                var result = await _orchestratorService.ExecuteTaskAsync(
                    newTask.TeamId,
                    newTask.Description,
                    newTask.UserId,
                    cts.Token);

                // 任务执行完成后无需额外处理，结果已在 Orchestrator 中保存
                _logger.LogInformation("Retry task {TaskId} completed with status {Status}", 
                    newTask.Id, result.Success ? "Success" : "Failed");
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Retry task {TaskId} was cancelled", newTask.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Retry task {TaskId} failed", newTask.Id);
            }
        });

        return newTask;
    }

    public async Task<IEnumerable<Log>> GetLogsAsync(string taskId)
    {
        var logs = await _logRepository.GetAllAsync();
        return logs.Where(l => l.TaskId == taskId).OrderBy(l => l.Timestamp);
    }

    public async Task<TaskStatistics> GetStatisticsAsync(string? teamId = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        var tasks = await _taskRepository.GetAllAsync();
        
        if (!string.IsNullOrEmpty(teamId))
            tasks = tasks.Where(t => t.TeamId == teamId);
        
        if (startDate.HasValue)
            tasks = tasks.Where(t => t.CreatedAt >= startDate.Value);
        
        if (endDate.HasValue)
            tasks = tasks.Where(t => t.CreatedAt <= endDate.Value);

        var taskList = tasks.ToList();
        var completedTasks = taskList.Where(t => t.Status == TaskStatusEnum.Completed).ToList();

        return new TaskStatistics
        {
            Total = taskList.Count,
            Pending = taskList.Count(t => t.Status == TaskStatusEnum.Pending),
            Processing = taskList.Count(t => t.Status == TaskStatusEnum.Processing),
            Completed = taskList.Count(t => t.Status == TaskStatusEnum.Completed),
            Failed = taskList.Count(t => t.Status == TaskStatusEnum.Failed),
            AvgDuration = completedTasks.Any() 
                ? completedTasks.Average(t => (t.CompletedAt - t.StartedAt)?.TotalSeconds ?? 0) 
                : 0,
            TotalCost = taskList.Sum(t => t.Cost)
        };
    }
}
