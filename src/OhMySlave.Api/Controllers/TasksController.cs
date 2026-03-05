using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OhMySlave.Api.Models;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Api.Controllers;

/// <summary>
/// 任务管理 API
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;
    private readonly IAgentOrchestratorService _orchestratorService;
    private readonly IRepository<AgentTask> _taskRepository;
    private readonly IAgentTeamService _teamService;
    private readonly ILogger<TasksController> _logger;

    public TasksController(
        ITaskService taskService,
        IAgentOrchestratorService orchestratorService,
        IRepository<AgentTask> taskRepository,
        IAgentTeamService teamService,
        ILogger<TasksController> logger)
    {
        _taskService = taskService;
        _orchestratorService = orchestratorService;
        _taskRepository = taskRepository;
        _teamService = teamService;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有任务
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AgentTask>>> GetAll(
        [FromQuery] string? teamId,
        [FromQuery] string? userId)
    {
        var tasks = await _taskService.GetAllAsync(teamId, userId);
        return Ok(tasks);
    }

    /// <summary>
    /// 获取任务详情
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AgentTask>> GetById(string id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null)
            return NotFound();
        return Ok(task);
    }

    /// <summary>
    /// 获取任务统计
    /// </summary>
    [HttpGet("stats")]
    public async Task<ActionResult<object>> GetStatistics(
        [FromQuery] string? teamId,
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate)
    {
        var stats = await _taskService.GetStatisticsAsync(teamId, startDate, endDate);
        return Ok(stats);
    }

    /// <summary>
    /// 获取任务日志
    /// </summary>
    [HttpGet("{id}/logs")]
    public async Task<ActionResult<IEnumerable<Log>>> GetLogs(string id)
    {
        var logs = await _taskService.GetLogsAsync(id);
        return Ok(logs);
    }

    /// <summary>
    /// 创建并执行任务
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AgentTask>> CreateAndExecute([FromBody] CreateTaskRequest request)
    {
        // 验证必填字段
        if (string.IsNullOrWhiteSpace(request.TeamId))
        {
            return BadRequest(new { message = "必须指定所属团队" });
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "任务标题不能为空" });
        }

        if (request.Title.Length > 200)
        {
            return BadRequest(new { message = "任务标题不能超过 200 个字符" });
        }

        if (string.IsNullOrWhiteSpace(request.Description))
        {
            return BadRequest(new { message = "任务描述不能为空" });
        }

        // 验证团队是否存在
        var team = await _teamService.GetByIdAsync(request.TeamId);
        if (team == null)
        {
            _logger.LogWarning("尝试为不存在的团队创建任务：{TeamId}", request.TeamId);
            return BadRequest(new { message = $"Team '{request.TeamId}' not found" });
        }

        if (team.Status != Core.Enums.TeamStatus.Active)
        {
            return BadRequest(new { message = $"Team '{team.Name}' is not active" });
        }

        var task = new AgentTask
        {
            TeamId = request.TeamId,
            UserId = request.UserId,
            Title = request.Title.Trim(),
            Description = request.Description.Trim(),
            Status = TaskStatusEnum.Pending,
            Priority = request.Priority
        };

        try
        {
            await _taskService.CreateAsync(task);
            _logger.LogInformation("任务创建成功：{TaskId}, {Title}", task.Id, task.Title);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建任务失败：{Title}", request.Title);
            return StatusCode(500, new { message = "创建任务失败，请稍后重试" });
        }

        // 异步执行任务
        _ = Task.Run(async () =>
        {
            try
            {
                var result = await _orchestratorService.ExecuteTaskAsync(
                    task.TeamId,
                    task.Description,
                    task.UserId);

                _logger.LogInformation("Task {TaskId} executed with result: {Success}", task.Id, result.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Task {TaskId} execution failed", task.Id);
            }
        });

        return CreatedAtAction(nameof(GetById), new { id = task.Id }, task);
    }

    /// <summary>
    /// 立即执行任务
    /// </summary>
    [HttpPost("{id}/execute")]
    public async Task<ActionResult<object>> Execute(string id)
    {
        var task = await _taskService.GetByIdAsync(id);
        if (task == null)
        {
            _logger.LogWarning("尝试执行不存在的任务：{Id}", id);
            return NotFound(new { message = "任务不存在" });
        }

        if (task.Status == TaskStatusEnum.Processing)
        {
            return BadRequest(new { message = "Task is already running" });
        }

        if (task.Status == TaskStatusEnum.Completed)
        {
            return BadRequest(new { message = "任务已完成，无法重复执行" });
        }

        // 验证团队是否存在且处于活动状态
        var team = await _teamService.GetByIdAsync(task.TeamId);
        if (team == null)
        {
            _logger.LogWarning("任务 {Id} 所属团队不存在：{TeamId}", id, task.TeamId);
            return BadRequest(new { message = $"Team '{task.TeamId}' not found" });
        }

        if (team.Status != Core.Enums.TeamStatus.Active)
        {
            return BadRequest(new { message = $"Team '{team.Name}' is not active" });
        }

        task.Status = TaskStatusEnum.Processing;
        task.StartedAt = DateTime.UtcNow;
        await _taskService.UpdateAsync(task);

        // 异步执行
        _ = Task.Run(async () =>
        {
            try
            {
                var result = await _orchestratorService.ExecuteTaskAsync(
                    task.TeamId,
                    task.Description,
                    task.UserId);

                _logger.LogInformation("Task {TaskId} executed with result: {Success}", task.Id, result.Success);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Task {TaskId} execution failed", task.Id);
            }
        });

        return Ok(new { taskId = task.Id, status = "started" });
    }

    /// <summary>
    /// 取消任务
    /// </summary>
    [HttpPost("{id}/cancel")]
    public async Task<IActionResult> Cancel(string id)
    {
        var cancelled = await _taskService.CancelAsync(id);
        if (!cancelled)
            return NotFound();
        return NoContent();
    }

    /// <summary>
    /// 重试任务
    /// </summary>
    [HttpPost("{id}/retry")]
    public async Task<ActionResult<AgentTask>> Retry(string id)
    {
        try
        {
            var newTask = await _taskService.RetryAsync(id);
            return CreatedAtAction(nameof(GetById), new { id = newTask.Id }, newTask);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "重试任务失败：{Id}", id);
            return StatusCode(500, new { message = "重试任务失败，请稍后重试" });
        }
    }

    /// <summary>
    /// 更新任务
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateTaskRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new { message = "任务标题不能为空" });
        }

        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null)
        {
            return NotFound(new { message = "任务不存在" });
        }

        if (task.Status == TaskStatusEnum.Completed || task.Status == TaskStatusEnum.Failed)
        {
            return BadRequest(new { message = "已完成或失败的任务不能修改" });
        }

        task.Title = request.Title.Trim();
        task.Description = request.Description?.Trim();
        task.Priority = request.Priority;

        try
        {
            await _taskRepository.UpdateAsync(task);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新任务失败：{Id}", id);
            return StatusCode(500, new { message = "更新任务失败" });
        }
    }

    /// <summary>
    /// 删除任务
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var task = await _taskRepository.GetByIdAsync(id);
        if (task == null)
        {
            return NotFound(new { message = "任务不存在" });
        }

        if (task.Status == TaskStatusEnum.Processing)
        {
            return BadRequest(new { message = "不能删除正在执行的任务" });
        }

        try
        {
            await _taskRepository.DeleteAsync(task);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除任务失败：{Id}", id);
            return StatusCode(500, new { message = "删除任务失败" });
        }
    }
}
