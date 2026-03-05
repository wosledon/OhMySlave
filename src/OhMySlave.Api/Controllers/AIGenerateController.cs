using Microsoft.AspNetCore.Mvc;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Api.Controllers;

/// <summary>
/// AI 生成配置 API 控制器
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AIGenerateController : ControllerBase
{
    private readonly IAIGenerateService _aiGenerateService;
    private readonly ILogger<AIGenerateController> _logger;

    public AIGenerateController(
        IAIGenerateService aiGenerateService,
        ILogger<AIGenerateController> logger)
    {
        _aiGenerateService = aiGenerateService;
        _logger = logger;
    }

    /// <summary>
    /// AI 生成 Agent 配置
    /// </summary>
    /// <param name="request">生成请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>生成的 Agent 配置</returns>
    [HttpPost("agents")]
    [ProducesResponseType(typeof(AIGenerateResponse<GeneratedAgent>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AIGenerateResponse<GeneratedAgent>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AIGenerateResponse<GeneratedAgent>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AIGenerateResponse<GeneratedAgent>>> GenerateAgent(
        [FromBody] AIGenerateRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return BadRequest(new AIGenerateResponse<GeneratedAgent>
            {
                Success = false,
                Error = "Prompt 不能为空"
            });
        }

        _logger.LogInformation("收到 AI 生成 Agent 请求，Prompt: {Prompt}", request.Prompt);

        var result = await _aiGenerateService.GenerateAgentAsync(
            request.Prompt,
            request.ProviderId,
            request.Model,
            request.Context,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// AI 生成 Team 配置
    /// </summary>
    /// <param name="request">生成请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>生成的 Team 配置</returns>
    [HttpPost("teams")]
    [ProducesResponseType(typeof(AIGenerateResponse<GeneratedTeam>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AIGenerateResponse<GeneratedTeam>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AIGenerateResponse<GeneratedTeam>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AIGenerateResponse<GeneratedTeam>>> GenerateTeam(
        [FromBody] AIGenerateRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Prompt))
        {
            return BadRequest(new AIGenerateResponse<GeneratedTeam>
            {
                Success = false,
                Error = "Prompt 不能为空"
            });
        }

        _logger.LogInformation("收到 AI 生成 Team 请求，Prompt: {Prompt}", request.Prompt);

        var result = await _aiGenerateService.GenerateTeamAsync(
            request.Prompt,
            request.ProviderId,
            request.Model,
            request.Context,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// AI 优化 Agent 配置
    /// </summary>
    /// <param name="request">优化请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>优化后的 Agent 配置</returns>
    [HttpPost("agents/optimize")]
    [ProducesResponseType(typeof(AIOptimizeResponse<GeneratedAgent>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AIOptimizeResponse<GeneratedAgent>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AIOptimizeResponse<GeneratedAgent>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AIOptimizeResponse<GeneratedAgent>>> OptimizeAgent(
        [FromBody] AIOptimizeRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CurrentConfig))
        {
            return BadRequest(new AIOptimizeResponse<GeneratedAgent>
            {
                Success = false,
                Error = "当前配置不能为空"
            });
        }

        _logger.LogInformation("收到 AI 优化 Agent 请求，优化目标：{Goal}", request.OptimizationGoal ?? "默认");

        var result = await _aiGenerateService.OptimizeAgentAsync(
            request.CurrentConfig,
            request.OptimizationGoal,
            request.ProviderId,
            request.Model,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// AI 优化 Team 配置
    /// </summary>
    /// <param name="request">优化请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>优化后的 Team 配置</returns>
    [HttpPost("teams/optimize")]
    [ProducesResponseType(typeof(AIOptimizeResponse<GeneratedTeam>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AIOptimizeResponse<GeneratedTeam>), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AIOptimizeResponse<GeneratedTeam>), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AIOptimizeResponse<GeneratedTeam>>> OptimizeTeam(
        [FromBody] AIOptimizeRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.CurrentConfig))
        {
            return BadRequest(new AIOptimizeResponse<GeneratedTeam>
            {
                Success = false,
                Error = "当前配置不能为空"
            });
        }

        _logger.LogInformation("收到 AI 优化 Team 请求，优化目标：{Goal}", request.OptimizationGoal ?? "默认");

        var result = await _aiGenerateService.OptimizeTeamAsync(
            request.CurrentConfig,
            request.OptimizationGoal,
            request.ProviderId,
            request.Model,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// AI 验证 Agent 配置
    /// </summary>
    /// <param name="request">验证请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    [HttpPost("agents/validate")]
    [ProducesResponseType(typeof(AIValidateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AIValidateResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AIValidateResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AIValidateResponse>> ValidateAgent(
        [FromBody] AIValidateRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Config))
        {
            return BadRequest(new AIValidateResponse
            {
                IsValid = false,
                Score = 0,
                Error = "配置不能为空"
            });
        }

        _logger.LogInformation("收到 AI 验证 Agent 请求");

        var result = await _aiGenerateService.ValidateAgentAsync(
            request.Config,
            request.ProviderId,
            cancellationToken);

        return Ok(result);
    }

    /// <summary>
    /// AI 验证 Team 配置
    /// </summary>
    /// <param name="request">验证请求</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    [HttpPost("teams/validate")]
    [ProducesResponseType(typeof(AIValidateResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(AIValidateResponse), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(AIValidateResponse), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<AIValidateResponse>> ValidateTeam(
        [FromBody] AIValidateRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Config))
        {
            return BadRequest(new AIValidateResponse
            {
                IsValid = false,
                Score = 0,
                Error = "配置不能为空"
            });
        }

        _logger.LogInformation("收到 AI 验证 Team 请求");

        var result = await _aiGenerateService.ValidateTeamAsync(
            request.Config,
            request.ProviderId,
            cancellationToken);

        return Ok(result);
    }
}
