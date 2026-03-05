using System.Text.Json.Serialization;

namespace OhMySlave.Core.Entities;

/// <summary>
/// AI 生成的 Agent 配置
/// </summary>
public class GeneratedAgent
{
    /// <summary>
    /// Agent 名称
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// 角色描述
    /// </summary>
    [JsonPropertyName("role")]
    public string Role { get; set; } = string.Empty;

    /// <summary>
    /// 系统提示词
    /// </summary>
    [JsonPropertyName("systemPrompt")]
    public string SystemPrompt { get; set; } = string.Empty;

    /// <summary>
    /// 推荐的模型
    /// </summary>
    [JsonPropertyName("recommendedModel")]
    public string RecommendedModel { get; set; } = string.Empty;

    /// <summary>
    /// 温度参数 (0-2)
    /// </summary>
    [JsonPropertyName("temperature")]
    public double Temperature { get; set; } = 0.7;

    /// <summary>
    /// 最大 Token 数
    /// </summary>
    [JsonPropertyName("maxTokens")]
    public int? MaxTokens { get; set; }

    /// <summary>
    /// 推荐工具列表
    /// </summary>
    [JsonPropertyName("tools")]
    public List<string> Tools { get; set; } = new();

    /// <summary>
    /// 生成说明
    /// </summary>
    [JsonPropertyName("generationNotes")]
    public string? GenerationNotes { get; set; }
}

/// <summary>
/// AI 生成的 Team 配置
/// </summary>
public class GeneratedTeam
{
    /// <summary>
    /// Team 名称
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Team 描述
    /// </summary>
    [JsonPropertyName("description")]
    public string Description { get; set; } = string.Empty;

    /// <summary>
    /// 工作流类型
    /// </summary>
    [JsonPropertyName("workflowType")]
    public string WorkflowType { get; set; } = "Sequential";

    /// <summary>
    /// Agent 列表
    /// </summary>
    [JsonPropertyName("agents")]
    public List<GeneratedAgent> Agents { get; set; } = new();

    /// <summary>
    /// 工作流配置说明
    /// </summary>
    [JsonPropertyName("workflowConfigNotes")]
    public string? WorkflowConfigNotes { get; set; }

    /// <summary>
    /// 生成说明
    /// </summary>
    [JsonPropertyName("generationNotes")]
    public string? GenerationNotes { get; set; }
}

/// <summary>
/// AI 生成请求
/// </summary>
public class AIGenerateRequest
{
    /// <summary>
    /// 用户提示词/描述
    /// </summary>
    [JsonPropertyName("prompt")]
    public string Prompt { get; set; } = string.Empty;

    /// <summary>
    /// LLM 提供商 ID（可选，用于指定使用哪个 LLM 进行生成）
    /// </summary>
    [JsonPropertyName("providerId")]
    public string? ProviderId { get; set; }

    /// <summary>
    /// 额外的上下文信息
    /// </summary>
    [JsonPropertyName("context")]
    public string? Context { get; set; }

    /// <summary>
    /// 生成模型（可选）
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; set; }
}

/// <summary>
/// AI 生成响应
/// </summary>
public class AIGenerateResponse<T>
{
    /// <summary>
    /// 是否成功
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// 生成的配置
    /// </summary>
    [JsonPropertyName("data")]
    public T? Data { get; set; }

    /// <summary>
    /// 错误消息（如果失败）
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; set; }

    /// <summary>
    /// 使用的模型
    /// </summary>
    [JsonPropertyName("usedModel")]
    public string? UsedModel { get; set; }

    /// <summary>
    /// Token 使用信息
    /// </summary>
    [JsonPropertyName("usage")]
    public AIUsageInfo? Usage { get; set; }

    /// <summary>
    /// 建议列表
    /// </summary>
    [JsonPropertyName("suggestions")]
    public List<string> Suggestions { get; set; } = new();
}

/// <summary>
/// AI 优化请求
/// </summary>
public class AIOptimizeRequest
{
    /// <summary>
    /// 当前配置（JSON 格式）
    /// </summary>
    [JsonPropertyName("currentConfig")]
    public string CurrentConfig { get; set; } = string.Empty;

    /// <summary>
    /// 优化目标
    /// </summary>
    [JsonPropertyName("optimizationGoal")]
    public string? OptimizationGoal { get; set; }

    /// <summary>
    /// LLM 提供商 ID
    /// </summary>
    [JsonPropertyName("providerId")]
    public string? ProviderId { get; set; }

    /// <summary>
    /// 优化模型
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; set; }
}

/// <summary>
/// AI 优化响应
/// </summary>
public class AIOptimizeResponse<T>
{
    /// <summary>
    /// 是否成功
    /// </summary>
    [JsonPropertyName("success")]
    public bool Success { get; set; }

    /// <summary>
    /// 优化后的配置
    /// </summary>
    [JsonPropertyName("optimizedConfig")]
    public T? OptimizedConfig { get; set; }

    /// <summary>
    /// 变更说明
    /// </summary>
    [JsonPropertyName("changes")]
    public List<ConfigChange> Changes { get; set; } = new();

    /// <summary>
    /// 错误消息（如果失败）
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; set; }

    /// <summary>
    /// 使用的模型
    /// </summary>
    [JsonPropertyName("usedModel")]
    public string? UsedModel { get; set; }

    /// <summary>
    /// Token 使用信息
    /// </summary>
    [JsonPropertyName("usage")]
    public AIUsageInfo? Usage { get; set; }
}

/// <summary>
/// 配置变更
/// </summary>
public class ConfigChange
{
    /// <summary>
    /// 变更的字段
    /// </summary>
    [JsonPropertyName("field")]
    public string Field { get; set; } = string.Empty;

    /// <summary>
    /// 原始值
    /// </summary>
    [JsonPropertyName("oldValue")]
    public string? OldValue { get; set; }

    /// <summary>
    /// 新值
    /// </summary>
    [JsonPropertyName("newValue")]
    public string? NewValue { get; set; }

    /// <summary>
    /// 变更原因
    /// </summary>
    [JsonPropertyName("reason")]
    public string Reason { get; set; } = string.Empty;
}

/// <summary>
/// AI 验证请求
/// </summary>
public class AIValidateRequest
{
    /// <summary>
    /// 待验证的配置（JSON 格式）
    /// </summary>
    [JsonPropertyName("config")]
    public string Config { get; set; } = string.Empty;

    /// <summary>
    /// 验证类型 (Agent 或 Team)
    /// </summary>
    [JsonPropertyName("validateType")]
    public string ValidateType { get; set; } = "Agent";

    /// <summary>
    /// LLM 提供商 ID
    /// </summary>
    [JsonPropertyName("providerId")]
    public string? ProviderId { get; set; }
}

/// <summary>
/// AI 验证响应
/// </summary>
public class AIValidateResponse
{
    /// <summary>
    /// 是否有效
    /// </summary>
    [JsonPropertyName("isValid")]
    public bool IsValid { get; set; }

    /// <summary>
    /// 验证得分 (0-100)
    /// </summary>
    [JsonPropertyName("score")]
    public int Score { get; set; }

    /// <summary>
    /// 问题列表
    /// </summary>
    [JsonPropertyName("issues")]
    public List<ValidationIssue> Issues { get; set; } = new();

    /// <summary>
    /// 建议列表
    /// </summary>
    [JsonPropertyName("suggestions")]
    public List<string> Suggestions { get; set; } = new();

    /// <summary>
    /// 错误消息（如果验证失败）
    /// </summary>
    [JsonPropertyName("error")]
    public string? Error { get; set; }
}

/// <summary>
/// 验证问题
/// </summary>
public class ValidationIssue
{
    /// <summary>
    /// 问题严重性 (error, warning, info)
    /// </summary>
    [JsonPropertyName("severity")]
    public string Severity { get; set; } = "info";

    /// <summary>
    /// 问题字段
    /// </summary>
    [JsonPropertyName("field")]
    public string? Field { get; set; }

    /// <summary>
    /// 问题描述
    /// </summary>
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    /// <summary>
    /// 修复建议
    /// </summary>
    [JsonPropertyName("suggestion")]
    public string? Suggestion { get; set; }
}

/// <summary>
/// Token 使用信息
/// </summary>
public class AIUsageInfo
{
    /// <summary>
    /// 输入 Token 数
    /// </summary>
    [JsonPropertyName("promptTokens")]
    public int PromptTokens { get; set; }

    /// <summary>
    /// 输出 Token 数
    /// </summary>
    [JsonPropertyName("completionTokens")]
    public int CompletionTokens { get; set; }

    /// <summary>
    /// 总 Token 数
    /// </summary>
    [JsonPropertyName("totalTokens")]
    public int TotalTokens { get; set; }

    /// <summary>
    /// 估算成本（美元）
    /// </summary>
    [JsonPropertyName("estimatedCost")]
    public double EstimatedCost { get; set; }
}
