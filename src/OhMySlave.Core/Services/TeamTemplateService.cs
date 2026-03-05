using System.Text.Json;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 团队模板服务实现
/// </summary>
public class TeamTemplateService : ITeamTemplateService
{
    private readonly ITeamTemplateRepository _templateRepository;
    private readonly IAgentTeamService _teamService;

    public TeamTemplateService(ITeamTemplateRepository templateRepository, IAgentTeamService teamService)
    {
        _templateRepository = templateRepository;
        _teamService = teamService;
    }

    public async Task<IEnumerable<TeamTemplate>> GetAllAsync()
    {
        return await _templateRepository.GetAllAsync();
    }

    public async Task<TeamTemplate?> GetByIdAsync(string id)
    {
        return await _templateRepository.GetByIdAsync(id);
    }

    public async Task<IEnumerable<TeamTemplate>> GetByCategoryAsync(string category)
    {
        return await _templateRepository.GetByCategoryAsync(category);
    }

    public async Task<IEnumerable<TeamTemplate>> GetBuiltInAsync()
    {
        return await _templateRepository.GetBuiltInAsync();
    }

    public async Task<AgentTeam> CreateTeamFromTemplateAsync(string templateId, string teamName, string? ownerId = null)
    {
        var template = await _templateRepository.GetByIdAsync(templateId);
        if (template == null)
            throw new InvalidOperationException($"Template with id {templateId} not found");

        TemplateConfig? config;
        try
        {
            config = JsonSerializer.Deserialize<TemplateConfig>(template.TeamConfig);
        }
        catch (JsonException ex)
        {
            throw new InvalidOperationException("Invalid template configuration", ex);
        }
        
        if (config == null)
            throw new InvalidOperationException("Invalid template configuration");

        var team = new AgentTeam
        {
            Name = teamName,
            Description = template.Description,
            WorkflowType = config.Workflow?.Type ?? WorkflowType.Sequential,
            WorkflowConfig = JsonSerializer.Serialize(config.Workflow),
            TemplateId = templateId,
            OwnerId = ownerId,
            Status = TeamStatus.Active
        };

        var agents = config.Agents.Select(a => new Agent
        {
            Name = a.Name,
            Role = a.Role,
            SystemPrompt = a.SystemPrompt,
            LlmProviderId = "", // 需要在创建时选择
            ModelName = a.Model ?? "",
            Temperature = a.Temperature ?? 0.7,
            MaxTokens = a.MaxTokens,
            Tools = a.Tools != null ? JsonSerializer.Serialize(a.Tools) : null,
            OrderIndex = a.OrderIndex ?? 0,
            IsActive = true
        });

        return await _teamService.CreateAsync(team, agents);
    }

    public async Task InitializeBuiltInTemplatesAsync()
    {
        var existingBuiltIns = await _templateRepository.GetBuiltInAsync();
        if (existingBuiltIns.Any()) return; // 已初始化

        var templates = new List<TeamTemplate>
        {
            new()
            {
                Name = "代码审查团队",
                Description = "多 Agent 协作进行代码审查",
                Category = "开发",
                Icon = "Code",
                IsBuiltIn = true,
                TeamConfig = JsonSerializer.Serialize(new TemplateConfig
                {
                    Workflow = new WorkflowConfig { Type = WorkflowType.Sequential },
                    Agents = new List<AgentTemplateConfig>
                    {
                        new()
                        {
                            Name = "架构师",
                            Role = "审查代码架构和设计模式",
                            SystemPrompt = "你是一位经验丰富的软件架构师，专注于代码质量、设计模式和架构最佳实践。请审查代码并提供改进建议。",
                            Model = "gpt-4o",
                            Temperature = 0.3,
                            OrderIndex = 0
                        },
                        new()
                        {
                            Name = "安全专家",
                            Role = "检查安全漏洞和最佳实践",
                            SystemPrompt = "你是一位安全专家，专注于识别代码中的安全漏洞和潜在风险。请仔细检查并提供安全建议。",
                            Model = "claude-3-sonnet",
                            Temperature = 0.2,
                            OrderIndex = 1
                        }
                    }
                })
            },
            new()
            {
                Name = "写作助手团队",
                Description = "协助内容创作和润色",
                Category = "写作",
                Icon = "Edit",
                IsBuiltIn = true,
                TeamConfig = JsonSerializer.Serialize(new TemplateConfig
                {
                    Workflow = new WorkflowConfig { Type = WorkflowType.Sequential },
                    Agents = new List<AgentTemplateConfig>
                    {
                        new()
                        {
                            Name = "创意写手",
                            Role = "生成创意内容",
                            SystemPrompt = "你是一位创意写手，擅长生成有趣、引人入胜的内容。请根据主题创作高质量的内容。",
                            Model = "gpt-4o",
                            Temperature = 0.8,
                            OrderIndex = 0
                        },
                        new()
                        {
                            Name = "编辑",
                            Role = "润色和校对",
                            SystemPrompt = "你是一位专业编辑，专注于改进文本的清晰度、语法和风格。请润色内容使其更加专业。",
                            Model = "gpt-4o-mini",
                            Temperature = 0.4,
                            OrderIndex = 1
                        }
                    }
                })
            },
            new()
            {
                Name = "简单助手",
                Description = "单一 Agent 回答各种问题",
                Category = "通用",
                Icon = "Chat",
                IsBuiltIn = true,
                TeamConfig = JsonSerializer.Serialize(new TemplateConfig
                {
                    Workflow = new WorkflowConfig { Type = WorkflowType.Sequential },
                    Agents = new List<AgentTemplateConfig>
                    {
                        new()
                        {
                            Name = "助手",
                            Role = "回答问题和提供帮助",
                            SystemPrompt = "你是一位乐于助人的 AI 助手，可以回答各种问题并提供有用的建议。",
                            Model = "gpt-4o-mini",
                            Temperature = 0.7,
                            OrderIndex = 0
                        }
                    }
                })
            }
        };

        foreach (var template in templates)
        {
            await _templateRepository.AddAsync(template);
        }
    }

    private class TemplateConfig
    {
        public WorkflowConfig? Workflow { get; set; }
        public List<AgentTemplateConfig> Agents { get; set; } = new();
    }

    private class WorkflowConfig
    {
        public WorkflowType Type { get; set; }
    }

    private class AgentTemplateConfig
    {
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? SystemPrompt { get; set; }
        public string? Model { get; set; }
        public double? Temperature { get; set; }
        public int? MaxTokens { get; set; }
        public List<string>? Tools { get; set; }
        public int? OrderIndex { get; set; }
    }
}
