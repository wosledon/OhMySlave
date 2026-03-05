using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Services;

namespace OhMySlave.ServiceTests;

public class AIGenerateServiceTests
{
    private readonly Mock<ILlmClientFactory> _llmClientFactoryMock;
    private readonly Mock<ILlmProviderService> _llmProviderServiceMock;
    private readonly Mock<ILogger<AIGenerateService>> _loggerMock;
    private readonly AIGenerateService _aiGenerateService;

    public AIGenerateServiceTests()
    {
        _llmClientFactoryMock = new Mock<ILlmClientFactory>();
        _llmProviderServiceMock = new Mock<ILlmProviderService>();
        _loggerMock = new Mock<ILogger<AIGenerateService>>();
        _aiGenerateService = new AIGenerateService(
            _llmClientFactoryMock.Object,
            _llmProviderServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GenerateAgentAsync_SuccessfulGeneration_ReturnsGeneratedAgentWithSuggestions()
    {
        // Arrange
        var llmResponse = new LlmResponse
        {
            Content = """
            {
                "name": "CodeReviewer",
                "role": "Code review specialist",
                "systemPrompt": "Review code for quality issues",
                "recommendedModel": "gpt-4",
                "temperature": 0.5,
                "maxTokens": 2048,
                "tools": ["code_execution"],
                "generationNotes": "Auto-generated"
            }
            """,
            Usage = new UsageInfo { PromptTokens = 100, CompletionTokens = 200, TotalTokens = 300 },
            Cost = 0.05
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmResponse);

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.GenerateAgentAsync("Create a code reviewer agent", "provider1");

        // Assert
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result!.Data.Should().NotBeNull();
        result!.Data!.Name.Should().Be("CodeReviewer");
        result!.Data!.Role.Should().Be("Code review specialist");
        result!.Suggestions.Should().NotBeEmpty();
        result!.Usage!.PromptTokens.Should().Be(100);
        result!.Usage!.CompletionTokens.Should().Be(200);
        result!.UsedModel.Should().Be("gpt-4o-mini");
    }

    [Fact]
    public async Task GenerateAgentAsync_WithException_ReturnsWithError()
    {
        // Arrange
        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("LLM service unavailable"));

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.GenerateAgentAsync("Test prompt", "provider1");

        // Assert
        result.Should().NotBeNull();
        result!.Success.Should().BeFalse();
        result!.Error.Should().Contain("LLM service unavailable");
        result!.Data.Should().BeNull();
    }

    [Fact]
    public async Task GenerateAgentAsync_WithContext_AddsContextToPrompt()
    {
        // Arrange
        var llmResponse = new LlmResponse
        {
            Content = """
            {
                "name": "ContextAwareAgent",
                "role": "Context aware role",
                "systemPrompt": "Has context awareness",
                "recommendedModel": "gpt-4"
            }
            """,
            Usage = new UsageInfo { PromptTokens = 100, CompletionTokens = 50, TotalTokens = 150 },
            Cost = 0.02
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmResponse);

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.GenerateAgentAsync(
            "Create an agent",
            providerId: "provider1",
            context: "Project context: web development");

        // Assert
        result!.Success.Should().BeTrue();
        result!.Data!.Name.Should().Be("ContextAwareAgent");
    }

    [Fact]
    public async Task GenerateTeamAsync_SuccessfulGeneration_ReturnsGeneratedTeamWithSuggestions()
    {
        // Arrange
        var llmResponse = new LlmResponse
        {
            Content = """
            {
                "name": "DevelopmentTeam",
                "description": "Team for development tasks",
                "workflowType": "Sequential",
                "agents": [
                    {
                        "name": "Developer",
                        "role": "Develops code",
                        "systemPrompt": "Write code",
                        "recommendedModel": "gpt-4"
                    }
                ],
                "workflowConfigNotes": "Sequential workflow",
                "generationNotes": "Auto-generated"
            }
            """,
            Usage = new UsageInfo { PromptTokens = 150, CompletionTokens = 300, TotalTokens = 450 },
            Cost = 0.08
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmResponse);

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.GenerateTeamAsync("Create a development team", "provider1");

        // Assert
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result!.Data.Should().NotBeNull();
        result!.Data!.Name.Should().Be("DevelopmentTeam");
        result!.Data!.Agents.Should().HaveCount(1);
        result!.Data!.Agents[0].Name.Should().Be("Developer");
        result!.Suggestions.Should().NotBeEmpty();
    }

    [Fact]
    public async Task OptimizeAgentAsync_SuccessfulOptimization_ReturnsOptimizedConfig()
    {
        // Arrange
        var llmResponse = new LlmResponse
        {
            Content = """
            {
                "optimizedConfig": {
                    "name": "OptimizedAgent",
                    "role": "Optimized role",
                    "systemPrompt": "Improved prompt",
                    "recommendedModel": "gpt-4-turbo"
                },
                "changes": [
                    {
                        "field": "systemPrompt",
                        "oldValue": "Original prompt",
                        "newValue": "Improved prompt",
                        "reason": "Better clarity"
                    }
                ]
            }
            """,
            Usage = new UsageInfo { PromptTokens = 200, CompletionTokens = 250, TotalTokens = 450 },
            Cost = 0.06
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmResponse);

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.OptimizeAgentAsync("{\"name\":\"Test\"}", "improve performance", "provider1");

        // Assert
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result!.OptimizedConfig.Should().NotBeNull();
        result!.OptimizedConfig!.Name.Should().Be("OptimizedAgent");
        result!.Changes.Should().HaveCount(1);
        result!.Changes[0].Field.Should().Be("systemPrompt");
    }

    [Fact]
    public async Task OptimizeTeamAsync_SuccessfulOptimization_ReturnsOptimizedConfig()
    {
        // Arrange
        var llmResponse = new LlmResponse
        {
            Content = """
            {
                "optimizedConfig": {
                    "name": "OptimizedTeam",
                    "description": "Optimized team",
                    "workflowType": "Parallel",
                    "agents": [
                        {
                            "name": "OptimizedAgent",
                            "role": "Role"
                        }
                    ]
                },
                "changes": []
            }
            """,
            Usage = new UsageInfo { PromptTokens = 250, CompletionTokens = 400, TotalTokens = 650 },
            Cost = 0.10
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmResponse);

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.OptimizeTeamAsync("{\"name\":\"Test\"}", "improve collaboration", "provider1");

        // Assert
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
        result!.OptimizedConfig.Should().NotBeNull();
        result!.OptimizedConfig!.Name.Should().Be("OptimizedTeam");
    }

    [Fact]
    public async Task ValidateAgentAsync_ValidAgent_ReturnsValidationResult()
    {
        // Arrange
        var llmResponse = new LlmResponse
        {
            Content = """
            {
                "isValid": true,
                "score": 85,
                "issues": [],
                "suggestions": ["Good configuration"]
            }
            """,
            Usage = new UsageInfo { PromptTokens = 100, CompletionTokens = 150, TotalTokens = 250 },
            Cost = 0.03
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmResponse);

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.ValidateAgentAsync("{\"name\":\"Test\",\"role\":\"Test role\",\"systemPrompt\":\"System\"}", "provider1");

        // Assert
        result.Should().NotBeNull();
        result!.IsValid.Should().BeTrue();
        result!.Score.Should().Be(85);
        result!.Issues.Should().BeEmpty();
        result!.Suggestions.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ValidateTeamAsync_ValidTeam_ReturnsValidationResult()
    {
        // Arrange
        var llmResponse = new LlmResponse
        {
            Content = """
            {
                "isValid": true,
                "score": 90,
                "issues": [],
                "suggestions": ["Excellent team setup"]
            }
            """,
            Usage = new UsageInfo { PromptTokens = 120, CompletionTokens = 180, TotalTokens = 300 },
            Cost = 0.04
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmResponse);

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.ValidateTeamAsync("{\"name\":\"Test\",\"agents\":[]}", "provider1");

        // Assert
        result.Should().NotBeNull();
        result!.IsValid.Should().BeTrue();
        result!.Score.Should().Be(90);
    }

    [Fact]
    public async Task GetLlmClientAsync_WithSpecifiedProviderId_UsesSpecifiedProvider()
    {
        // Arrange
        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.DefaultModel).Returns("gpt-4o");
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LlmResponse { Content = """{"name":"TestAgent","role":"Role","systemPrompt":"Prompt","recommendedModel":"gpt-4o"}""" });

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act & Assert
        // GetLlmClientAsync 是私有方法，通过公共方法间接测试
        var result = await _aiGenerateService.GenerateAgentAsync("test", "provider1");
        
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task GetLlmClientAsync_WithoutProviderId_UsesFirstEnabledProvider()
    {
        // Arrange
        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.DefaultModel).Returns("gpt-4o");
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LlmResponse { Content = """{"name":"TestAgent","role":"Role","systemPrompt":"Prompt","recommendedModel":"gpt-4o"}""" });

        var providers = new List<LlmProvider>
        {
            new() { Id = "provider1", IsEnabled = true, DefaultModel = "gpt-4o" }
        };

        _llmProviderServiceMock.Setup(s => s.GetEnabledAsync())
            .ReturnsAsync(providers);
        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act & Assert
        var result = await _aiGenerateService.GenerateAgentAsync("test");
        
        result.Should().NotBeNull();
        result!.Success.Should().BeTrue();
    }

    [Fact]
    public async Task GetLlmClientAsync_WithoutEnabledProvider_ThrowsInvalidOperationException()
    {
        // Arrange
        _llmProviderServiceMock.Setup(s => s.GetEnabledAsync())
            .ReturnsAsync(new List<LlmProvider>());

        // Act
        var result = await _aiGenerateService.GenerateAgentAsync("test");

        // Assert
        // The service catches exceptions and returns Success=false
        result.Should().NotBeNull();
        result!.Success.Should().BeFalse();
        result!.Error.Should().Contain("No LLM provider");
    }

    [Fact]
    public async Task GenerateAgentAsync_WithSpecifiedModel_UsesSpecifiedModel()
    {
        // Arrange
        var llmResponse = new LlmResponse
        {
            Content = """
            {
                "name": "SpecifiedModelAgent",
                "role": "Role",
                "systemPrompt": "Prompt",
                "recommendedModel": "gpt-4-turbo"
            }
            """,
            Usage = new UsageInfo { PromptTokens = 100, CompletionTokens = 100, TotalTokens = 200 },
            Cost = 0.03
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmResponse);

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.GenerateAgentAsync("Create agent", "provider1", "gpt-4-turbo");

        // Assert
        result!.Success.Should().BeTrue();
        result!.UsedModel.Should().Be("gpt-4-turbo");
    }

    [Fact]
    public async Task GenerateTeamAsync_WithException_ReturnsWithError()
    {
        // Arrange
        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("LLM timeout"));

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.GenerateTeamAsync("Test prompt", "provider1");

        // Assert
        result.Should().NotBeNull();
        result!.Success.Should().BeFalse();
        result!.Error.Should().Contain("LLM timeout");
    }

    [Fact]
    public async Task OptimizeAgentAsync_WithException_ReturnsWithError()
    {
        // Arrange
        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ThrowsAsync(new Exception("Optimization failed"));

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        // Act
        var result = await _aiGenerateService.OptimizeAgentAsync("{\"name\":\"Test\"}", "improve performance", "provider1");

        // Assert
        result.Should().NotBeNull();
        result!.Success.Should().BeFalse();
        result!.Error.Should().Contain("Optimization failed");
    }
}
