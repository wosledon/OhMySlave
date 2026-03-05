using Microsoft.EntityFrameworkCore;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;

namespace OhMySlave.Db.Data;

/// <summary>
/// 数据库初始化器
/// </summary>
public class DbInitializer
{
    private readonly AppDbContext _context;

    public DbInitializer(AppDbContext context)
    {
        _context = context;
    }

    public async Task InitializeAsync()
    {
        // 确保数据库已创建
        await _context.Database.EnsureCreatedAsync();

        // 初始化 LLM 提供商
        await InitializeLlmProvidersAsync();

        // 初始化团队模板
        await InitializeTeamTemplatesAsync();

        // 初始化默认用户
        await InitializeDefaultUserAsync();
    }

    private async Task InitializeDefaultUserAsync()
    {
        if (await _context.Users.AnyAsync())
            return; // 已初始化

        var defaultUser = new User
        {
            Id = "default-user",
            Username = "Admin",
            Email = "admin@localhost",
            BadgeLevel = 1,
            Points = 0,
            CreatedAt = DateTime.UtcNow
        };

        _context.Users.Add(defaultUser);
        await _context.SaveChangesAsync();
    }

    private async Task InitializeLlmProvidersAsync()
    {
        if (await _context.LlmProviders.AnyAsync())
            return; // 已初始化

        var providers = new List<LlmProvider>
        {
            new()
            {
                Name = "OpenAI",
                ProviderType = LlmProviderType.OpenAI,
                BaseUrl = "https://api.openai.com/v1",
                DefaultModel = "gpt-4o",
                IsEnabled = false, // 需要用户配置 API Key
                Priority = 1
            },
            new()
            {
                Name = "Azure OpenAI",
                ProviderType = LlmProviderType.AzureOpenAI,
                DefaultModel = "gpt-4",
                IsEnabled = false,
                Priority = 2
            },
            new()
            {
                Name = "Anthropic Claude",
                ProviderType = LlmProviderType.Anthropic,
                BaseUrl = "https://api.anthropic.com",
                DefaultModel = "claude-3-sonnet",
                IsEnabled = false,
                Priority = 3
            },
            new()
            {
                Name = "Google Gemini",
                ProviderType = LlmProviderType.Google,
                BaseUrl = "https://generativelanguage.googleapis.com",
                DefaultModel = "gemini-1.5-pro",
                IsEnabled = false,
                Priority = 4
            },
            new()
            {
                Name = "Ollama (本地)",
                ProviderType = LlmProviderType.Ollama,
                BaseUrl = "http://localhost:11434",
                DefaultModel = "llama3",
                IsEnabled = true, // 本地服务默认启用
                Priority = 5
            },
            new()
            {
                Name = "LM Studio (本地)",
                ProviderType = LlmProviderType.LMStudio,
                BaseUrl = "http://localhost:1234/v1",
                IsEnabled = true, // 本地服务默认启用
                Priority = 6
            },
            new()
            {
                Name = "自定义",
                ProviderType = LlmProviderType.Custom,
                IsEnabled = false,
                Priority = 7
            }
        };

        await _context.LlmProviders.AddRangeAsync(providers);
        await _context.SaveChangesAsync();
    }

    private async Task InitializeTeamTemplatesAsync()
    {
        if (await _context.TeamTemplates.AnyAsync())
            return; // 已初始化

        var templates = new List<TeamTemplate>
        {
            new()
            {
                Name = "代码审查团队",
                Description = "多 Agent 协作进行代码审查",
                Category = "开发",
                Icon = "Code",
                IsBuiltIn = true,
                TeamConfig = """
                {
                    "workflow": { "type": "Sequential" },
                    "agents": [
                        {
                            "name": "架构师",
                            "role": "审查代码架构和设计模式",
                            "systemPrompt": "你是一位经验丰富的软件架构师，专注于代码质量、设计模式和架构最佳实践。",
                            "temperature": 0.3
                        },
                        {
                            "name": "安全专家",
                            "role": "检查安全漏洞和最佳实践",
                            "systemPrompt": "你是一位安全专家，专注于识别代码中的安全漏洞和潜在风险。",
                            "temperature": 0.2
                        }
                    ]
                }
                """
            },
            new()
            {
                Name = "写作助手团队",
                Description = "协助内容创作和润色",
                Category = "写作",
                Icon = "Edit",
                IsBuiltIn = true,
                TeamConfig = """
                {
                    "workflow": { "type": "Sequential" },
                    "agents": [
                        {
                            "name": "创意写手",
                            "role": "生成创意内容",
                            "systemPrompt": "你是一位创意写手，擅长生成有趣、引人入胜的内容。",
                            "temperature": 0.8
                        },
                        {
                            "name": "编辑",
                            "role": "润色和校对",
                            "systemPrompt": "你是一位专业编辑，专注于改进文本的清晰度、语法和风格。",
                            "temperature": 0.4
                        }
                    ]
                }
                """
            },
            new()
            {
                Name = "简单助手",
                Description = "单一 Agent 回答各种问题",
                Category = "通用",
                Icon = "Chat",
                IsBuiltIn = true,
                TeamConfig = """
                {
                    "workflow": { "type": "Sequential" },
                    "agents": [
                        {
                            "name": "助手",
                            "role": "回答问题和提供帮助",
                            "systemPrompt": "你是一位乐于助人的 AI 助手，可以回答各种问题并提供有用的建议。",
                            "temperature": 0.7
                        }
                    ]
                }
                """
            }
        };

        await _context.TeamTemplates.AddRangeAsync(templates);
        await _context.SaveChangesAsync();
    }
}
