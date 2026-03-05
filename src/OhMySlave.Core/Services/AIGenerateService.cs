using System.Text.Json;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// AI 生成服务实现
/// </summary>
public class AIGenerateService : IAIGenerateService
{
    private readonly ILlmClientFactory _llmClientFactory;
    private readonly ILlmProviderService _llmProviderService;
    private readonly ILogger<AIGenerateService> _logger;

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public AIGenerateService(
        ILlmClientFactory llmClientFactory,
        ILlmProviderService llmProviderService,
        ILogger<AIGenerateService> logger)
    {
        _llmClientFactory = llmClientFactory;
        _llmProviderService = llmProviderService;
        _logger = logger;
    }

    /// <summary>
    /// AI 生成 Agent 配置
    /// </summary>
    public async Task<AIGenerateResponse<GeneratedAgent>> GenerateAgentAsync(
        string prompt,
        string? providerId = null,
        string? model = null,
        string? context = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始生成 Agent 配置，Prompt: {Prompt}", prompt);

            // 获取 LLM 客户端
            var (llmClient, usedModel) = await GetLlmClientAsync(providerId, model, cancellationToken);

            // 构建系统提示词
            var systemPrompt = BuildAgentGenerationSystemPrompt();

            // 构建用户提示词
            var userPrompt = BuildAgentGenerationUserPrompt(prompt, context);

            // 调用 LLM
            var response = await llmClient.ChatAsync(new LlmRequest
            {
                Model = usedModel,
                Messages = new List<ChatMessage>
                {
                    ChatMessage.System(systemPrompt),
                    ChatMessage.User(userPrompt)
                },
                Temperature = 0.7,
                MaxTokens = 2048
            }, cancellationToken);

            _logger.LogInformation("LLM 响应收到，Token 使用：{PromptTokens}/{CompletionTokens}",
                response.Usage.PromptTokens, response.Usage.CompletionTokens);

            // 解析响应
            var agentConfig = ParseAgentResponse(response.Content);

            // 生成建议
            var suggestions = GenerateAgentSuggestions(agentConfig);

            return new AIGenerateResponse<GeneratedAgent>
            {
                Success = true,
                Data = agentConfig,
                UsedModel = usedModel,
                Usage = new AIUsageInfo
                {
                    PromptTokens = response.Usage.PromptTokens,
                    CompletionTokens = response.Usage.CompletionTokens,
                    TotalTokens = response.Usage.TotalTokens,
                    EstimatedCost = response.Cost
                },
                Suggestions = suggestions
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成 Agent 配置失败");
            return new AIGenerateResponse<GeneratedAgent>
            {
                Success = false,
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// AI 生成 Team 配置
    /// </summary>
    public async Task<AIGenerateResponse<GeneratedTeam>> GenerateTeamAsync(
        string prompt,
        string? providerId = null,
        string? model = null,
        string? context = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始生成 Team 配置，Prompt: {Prompt}", prompt);

            // 获取 LLM 客户端
            var (llmClient, usedModel) = await GetLlmClientAsync(providerId, model, cancellationToken);

            // 构建系统提示词
            var systemPrompt = BuildTeamGenerationSystemPrompt();

            // 构建用户提示词
            var userPrompt = BuildTeamGenerationUserPrompt(prompt, context);

            // 调用 LLM
            var response = await llmClient.ChatAsync(new LlmRequest
            {
                Model = usedModel,
                Messages = new List<ChatMessage>
                {
                    ChatMessage.System(systemPrompt),
                    ChatMessage.User(userPrompt)
                },
                Temperature = 0.7,
                MaxTokens = 4096
            }, cancellationToken);

            _logger.LogInformation("LLM 响应收到，Token 使用：{PromptTokens}/{CompletionTokens}",
                response.Usage.PromptTokens, response.Usage.CompletionTokens);

            // 解析响应
            var teamConfig = ParseTeamResponse(response.Content);

            // 生成建议
            var suggestions = GenerateTeamSuggestions(teamConfig);

            return new AIGenerateResponse<GeneratedTeam>
            {
                Success = true,
                Data = teamConfig,
                UsedModel = usedModel,
                Usage = new AIUsageInfo
                {
                    PromptTokens = response.Usage.PromptTokens,
                    CompletionTokens = response.Usage.CompletionTokens,
                    TotalTokens = response.Usage.TotalTokens,
                    EstimatedCost = response.Cost
                },
                Suggestions = suggestions
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "生成 Team 配置失败");
            return new AIGenerateResponse<GeneratedTeam>
            {
                Success = false,
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// AI 优化 Agent 配置
    /// </summary>
    public async Task<AIOptimizeResponse<GeneratedAgent>> OptimizeAgentAsync(
        string currentConfig,
        string? optimizationGoal = null,
        string? providerId = null,
        string? model = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始优化 Agent 配置，优化目标：{Goal}", optimizationGoal ?? "默认");

            // 获取 LLM 客户端
            var (llmClient, usedModel) = await GetLlmClientAsync(providerId, model, cancellationToken);

            // 构建系统提示词
            var systemPrompt = BuildAgentOptimizationSystemPrompt();

            // 构建用户提示词
            var userPrompt = $@"当前配置：
{currentConfig}

优化目标：{optimizationGoal ?? "提高性能、清晰度和实用性"}

请分析当前配置并提供优化建议。返回优化后的完整配置和变更说明。";

            // 调用 LLM
            var response = await llmClient.ChatAsync(new LlmRequest
            {
                Model = usedModel,
                Messages = new List<ChatMessage>
                {
                    ChatMessage.System(systemPrompt),
                    ChatMessage.User(userPrompt)
                },
                Temperature = 0.5,
                MaxTokens = 3072
            }, cancellationToken);

            // 解析响应
            var (optimizedConfig, changes) = ParseAgentOptimizationResponse(response.Content);

            return new AIOptimizeResponse<GeneratedAgent>
            {
                Success = true,
                OptimizedConfig = optimizedConfig,
                Changes = changes,
                UsedModel = usedModel,
                Usage = new AIUsageInfo
                {
                    PromptTokens = response.Usage.PromptTokens,
                    CompletionTokens = response.Usage.CompletionTokens,
                    TotalTokens = response.Usage.TotalTokens,
                    EstimatedCost = response.Cost
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "优化 Agent 配置失败");
            return new AIOptimizeResponse<GeneratedAgent>
            {
                Success = false,
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// AI 优化 Team 配置
    /// </summary>
    public async Task<AIOptimizeResponse<GeneratedTeam>> OptimizeTeamAsync(
        string currentConfig,
        string? optimizationGoal = null,
        string? providerId = null,
        string? model = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始优化 Team 配置，优化目标：{Goal}", optimizationGoal ?? "默认");

            // 获取 LLM 客户端
            var (llmClient, usedModel) = await GetLlmClientAsync(providerId, model, cancellationToken);

            // 构建系统提示词
            var systemPrompt = BuildTeamOptimizationSystemPrompt();

            // 构建用户提示词
            var userPrompt = $@"当前配置：
{currentConfig}

优化目标：{optimizationGoal ?? "提高团队协作效率和任务完成质量"}

请分析当前配置并提供优化建议。返回优化后的完整配置和变更说明。";

            // 调用 LLM
            var response = await llmClient.ChatAsync(new LlmRequest
            {
                Model = usedModel,
                Messages = new List<ChatMessage>
                {
                    ChatMessage.System(systemPrompt),
                    ChatMessage.User(userPrompt)
                },
                Temperature = 0.5,
                MaxTokens = 4096
            }, cancellationToken);

            // 解析响应
            var (optimizedConfig, changes) = ParseTeamOptimizationResponse(response.Content);

            return new AIOptimizeResponse<GeneratedTeam>
            {
                Success = true,
                OptimizedConfig = optimizedConfig,
                Changes = changes,
                UsedModel = usedModel,
                Usage = new AIUsageInfo
                {
                    PromptTokens = response.Usage.PromptTokens,
                    CompletionTokens = response.Usage.CompletionTokens,
                    TotalTokens = response.Usage.TotalTokens,
                    EstimatedCost = response.Cost
                }
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "优化 Team 配置失败");
            return new AIOptimizeResponse<GeneratedTeam>
            {
                Success = false,
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// AI 验证 Agent 配置
    /// </summary>
    public async Task<AIValidateResponse> ValidateAgentAsync(
        string config,
        string? providerId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始验证 Agent 配置");

            // 获取 LLM 客户端
            var (llmClient, _) = await GetLlmClientAsync(providerId, null, cancellationToken);

            // 构建系统提示词
            var systemPrompt = BuildAgentValidationSystemPrompt();

            // 构建用户提示词
            var userPrompt = $@"请验证以下 Agent 配置的有效性和质量：

{config}

请检查：
1. 必填字段是否完整
2. 配置值是否合理
3. 系统提示词是否清晰
4. 工具选择是否合适
5. 模型参数是否恰当

返回验证结果，包括得分、问题列表和建议。";

            // 调用 LLM
            var response = await llmClient.ChatAsync(new LlmRequest
            {
                Model = "gpt-4o-mini",
                Messages = new List<ChatMessage>
                {
                    ChatMessage.System(systemPrompt),
                    ChatMessage.User(userPrompt)
                },
                Temperature = 0.3,
                MaxTokens = 2048
            }, cancellationToken);

            // 解析响应
            return ParseValidationResponse(response.Content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证 Agent 配置失败");
            return new AIValidateResponse
            {
                IsValid = false,
                Score = 0,
                Error = ex.Message
            };
        }
    }

    /// <summary>
    /// AI 验证 Team 配置
    /// </summary>
    public async Task<AIValidateResponse> ValidateTeamAsync(
        string config,
        string? providerId = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("开始验证 Team 配置");

            // 获取 LLM 客户端
            var (llmClient, _) = await GetLlmClientAsync(providerId, null, cancellationToken);

            // 构建系统提示词
            var systemPrompt = BuildTeamValidationSystemPrompt();

            // 构建用户提示词
            var userPrompt = $@"请验证以下 Team 配置的有效性和质量：

{config}

请检查：
1. 必填字段是否完整
2. Agent 配置是否合理
3. 工作流类型是否适合任务
4. Agent 之间的协作是否清晰
5. 整体配置是否可执行

返回验证结果，包括得分、问题列表和建议。";

            // 调用 LLM
            var response = await llmClient.ChatAsync(new LlmRequest
            {
                Model = "gpt-4o-mini",
                Messages = new List<ChatMessage>
                {
                    ChatMessage.System(systemPrompt),
                    ChatMessage.User(userPrompt)
                },
                Temperature = 0.3,
                MaxTokens = 3072
            }, cancellationToken);

            // 解析响应
            return ParseValidationResponse(response.Content);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "验证 Team 配置失败");
            return new AIValidateResponse
            {
                IsValid = false,
                Score = 0,
                Error = ex.Message
            };
        }
    }

    #region Helper Methods

    /// <summary>
    /// 获取 LLM 客户端
    /// </summary>
    private async Task<(ILlmClient client, string model)> GetLlmClientAsync(
        string? providerId,
        string? model,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("获取 LLM 客户端，ProviderId: {ProviderId}, Model: {Model}",
            providerId ?? "未指定", model ?? "未指定");

        // 如果指定了 providerId，使用指定的提供商
        if (!string.IsNullOrEmpty(providerId))
        {
            _logger.LogInformation("使用指定的 LLM 提供商：{ProviderId}", providerId);
            var client = await _llmClientFactory.CreateClientAsync(providerId, cancellationToken);
            var usedModel = model ?? client.DefaultModel ?? "gpt-4o-mini";
            _logger.LogInformation("使用模型：{Model}", usedModel);
            return (client, usedModel);
        }

        // 如果没有指定 providerId，获取第一个启用的提供商
        _logger.LogInformation("未指定 providerId，获取启用的提供商列表");
        var providers = await _llmProviderService.GetEnabledAsync();
        var defaultProvider = providers.FirstOrDefault();

        if (defaultProvider != null)
        {
            _logger.LogInformation("使用启用的 LLM 提供商：{ProviderId} ({ProviderType}), 默认模型：{DefaultModel}",
                defaultProvider.Id, defaultProvider.ProviderType, defaultProvider.DefaultModel);

            var client = await _llmClientFactory.CreateClientAsync(defaultProvider.Id, cancellationToken);
            var usedModel = model ?? defaultProvider.DefaultModel ?? client.DefaultModel ?? "gpt-4o-mini";
            _logger.LogInformation("使用模型：{Model}", usedModel);
            return (client, usedModel);
        }

        // ✅ 修复：没有可用提供商时抛出异常而不是使用无效的 API Key
        _logger.LogError("没有找到启用的 LLM 提供商。请先配置并启用至少一个 LLM 提供商。");
        throw new InvalidOperationException(
            "No LLM provider configured. Please configure and enable at least one LLM provider before using AI generation features.");
    }

    /// <summary>
    /// 构建 Agent 生成系统提示词
    /// </summary>
    private static string BuildAgentGenerationSystemPrompt()
    {
        return @"你是一个专业的 AI Agent 配置生成器。
根据用户的描述，生成一个合适的 Agent 配置。

请返回纯 JSON 格式（不要 Markdown 代码块），格式如下：
{
  ""name"": ""Agent 名称"",
  ""role"": ""角色描述"",
  ""systemPrompt"": ""系统提示词"",
  ""recommendedModel"": ""推荐的模型"",
  ""temperature"": 0.7,
  ""maxTokens"": 2048,
  ""tools"": [""tool1"", ""tool2""],
  ""generationNotes"": ""生成说明""
}

可用工具列表：
- code_execution: 代码执行
- file_system: 文件系统操作
- api_call: API 调用
- web_search: 网络搜索
- database_query: 数据库查询

要求：
1. name 应该简洁且具有描述性
2. role 应该清晰定义 Agent 的职责
3. systemPrompt 应该详细说明 Agent 的行为准则
4. recommendedModel 应该是有效的模型名称
5. temperature 范围 0-2，默认 0.7
6. tools 应该根据角色需求选择合适的工具";
    }

    /// <summary>
    /// 构建 Agent 生成用户提示词
    /// </summary>
    private static string BuildAgentGenerationUserPrompt(string prompt, string? context)
    {
        var userPrompt = $@"请根据以下描述生成一个 AI Agent 配置：

{prompt}";

        if (!string.IsNullOrEmpty(context))
        {
            userPrompt += $@"

额外上下文信息：
{context}";
        }

        return userPrompt;
    }

    /// <summary>
    /// 构建 Team 生成系统提示词
    /// </summary>
    private static string BuildTeamGenerationSystemPrompt()
    {
        return @"你是一个专业的 AI Agent Team 配置生成器。
根据用户的描述，生成一个合适的 Team 配置，包括多个协作的 Agent。

请返回纯 JSON 格式（不要 Markdown 代码块），格式如下：
{
  ""name"": ""Team 名称"",
  ""description"": ""Team 描述"",
  ""workflowType"": ""Sequential"" 或 ""Parallel"" 或 ""Hierarchical"",
  ""agents"": [
    {
      ""name"": ""Agent 名称"",
      ""role"": ""角色描述"",
      ""systemPrompt"": ""系统提示词"",
      ""recommendedModel"": ""推荐的模型"",
      ""temperature"": 0.7,
      ""tools"": [""tool1"", ""tool2""]
    }
  ],
  ""workflowConfigNotes"": ""工作流配置说明"",
  ""generationNotes"": ""生成说明""
}

工作流类型说明：
- Sequential: 顺序执行，Agent 按顺序处理任务
- Parallel: 并行执行，多个 Agent 同时处理任务
- Hierarchical: 层级执行，有主从关系的 Agent 协作

要求：
1. 根据任务复杂度决定 Agent 数量（通常 2-5 个）
2. 每个 Agent 应该有明确的职责
3. Agent 之间应该能够协作完成整体任务
4. 选择合适的工作流类型";
    }

    /// <summary>
    /// 构建 Team 生成用户提示词
    /// </summary>
    private static string BuildTeamGenerationUserPrompt(string prompt, string? context)
    {
        var userPrompt = $@"请根据以下描述生成一个 AI Agent Team 配置：

{prompt}";

        if (!string.IsNullOrEmpty(context))
        {
            userPrompt += $@"

额外上下文信息：
{context}";
        }

        return userPrompt;
    }

    /// <summary>
    /// 构建 Agent 优化系统提示词
    /// </summary>
    private static string BuildAgentOptimizationSystemPrompt()
    {
        return @"你是一个专业的 AI Agent 配置优化专家。
分析给定的 Agent 配置并提供优化建议。

请返回纯 JSON 格式（不要 Markdown 代码块），格式如下：
{
  ""optimizedConfig"": {
    ""name"": ""Agent 名称"",
    ""role"": ""角色描述"",
    ""systemPrompt"": ""系统提示词"",
    ""recommendedModel"": ""推荐的模型"",
    ""temperature"": 0.7,
    ""maxTokens"": 2048,
    ""tools"": [""tool1"", ""tool2""],
    ""generationNotes"": ""生成说明""
  },
  ""changes"": [
    {
      ""field"": ""字段名"",
      ""oldValue"": ""原值"",
      ""newValue"": ""新值"",
      ""reason"": ""变更原因""
    }
  ]
}

优化原则：
1. 提高 systemPrompt 的清晰度和可执行性
2. 根据任务需求调整 temperature
3. 确保工具选择合理且必要
4. 优化模型选择以平衡性能和成本";
    }

    /// <summary>
    /// 构建 Team 优化系统提示词
    /// </summary>
    private static string BuildTeamOptimizationSystemPrompt()
    {
        return @"你是一个专业的 AI Agent Team 配置优化专家。
分析给定的 Team 配置并提供优化建议。

请返回纯 JSON 格式（不要 Markdown 代码块），格式如下：
{
  ""optimizedConfig"": {
    ""name"": ""Team 名称"",
    ""description"": ""Team 描述"",
    ""workflowType"": ""Sequential"",
    ""agents"": [...],
    ""workflowConfigNotes"": ""工作流配置说明"",
    ""generationNotes"": ""生成说明""
  },
  ""changes"": [
    {
      ""field"": ""字段名"",
      ""oldValue"": ""原值"",
      ""newValue"": ""新值"",
      ""reason"": ""变更原因""
    }
  ]
}

优化原则：
1. 优化 Agent 数量和职责分配
2. 改进工作流类型选择
3. 增强 Agent 之间的协作
4. 平衡性能和成本";
    }

    /// <summary>
    /// 构建 Agent 验证系统提示词
    /// </summary>
    private static string BuildAgentValidationSystemPrompt()
    {
        return @"你是一个专业的 AI Agent 配置验证专家。
验证给定的 Agent 配置的有效性和质量。

请返回纯 JSON 格式（不要 Markdown 代码块），格式如下：
{
  ""isValid"": true,
  ""score"": 85,
  ""issues"": [
    {
      ""severity"": ""warning"",
      ""field"": ""temperature"",
      ""message"": ""温度值过高可能导致输出不稳定"",
      ""suggestion"": ""建议将 temperature 降低到 0.7-1.0 之间""
    }
  ],
  ""suggestions"": [
    ""建议添加 maxTokens 限制以防止输出过长""
  ]
}

验证标准：
1. 必填字段：name, role, systemPrompt
2. score 范围 0-100
3. severity 可以是：error, warning, info
4. 检查配置的合理性和可执行性";
    }

    /// <summary>
    /// 构建 Team 验证系统提示词
    /// </summary>
    private static string BuildTeamValidationSystemPrompt()
    {
        return @"你是一个专业的 AI Agent Team 配置验证专家。
验证给定的 Team 配置的有效性和质量。

请返回纯 JSON 格式（不要 Markdown 代码块），格式如下：
{
  ""isValid"": true,
  ""score"": 85,
  ""issues"": [
    {
      ""severity"": ""error"",
      ""field"": ""agents"",
      ""message"": ""Agent 列表为空"",
      ""suggestion"": ""至少需要一个 Agent""
    }
  ],
  ""suggestions"": [
    ""建议添加更多专业 Agent 以提高任务完成质量""
  ]
}

验证标准：
1. 必填字段：name, agents（至少一个）
2. score 范围 0-100
3. severity 可以是：error, warning, info
4. 检查工作流类型和 Agent 协作的合理性";
    }

    /// <summary>
    /// 解析 Agent 生成响应
    /// </summary>
    private static GeneratedAgent ParseAgentResponse(string content)
    {
        // 清理可能的 Markdown 标记
        content = CleanJsonContent(content);

        var agent = JsonSerializer.Deserialize<GeneratedAgent>(content, JsonOptions)
            ?? throw new JsonException("无法解析 Agent 配置");

        // 验证必填字段
        if (string.IsNullOrEmpty(agent.Name))
            agent.Name = "Generated Agent";
        if (string.IsNullOrEmpty(agent.Role))
            agent.Role = "General Assistant";
        if (string.IsNullOrEmpty(agent.SystemPrompt))
            agent.SystemPrompt = "You are a helpful assistant.";

        return agent;
    }

    /// <summary>
    /// 解析 Team 生成响应
    /// </summary>
    private static GeneratedTeam ParseTeamResponse(string content)
    {
        // 清理可能的 Markdown 标记
        content = CleanJsonContent(content);

        var team = JsonSerializer.Deserialize<GeneratedTeam>(content, JsonOptions)
            ?? throw new JsonException("无法解析 Team 配置");

        // 验证必填字段
        if (string.IsNullOrEmpty(team.Name))
            team.Name = "Generated Team";
        if (string.IsNullOrEmpty(team.Description))
            team.Description = "A generated agent team";

        return team;
    }

    /// <summary>
    /// 解析 Agent 优化响应
    /// </summary>
    private static (GeneratedAgent config, List<ConfigChange> changes) ParseAgentOptimizationResponse(string content)
    {
        content = CleanJsonContent(content);

        var response = JsonSerializer.Deserialize<JsonElement>(content, JsonOptions);

        var optimizedConfig = response.TryGetProperty("optimizedConfig", out var configElem)
            ? JsonSerializer.Deserialize<GeneratedAgent>(configElem.GetRawText(), JsonOptions) ?? new GeneratedAgent()
            : new GeneratedAgent();

        var changes = response.TryGetProperty("changes", out var changesElem)
            ? JsonSerializer.Deserialize<List<ConfigChange>>(changesElem.GetRawText(), JsonOptions) ?? new List<ConfigChange>()
            : new List<ConfigChange>();

        return (optimizedConfig, changes);
    }

    /// <summary>
    /// 解析 Team 优化响应
    /// </summary>
    private static (GeneratedTeam config, List<ConfigChange> changes) ParseTeamOptimizationResponse(string content)
    {
        content = CleanJsonContent(content);

        var response = JsonSerializer.Deserialize<JsonElement>(content, JsonOptions);

        var optimizedConfig = response.TryGetProperty("optimizedConfig", out var configElem)
            ? JsonSerializer.Deserialize<GeneratedTeam>(configElem.GetRawText(), JsonOptions) ?? new GeneratedTeam()
            : new GeneratedTeam();

        var changes = response.TryGetProperty("changes", out var changesElem)
            ? JsonSerializer.Deserialize<List<ConfigChange>>(changesElem.GetRawText(), JsonOptions) ?? new List<ConfigChange>()
            : new List<ConfigChange>();

        return (optimizedConfig, changes);
    }

    /// <summary>
    /// 解析验证响应
    /// </summary>
    private static AIValidateResponse ParseValidationResponse(string content)
    {
        content = CleanJsonContent(content);

        var response = JsonSerializer.Deserialize<JsonElement>(content, JsonOptions);

        var isValid = response.TryGetProperty("isValid", out var validElem) && validElem.GetBoolean();
        var score = response.TryGetProperty("score", out var scoreElem) ? scoreElem.GetInt32() : 0;

        var issues = response.TryGetProperty("issues", out var issuesElem)
            ? JsonSerializer.Deserialize<List<ValidationIssue>>(issuesElem.GetRawText(), JsonOptions) ?? new List<ValidationIssue>()
            : new List<ValidationIssue>();

        var suggestions = response.TryGetProperty("suggestions", out var suggElem)
            ? JsonSerializer.Deserialize<List<string>>(suggElem.GetRawText(), JsonOptions) ?? new List<string>()
            : new List<string>();

        return new AIValidateResponse
        {
            IsValid = isValid,
            Score = score,
            Issues = issues,
            Suggestions = suggestions
        };
    }

    /// <summary>
    /// 清理 JSON 内容（移除 Markdown 标记等）
    /// </summary>
    private static string CleanJsonContent(string content)
    {
        // 移除 Markdown 代码块标记
        content = content.Replace("```json", "").Replace("```", "");

        // 移除首尾空白
        content = content.Trim();

        // 如果内容以换行开始，移除开头的换行
        while (content.StartsWith("\n") || content.StartsWith("\r"))
        {
            content = content[1..];
        }
        content = content.Trim();

        return content;
    }

    /// <summary>
    /// 生成 Agent 建议
    /// </summary>
    private static List<string> GenerateAgentSuggestions(GeneratedAgent agent)
    {
        var suggestions = new List<string>();

        if (agent.Temperature > 1.0)
        {
            suggestions.Add("Temperature 值较高，可能在需要创造性的任务中表现更好，但在精确任务中可能不稳定。");
        }

        if (agent.Temperature < 0.3)
        {
            suggestions.Add("Temperature 值较低，输出会更加确定和保守，适合精确任务。");
        }

        if (agent.Tools.Count == 0)
        {
            suggestions.Add("未配置工具，Agent 将无法与外部环境交互。考虑添加必要的工具。");
        }

        if (agent.Tools.Count > 5)
        {
            suggestions.Add("配置的工具较多，确保每个工具都是必要的以避免混淆。");
        }

        if (!agent.SystemPrompt.Contains("你") && !agent.SystemPrompt.Contains("You"))
        {
            suggestions.Add("SystemPrompt 可能不够明确，建议以'你是一个...'开头定义 Agent 角色。");
        }

        return suggestions;
    }

    /// <summary>
    /// 生成 Team 建议
    /// </summary>
    private static List<string> GenerateTeamSuggestions(GeneratedTeam team)
    {
        var suggestions = new List<string>();

        if (team.Agents.Count == 0)
        {
            suggestions.Add("Team 中没有 Agent，至少需要添加一个 Agent。");
        }
        else if (team.Agents.Count == 1)
        {
            suggestions.Add("Team 只有一个 Agent，考虑是否需要添加更多专业 Agent 来协作完成任务。");
        }
        else if (team.Agents.Count > 7)
        {
            suggestions.Add("Agent 数量较多，可能导致协调困难。考虑简化团队结构。");
        }

        if (team.WorkflowType.Equals("Sequential", StringComparison.OrdinalIgnoreCase) && team.Agents.Count > 5)
        {
            suggestions.Add("顺序工作流中 Agent 较多，任务完成时间可能较长。考虑使用并行或层级工作流。");
        }

        var hasManager = team.Agents.Any(a =>
            a.Role.Contains("manager", StringComparison.OrdinalIgnoreCase) ||
            a.Role.Contains("coordinator", StringComparison.OrdinalIgnoreCase) ||
            a.Role.Contains("主管", StringComparison.OrdinalIgnoreCase) ||
            a.Role.Contains("协调", StringComparison.OrdinalIgnoreCase));

        if (team.Agents.Count > 3 && !hasManager)
        {
            suggestions.Add("多个 Agent 的团队建议添加一个 Manager/Coordinator 角色来协调工作。");
        }

        return suggestions;
    }

    #endregion
}
