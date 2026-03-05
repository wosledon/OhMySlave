namespace OhMySlave.Api.Models;

/// <summary>
/// 创建 Agent 请求
/// </summary>
public class CreateAgentRequest
{
    public string TeamId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? SystemPrompt { get; set; }
    public string LlmProviderId { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public double Temperature { get; set; } = 0.7;
    public int? MaxTokens { get; set; }
    public List<string>? Tools { get; set; }
    public int OrderIndex { get; set; } = 0;
}

/// <summary>
/// 更新 Agent 请求
/// </summary>
public class UpdateAgentRequest
{
    public string Name { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string? SystemPrompt { get; set; }
    public string LlmProviderId { get; set; } = string.Empty;
    public string ModelName { get; set; } = string.Empty;
    public double Temperature { get; set; } = 0.7;
    public int? MaxTokens { get; set; }
    public List<string>? Tools { get; set; }
    public int OrderIndex { get; set; } = 0;
    public bool IsActive { get; set; } = true;
}

/// <summary>
/// 创建 Team 请求
/// </summary>
public class CreateTeamRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string WorkflowType { get; set; } = "Sequential";
    public string? WorkflowConfig { get; set; }
    public List<CreateAgentRequest>? Agents { get; set; }
    
    public Core.Enums.WorkflowType GetWorkflowType()
    {
        return WorkflowType.ToLower() switch
        {
            "sequential" => Core.Enums.WorkflowType.Sequential,
            "parallel" => Core.Enums.WorkflowType.Parallel,
            "groupchat" => Core.Enums.WorkflowType.GroupChat,
            _ => Core.Enums.WorkflowType.Sequential
        };
    }
}

/// <summary>
/// 更新 Team 请求
/// </summary>
public class UpdateTeamRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string WorkflowType { get; set; } = "Sequential";
    public string? WorkflowConfig { get; set; }
    
    public Core.Enums.WorkflowType GetWorkflowType()
    {
        return WorkflowType.ToLower() switch
        {
            "sequential" => Core.Enums.WorkflowType.Sequential,
            "parallel" => Core.Enums.WorkflowType.Parallel,
            "groupchat" => Core.Enums.WorkflowType.GroupChat,
            _ => Core.Enums.WorkflowType.Sequential
        };
    }
}

/// <summary>
/// 克隆 Team 请求
/// </summary>
public class CloneTeamRequest
{
    public string? NewName { get; set; }
}

/// <summary>
/// 导入 Team 请求
/// </summary>
public class ImportTeamRequest
{
    public string JsonConfig { get; set; } = string.Empty;
}

/// <summary>
/// 从模板创建 Team 请求
/// </summary>
public class CreateTeamFromTemplateRequest
{
    public string TemplateId { get; set; } = string.Empty;
    public string? TeamName { get; set; }
    public string? OwnerId { get; set; }
}

/// <summary>
/// 创建 LLM 提供商请求
/// </summary>
public class CreateLlmProviderRequest
{
    public string Name { get; set; } = string.Empty;
    public string ProviderType { get; set; } = string.Empty;
    public string? ApiKey { get; set; }
    public string? BaseUrl { get; set; }
    public string? DefaultModel { get; set; }
    public bool IsEnabled { get; set; } = true;
    
    public Core.Enums.LlmProviderType GetProviderType()
    {
        return ProviderType.ToLower() switch
        {
            "openai" => Core.Enums.LlmProviderType.OpenAI,
            "azureopenai" => Core.Enums.LlmProviderType.AzureOpenAI,
            "anthropic" => Core.Enums.LlmProviderType.Anthropic,
            "google" => Core.Enums.LlmProviderType.Google,
            "ollama" => Core.Enums.LlmProviderType.Ollama,
            "lmstudio" => Core.Enums.LlmProviderType.LMStudio,
            "custom" => Core.Enums.LlmProviderType.Custom,
            _ => throw new ArgumentException($"Unknown provider type: {ProviderType}")
        };
    }
}

/// <summary>
/// 更新 LLM 提供商请求
/// </summary>
public class UpdateLlmProviderRequest
{
    public string Name { get; set; } = string.Empty;
    public string? ApiKey { get; set; }
    public string? BaseUrl { get; set; }
    public string? DefaultModel { get; set; }
    public bool IsEnabled { get; set; } = true;
}

/// <summary>
/// 创建任务请求
/// </summary>
public class CreateTaskRequest
{
    public string TeamId { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int Priority { get; set; } = 0;
    public string? UserId { get; set; }
}

/// <summary>
/// 更新任务请求
/// </summary>
public class UpdateTaskRequest
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int Priority { get; set; } = 0;
}

/// <summary>
/// 执行任务请求
/// </summary>
public class ExecuteTaskRequest
{
    public string Description { get; set; } = string.Empty;
    public string? UserId { get; set; }
}

/// <summary>
/// LLM 提供商响应
/// </summary>
public class LlmProviderResponse
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string ProviderType { get; set; } = string.Empty; // 小写字符串
    public string? ApiKey { get; set; }
    public string? BaseUrl { get; set; }
    public string? DefaultModel { get; set; }
    public bool IsEnabled { get; set; }
    public int Priority { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }

    public static LlmProviderResponse FromEntity(Core.Entities.LlmProvider provider)
    {
        return new LlmProviderResponse
        {
            Id = provider.Id,
            Name = provider.Name,
            ProviderType = provider.ProviderType.ToString().ToLower(), // 转换为小写
            ApiKey = null, // 不返回 API Key
            BaseUrl = provider.BaseUrl,
            DefaultModel = provider.DefaultModel,
            IsEnabled = provider.IsEnabled,
            Priority = provider.Priority,
            CreatedAt = provider.CreatedAt,
            UpdatedAt = provider.UpdatedAt
        };
    }
}
