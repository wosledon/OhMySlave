using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OhMySlave.Api.Models;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Api.Controllers;

/// <summary>
/// Team 管理 API
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TeamsController : ControllerBase
{
    private readonly IAgentTeamService _teamService;
    private readonly ITeamTemplateService _templateService;
    private readonly IRepository<Agent> _agentRepository;
    private readonly ILogger<TeamsController> _logger;

    public TeamsController(
        IAgentTeamService teamService,
        ITeamTemplateService templateService,
        IRepository<Agent> agentRepository,
        ILogger<TeamsController> logger)
    {
        _teamService = teamService;
        _templateService = templateService;
        _agentRepository = agentRepository;
        _logger = logger;
    }

    /// <summary>
    /// 获取所有 Teams
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<AgentTeam>>> GetAll()
    {
        var teams = await _teamService.GetAllAsync();
        return Ok(teams);
    }

    /// <summary>
    /// 获取激活的 Teams
    /// </summary>
    [HttpGet("active")]
    public async Task<ActionResult<IEnumerable<AgentTeam>>> GetActive()
    {
        var teams = await _teamService.GetActiveAsync();
        return Ok(teams);
    }

    /// <summary>
    /// 获取 Team 详情（包含 Agents）
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<AgentTeam>> GetById(string id)
    {
        var team = await _teamService.GetByIdWithAgentsAsync(id);
        if (team == null)
            return NotFound();
        return Ok(team);
    }

    /// <summary>
    /// 创建 Team
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<AgentTeam>> Create([FromBody] CreateTeamRequest request)
    {
        // 验证必填字段
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "团队名称不能为空" });
        }

        if (request.Name.Length > 100)
        {
            return BadRequest(new { message = "团队名称不能超过 100 个字符" });
        }

        // 验证工作流类型
        var workflowType = request.GetWorkflowType();
        if (!Enum.IsDefined(typeof(Core.Enums.WorkflowType), workflowType))
        {
            return BadRequest(new { message = "无效的工作流类型" });
        }

        var team = new AgentTeam
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            WorkflowType = workflowType,
            WorkflowConfig = request.WorkflowConfig
        };

        var agents = new List<Agent>();
        if (request.Agents != null && request.Agents.Count > 0)
        {
            foreach (var agentReq in request.Agents)
            {
                if (string.IsNullOrWhiteSpace(agentReq.Name))
                {
                    return BadRequest(new { message = "Agent 名称不能为空" });
                }
                if (string.IsNullOrWhiteSpace(agentReq.Role))
                {
                    return BadRequest(new { message = "Agent 角色不能为空" });
                }
                if (string.IsNullOrWhiteSpace(agentReq.LlmProviderId))
                {
                    return BadRequest(new { message = "Agent 必须指定 LLM 提供商" });
                }

                agents.Add(new Agent
                {
                    Name = agentReq.Name.Trim(),
                    Role = agentReq.Role.Trim(),
                    SystemPrompt = agentReq.SystemPrompt?.Trim(),
                    LlmProviderId = agentReq.LlmProviderId,
                    ModelName = agentReq.ModelName?.Trim() ?? string.Empty,
                    Temperature = agentReq.Temperature,
                    MaxTokens = agentReq.MaxTokens,
                    Tools = agentReq.Tools != null ? System.Text.Json.JsonSerializer.Serialize(agentReq.Tools) : null,
                    OrderIndex = agentReq.OrderIndex,
                    IsActive = true
                });
            }
        }

        try
        {
            var created = await _teamService.CreateAsync(team, agents);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "创建团队失败：{Name}", request.Name);
            return StatusCode(500, new { message = "创建团队失败，请稍后重试" });
        }
    }

    /// <summary>
    /// 更新 Team
    /// </summary>
    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] UpdateTeamRequest request)
    {
        // 验证必填字段
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "团队名称不能为空" });
        }

        if (request.Name.Length > 100)
        {
            return BadRequest(new { message = "团队名称不能超过 100 个字符" });
        }

        var existing = await _teamService.GetByIdAsync(id);
        if (existing == null)
        {
            _logger.LogWarning("尝试更新不存在的团队：{Id}", id);
            return NotFound(new { message = "团队不存在" });
        }

        // 验证工作流类型
        var workflowType = request.GetWorkflowType();
        if (!Enum.IsDefined(typeof(Core.Enums.WorkflowType), workflowType))
        {
            return BadRequest(new { message = "无效的工作流类型" });
        }

        existing.Name = request.Name.Trim();
        existing.Description = request.Description?.Trim();
        existing.WorkflowType = workflowType;
        existing.WorkflowConfig = request.WorkflowConfig;

        try
        {
            await _teamService.UpdateAsync(existing);
            _logger.LogInformation("团队更新成功：{Id}, {Name}", id, existing.Name);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "更新团队失败：{Id}", id);
            return StatusCode(500, new { message = "更新团队失败，请稍后重试" });
        }
    }

    /// <summary>
    /// 删除 Team
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var existing = await _teamService.GetByIdWithAgentsAsync(id);
        if (existing == null)
        {
            _logger.LogWarning("尝试删除不存在的团队：{Id}", id);
            return NotFound(new { message = "团队不存在" });
        }

        // 检查是否有关联的活跃任务
        var agentCount = existing.Agents?.Count ?? 0;
        if (agentCount > 0)
        {
            _logger.LogInformation("删除团队 {Id}，将级联删除 {Count} 个 Agents", id, agentCount);
        }

        try
        {
            await _teamService.DeleteAsync(id);
            _logger.LogInformation("团队删除成功：{Id}, {Name}", id, existing.Name);
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "删除团队失败：{Id}", id);
            return StatusCode(500, new { message = "删除团队失败，请稍后重试" });
        }
    }

    /// <summary>
    /// 克隆 Team
    /// </summary>
    [HttpPost("{id}/clone")]
    public async Task<ActionResult<AgentTeam>> Clone(string id, [FromBody] CloneTeamRequest request)
    {
        try
        {
            var cloned = await _teamService.CloneAsync(id, request.NewName);
            return CreatedAtAction(nameof(GetById), new { id = cloned.Id }, cloned);
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// 导出 Team 配置
    /// </summary>
    [HttpGet("{id}/export")]
    public async Task<ActionResult<object>> Export(string id)
    {
        try
        {
            var json = await _teamService.ExportAsync(id);
            return Ok(new { config = json });
        }
        catch (InvalidOperationException ex)
        {
            return NotFound(new { message = ex.Message });
        }
    }

    /// <summary>
    /// 导入 Team 配置
    /// </summary>
    [HttpPost("import")]
    public async Task<ActionResult<AgentTeam>> Import([FromBody] ImportTeamRequest request)
    {
        try
        {
            var imported = await _teamService.ImportAsync(request.JsonConfig);
            return CreatedAtAction(nameof(GetById), new { id = imported.Id }, imported);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    /// <summary>
    /// 从模板创建 Team
    /// </summary>
    [HttpPost("from-template")]
    public async Task<ActionResult<AgentTeam>> CreateFromTemplate([FromBody] CreateTeamFromTemplateRequest request)
    {
        try
        {
            var team = await _templateService.CreateTeamFromTemplateAsync(
                request.TemplateId, request.TeamName, request.OwnerId);
            return CreatedAtAction(nameof(GetById), new { id = team.Id }, team);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    #region Agents

    /// <summary>
    /// 获取 Team 下所有 Agents
    /// </summary>
    [HttpGet("{teamId}/agents")]
    public async Task<ActionResult<IEnumerable<Agent>>> GetAgents(string teamId)
    {
        var team = await _teamService.GetByIdWithAgentsAsync(teamId);
        if (team == null)
            return NotFound();
        return Ok(team.Agents);
    }

    /// <summary>
    /// 为 Team 添加 Agent
    /// </summary>
    [HttpPost("{teamId}/agents")]
    public async Task<ActionResult<Agent>> AddAgent(string teamId, [FromBody] CreateAgentRequest request)
    {
        // 验证必填字段
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new { message = "Agent 名称不能为空" });
        }

        if (string.IsNullOrWhiteSpace(request.Role))
        {
            return BadRequest(new { message = "Agent 角色不能为空" });
        }

        if (string.IsNullOrWhiteSpace(request.LlmProviderId))
        {
            return BadRequest(new { message = "Agent 必须指定 LLM 提供商" });
        }

        var team = await _teamService.GetByIdAsync(teamId);
        if (team == null)
        {
            _logger.LogWarning("尝试为不存在的团队添加 Agent：{TeamId}", teamId);
            return NotFound(new { message = "团队不存在" });
        }

        var agent = new Agent
        {
            TeamId = teamId,
            Name = request.Name.Trim(),
            Role = request.Role.Trim(),
            SystemPrompt = request.SystemPrompt?.Trim(),
            LlmProviderId = request.LlmProviderId,
            ModelName = request.ModelName?.Trim() ?? string.Empty,
            Temperature = request.Temperature,
            MaxTokens = request.MaxTokens,
            Tools = request.Tools != null ? System.Text.Json.JsonSerializer.Serialize(request.Tools) : null,
            OrderIndex = request.OrderIndex,
            IsActive = true
        };

        try
        {
            var created = await _agentRepository.AddAsync(agent);
            _logger.LogInformation("Agent 添加成功：{Id}, {Name}, Team: {TeamId}", created.Id, created.Name, teamId);
            return Ok(created);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "添加 Agent 失败：{Name}", request.Name);
            return StatusCode(500, new { message = "添加 Agent 失败，请稍后重试" });
        }
    }

    #endregion
}
