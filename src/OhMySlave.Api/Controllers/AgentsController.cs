using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OhMySlave.Api.Models;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Api.Controllers;

/// <summary>
/// Agent 管理 API
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AgentsController : ControllerBase
{
    private readonly IRepository<Agent> _repository;
    private readonly IAgentTeamService _teamService;
    private readonly ILogger<AgentsController> _logger;

    public AgentsController(IRepository<Agent> repository, IAgentTeamService teamService, ILogger<AgentsController> logger)
    {
        _repository = repository;
        _teamService = teamService;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有 Agent（可选筛选）
    /// </summary>
    /// <param name="teamId">团队 ID（可选）</param>
    /// <param name="isActive">是否激活（可选）</param>
    /// <param name="role">角色（可选）</param>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Agent>>> GetAll(
        [FromQuery] string? teamId = null,
        [FromQuery] bool? isActive = null,
        [FromQuery] string? role = null)
    {
        var allAgents = await _teamService.GetAllAgentsAsync();
        
        var query = allAgents.AsQueryable();

        if (!string.IsNullOrEmpty(teamId))
        {
            query = query.Where(a => a.TeamId == teamId);
        }

        if (isActive.HasValue)
        {
            query = query.Where(a => a.IsActive == isActive.Value);
        }

        if (!string.IsNullOrEmpty(role))
        {
            query = query.Where(a => a.Role == role);
        }

        return Ok(query.ToList());
    }

    /// <summary>
    /// 获取单个 Agent
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<Agent>> GetById(string id)
    {
        var agent = await _repository.GetByIdAsync(id);
        if (agent == null)
            return NotFound();
        return Ok(agent);
    }

    /// <summary>
    /// 创建 Agent
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<Agent>> Create([FromBody] CreateAgentRequest request)
    {
        // 验证必填字段
        if (string.IsNullOrWhiteSpace(request.TeamId))
        {
            return BadRequest(new { message = "必须指定所属团队" });
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "Agent 名称不能为空" });
        }

        if (request.Name.Length > 100)
        {
            return BadRequest(new { message = "Agent 名称不能超过 100 个字符" });
        }

        if (string.IsNullOrWhiteSpace(request.Role))
        {
            return BadRequest(new { message = "Agent 角色不能为空" });
        }

        if (string.IsNullOrWhiteSpace(request.LlmProviderId))
        {
            return BadRequest(new { message = "必须指定 LLM 提供商" });
        }

        // 验证团队是否存在
        var team = await _teamService.GetByIdAsync(request.TeamId);
        if (team == null)
        {
            _logger.LogWarning("尝试为不存在的团队创建 Agent：{TeamId}", request.TeamId);
            return BadRequest(new { message = "指定的团队不存在" });
        }

        var agent = new Agent
        {
            TeamId = request.TeamId,
            Name = request.Name.Trim(),
            Role = request.Role.Trim(),
            SystemPrompt = request.SystemPrompt?.Trim(),
            LlmProviderId = request.LlmProviderId,
            ModelName = request.ModelName?.Trim() ?? string.Empty,
            Temperature = Math.Clamp(request.Temperature, 0, 2),
            MaxTokens = request.MaxTokens.HasValue && request.MaxTokens > 0 ? request.MaxTokens : null,
            Tools = request.Tools != null ? System.Text.Json.JsonSerializer.Serialize(request.Tools) : null,
            OrderIndex = request.OrderIndex,
            IsActive = true
        };

        try
        {
            var created = await _repository.AddAsync(agent);
            _logger.LogInformation("Agent 创建成功：{Id}, {Name}, Team: {TeamId}", created.Id, created.Name, request.TeamId);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建 Agent 失败：{Name}", request.Name);
            return StatusCode(500, new { message = "创建 Agent 失败，请稍后重试" });
        }
    }

    /// <summary>
    /// 更新 Agent
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateAgentRequest request)
    {
        // 验证必填字段
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "Agent 名称不能为空" });
        }

        if (request.Name.Length > 100)
        {
            return BadRequest(new { message = "Agent 名称不能超过 100 个字符" });
        }

        if (string.IsNullOrWhiteSpace(request.Role))
        {
            return BadRequest(new { message = "Agent 角色不能为空" });
        }

        if (string.IsNullOrWhiteSpace(request.LlmProviderId))
        {
            return BadRequest(new { message = "必须指定 LLM 提供商" });
        }

        var existing = await _repository.GetByIdAsync(id);
        if (existing == null)
        {
            _logger.LogWarning("尝试更新不存在的 Agent：{Id}", id);
            return NotFound(new { message = "Agent 不存在" });
        }

        existing.Name = request.Name.Trim();
        existing.Role = request.Role.Trim();
        existing.SystemPrompt = request.SystemPrompt?.Trim();
        existing.LlmProviderId = request.LlmProviderId;
        existing.ModelName = request.ModelName?.Trim() ?? string.Empty;
        existing.Temperature = Math.Clamp(request.Temperature, 0, 2);
        existing.MaxTokens = request.MaxTokens.HasValue && request.MaxTokens > 0 ? request.MaxTokens : null;
        existing.Tools = request.Tools != null ? System.Text.Json.JsonSerializer.Serialize(request.Tools) : null;
        existing.OrderIndex = request.OrderIndex;
        existing.IsActive = request.IsActive;

        try
        {
            await _repository.UpdateAsync(existing);
            _logger.LogInformation("Agent 更新成功：{Id}, {Name}", id, existing.Name);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新 Agent 失败：{Id}", id);
            return StatusCode(500, new { message = "更新 Agent 失败，请稍后重试" });
        }
    }

    /// <summary>
    /// 删除 Agent
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var agent = await _repository.GetByIdAsync(id);
        if (agent == null)
        {
            _logger.LogWarning("尝试删除不存在的 Agent：{Id}", id);
            return NotFound(new { message = "Agent 不存在" });
        }

        try
        {
            await _repository.DeleteAsync(agent);
            _logger.LogInformation("Agent 删除成功：{Id}, {Name}", id, agent.Name);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除 Agent 失败：{Id}", id);
            return StatusCode(500, new { message = "删除 Agent 失败，请稍后重试" });
        }
    }

    /// <summary>
    /// 启用 Agent
    /// </summary>
    [HttpPatch("{id}/enable")]
    public async Task<IActionResult> Enable(string id)
    {
        var agent = await _repository.GetByIdAsync(id);
        if (agent == null)
        {
            _logger.LogWarning("尝试启用不存在的 Agent：{Id}", id);
            return NotFound(new { message = "Agent 不存在" });
        }

        if (agent.IsActive)
        {
            return Ok(new { message = "Agent 已经是启用状态" });
        }

        agent.IsActive = true;
        await _repository.UpdateAsync(agent);
        _logger.LogInformation("Agent 启用：{Id}, {Name}", id, agent.Name);
        return NoContent();
    }

    /// <summary>
    /// 禁用 Agent
    /// </summary>
    [HttpPatch("{id}/disable")]
    public async Task<IActionResult> Disable(string id)
    {
        var agent = await _repository.GetByIdAsync(id);
        if (agent == null)
        {
            _logger.LogWarning("尝试禁用不存在的 Agent：{Id}", id);
            return NotFound(new { message = "Agent 不存在" });
        }

        if (!agent.IsActive)
        {
            return Ok(new { message = "Agent 已经是禁用状态" });
        }

        agent.IsActive = false;
        await _repository.UpdateAsync(agent);
        _logger.LogInformation("Agent 禁用：{Id}, {Name}", id, agent.Name);
        return NoContent();
    }
}
