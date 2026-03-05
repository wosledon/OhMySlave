using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// AI 生成服务接口
/// </summary>
public interface IAIGenerateService
{
    /// <summary>
    /// AI 生成 Agent 配置
    /// </summary>
    /// <param name="prompt">用户提示词</param>
    /// <param name="providerId">LLM 提供商 ID（可选）</param>
    /// <param name="model">生成模型（可选）</param>
    /// <param name="context">额外上下文（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>生成的 Agent 配置</returns>
    Task<AIGenerateResponse<GeneratedAgent>> GenerateAgentAsync(
        string prompt,
        string? providerId = null,
        string? model = null,
        string? context = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// AI 生成 Team 配置
    /// </summary>
    /// <param name="prompt">用户提示词</param>
    /// <param name="providerId">LLM 提供商 ID（可选）</param>
    /// <param name="model">生成模型（可选）</param>
    /// <param name="context">额外上下文（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>生成的 Team 配置</returns>
    Task<AIGenerateResponse<GeneratedTeam>> GenerateTeamAsync(
        string prompt,
        string? providerId = null,
        string? model = null,
        string? context = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// AI 优化 Agent 配置
    /// </summary>
    /// <param name="currentConfig">当前配置 JSON</param>
    /// <param name="optimizationGoal">优化目标</param>
    /// <param name="providerId">LLM 提供商 ID（可选）</param>
    /// <param name="model">优化模型（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>优化后的 Agent 配置</returns>
    Task<AIOptimizeResponse<GeneratedAgent>> OptimizeAgentAsync(
        string currentConfig,
        string? optimizationGoal = null,
        string? providerId = null,
        string? model = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// AI 优化 Team 配置
    /// </summary>
    /// <param name="currentConfig">当前配置 JSON</param>
    /// <param name="optimizationGoal">优化目标</param>
    /// <param name="providerId">LLM 提供商 ID（可选）</param>
    /// <param name="model">优化模型（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>优化后的 Team 配置</returns>
    Task<AIOptimizeResponse<GeneratedTeam>> OptimizeTeamAsync(
        string currentConfig,
        string? optimizationGoal = null,
        string? providerId = null,
        string? model = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// AI 验证 Agent 配置
    /// </summary>
    /// <param name="config">配置 JSON</param>
    /// <param name="providerId">LLM 提供商 ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<AIValidateResponse> ValidateAgentAsync(
        string config,
        string? providerId = null,
        CancellationToken cancellationToken = default);

    /// <summary>
    /// AI 验证 Team 配置
    /// </summary>
    /// <param name="config">配置 JSON</param>
    /// <param name="providerId">LLM 提供商 ID（可选）</param>
    /// <param name="cancellationToken">取消令牌</param>
    /// <returns>验证结果</returns>
    Task<AIValidateResponse> ValidateTeamAsync(
        string config,
        string? providerId = null,
        CancellationToken cancellationToken = default);
}
