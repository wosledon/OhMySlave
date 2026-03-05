using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Services;

namespace OhMySlave.ServiceTests;

public class AgentOrchestratorServiceTests
{
    private readonly Mock<IAgentTeamService> _teamServiceMock;
    private readonly Mock<ILlmClientFactory> _llmClientFactoryMock;
    private readonly Mock<IRepository<AgentTask>> _taskRepositoryMock;
    private readonly Mock<IRepository<Log>> _logRepositoryMock;
    private readonly Mock<IRepository<Metric>> _metricRepositoryMock;
    private readonly Mock<ILogger<AgentOrchestratorService>> _loggerMock;
    private readonly AgentOrchestratorService _orchestratorService;

    public AgentOrchestratorServiceTests()
    {
        _teamServiceMock = new Mock<IAgentTeamService>();
        _llmClientFactoryMock = new Mock<ILlmClientFactory>();
        _taskRepositoryMock = new Mock<IRepository<AgentTask>>();
        _logRepositoryMock = new Mock<IRepository<Log>>();
        _metricRepositoryMock = new Mock<IRepository<Metric>>();
        _loggerMock = new Mock<ILogger<AgentOrchestratorService>>();
        _orchestratorService = new AgentOrchestratorService(
            _teamServiceMock.Object,
            _llmClientFactoryMock.Object,
            _taskRepositoryMock.Object,
            _logRepositoryMock.Object,
            _metricRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteTaskAsync_SequentialWorkflow_ShouldExecuteSequentially()
    {
        // Arrange
        var team = new AgentTeam
        {
            Id = "team1",
            Name = "Test Team",
            Status = TeamStatus.Active,
            WorkflowType = WorkflowType.Sequential,
            Agents = new List<Agent>
            {
                new() { Id = "agent1", Name = "Agent1", Role = "Role1", LlmProviderId = "provider1", ModelName = "model1", Temperature = 0.7, MaxTokens = 2048, IsActive = true, OrderIndex = 0 },
                new() { Id = "agent2", Name = "Agent2", Role = "Role2", LlmProviderId = "provider1", ModelName = "model1", Temperature = 0.7, MaxTokens = 2048, IsActive = true, OrderIndex = 1 }
            }
        };
        
        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LlmResponse { Content = "Result", Model = "model1", Cost = 0.01 });

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        _teamServiceMock.Setup(s => s.GetByIdWithAgentsAsync("team1"))
            .ReturnsAsync(team);
        _taskRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AgentTask>()))
            .Callback<AgentTask>(t => t.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((AgentTask t) => t);
        _taskRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<AgentTask>()));
        _logRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Log>()));
        _metricRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Metric>()));

        // Act
        var result = await _orchestratorService.ExecuteTaskAsync("team1", "Test task");

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Result.Should().NotBeNull();
        result.Steps.Should().HaveCount(2);
        _taskRepositoryMock.Verify(r => r.AddAsync(It.IsAny<AgentTask>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteTaskAsync_ParallelWorkflow_ShouldExecuteInParallel()
    {
        // Arrange
        var team = new AgentTeam
        {
            Id = "team1",
            Name = "Test Team",
            Status = TeamStatus.Active,
            WorkflowType = WorkflowType.Parallel,
            Agents = new List<Agent>
            {
                new() { Id = "agent1", Name = "Agent1", Role = "Role1", LlmProviderId = "provider1", ModelName = "model1", Temperature = 0.7, MaxTokens = 2048, IsActive = true, OrderIndex = 0 },
                new() { Id = "agent2", Name = "Agent2", Role = "Role2", LlmProviderId = "provider1", ModelName = "model1", Temperature = 0.7, MaxTokens = 2048, IsActive = true, OrderIndex = 1 }
            }
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LlmResponse { Content = "Result", Model = "model1", Cost = 0.01 });

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        _teamServiceMock.Setup(s => s.GetByIdWithAgentsAsync("team1"))
            .ReturnsAsync(team);
        _taskRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AgentTask>()))
            .Callback<AgentTask>(t => t.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((AgentTask t) => t);
        _taskRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<AgentTask>()));
        _logRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Log>()));
        _metricRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Metric>()));

        // Act
        var result = await _orchestratorService.ExecuteTaskAsync("team1", "Test task");

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Steps.Should().HaveCount(2);
        result.Cost.Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task ExecuteTaskAsync_NonExistentTeam_ThrowsArgumentException()
    {
        // Arrange
        _teamServiceMock.Setup(s => s.GetByIdWithAgentsAsync("non-existing"))
            .ReturnsAsync((AgentTeam?)null);

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => _orchestratorService.ExecuteTaskAsync("non-existing", "Test task"));
    }

    [Fact]
    public async Task ExecuteTaskAsync_InactiveTeam_ThrowsInvalidOperationException()
    {
        // Arrange
        var team = new AgentTeam
        {
            Id = "team1",
            Name = "Test Team",
            Status = TeamStatus.Inactive,
            Agents = new List<Agent>()
        };

        _teamServiceMock.Setup(s => s.GetByIdWithAgentsAsync("team1"))
            .ReturnsAsync(team);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _orchestratorService.ExecuteTaskAsync("team1", "Test task"));
    }

    [Fact]
    public async Task CancelTaskAsync_WithRunningTask_ReturnsTrue()
    {
        // Arrange
        var cts = new CancellationTokenSource();
        var orchestrator = new AgentOrchestratorService(
            _teamServiceMock.Object,
            _llmClientFactoryMock.Object,
            _taskRepositoryMock.Object,
            _logRepositoryMock.Object,
            _metricRepositoryMock.Object,
            _loggerMock.Object);

        // Manually add a running task
        typeof(AgentOrchestratorService)
            .GetField("_runningTasks", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(orchestrator, new System.Collections.Concurrent.ConcurrentDictionary<string, CancellationTokenSource>
            {
                ["task1"] = cts
            });

        // Act
        var result = await orchestrator.CancelTaskAsync("task1");

        // Assert
        result.Should().BeTrue();
        cts.Token.IsCancellationRequested.Should().BeTrue();
    }

    [Fact]
    public async Task CancelTaskAsync_WithNonExistentTask_ReturnsFalse()
    {
        // Arrange
        var orchestrator = new AgentOrchestratorService(
            _teamServiceMock.Object,
            _llmClientFactoryMock.Object,
            _taskRepositoryMock.Object,
            _logRepositoryMock.Object,
            _metricRepositoryMock.Object,
            _loggerMock.Object);

        // Act
        var result = await orchestrator.CancelTaskAsync("non-existing");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task GetTaskStatusAsync_WithExistingTask_ReturnsStatus()
    {
        // Arrange
        var task = new AgentTask { Id = "task1", Status = TaskStatusEnum.Completed, StartedAt = DateTime.UtcNow, CompletedAt = DateTime.UtcNow };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("task1"))
            .ReturnsAsync(task);

        // Act
        var result = await _orchestratorService.GetTaskStatusAsync("task1");

        // Assert
        result.Should().NotBeNull();
        result!.TaskId.Should().Be("task1");
        result!.Status.Should().Be("Completed");
    }

    [Fact]
    public async Task GetTaskStatusAsync_WithNonExistentTask_ReturnsNull()
    {
        // Arrange
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("non-existing"))
            .ReturnsAsync((AgentTask?)null);

        // Act
        var result = await _orchestratorService.GetTaskStatusAsync("non-existing");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task ExecuteTaskAsync_GroupChatWorkflow_ShouldExecuteGroupChat()
    {
        // Arrange
        var team = new AgentTeam
        {
            Id = "team1",
            Name = "Test Team",
            Status = TeamStatus.Active,
            WorkflowType = WorkflowType.GroupChat,
            Agents = new List<Agent>
            {
                new() { Id = "agent1", Name = "Agent1", Role = "Role1", LlmProviderId = "provider1", ModelName = "model1", Temperature = 0.7, MaxTokens = 2048, IsActive = true, OrderIndex = 0 },
                new() { Id = "agent2", Name = "Agent2", Role = "Role2", LlmProviderId = "provider1", ModelName = "model1", Temperature = 0.7, MaxTokens = 2048, IsActive = true, OrderIndex = 1 }
            }
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LlmResponse { Content = "Response from agent", Model = "model1", Cost = 0.01 });

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        _teamServiceMock.Setup(s => s.GetByIdWithAgentsAsync("team1"))
            .ReturnsAsync(team);
        _taskRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AgentTask>()))
            .Callback<AgentTask>(t => t.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((AgentTask t) => t);
        _taskRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<AgentTask>()));
        _logRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Log>()));
        _metricRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Metric>()));

        // Act
        var result = await _orchestratorService.ExecuteTaskAsync("team1", "Test task");

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeTrue();
        result.Steps.Should().NotBeEmpty();
    }

    [Fact]
    public async Task ExecuteTaskAsync_TaskCancelled_SetsFailedStatus()
    {
        // Arrange
        var team = new AgentTeam
        {
            Id = "team1",
            Name = "Test Team",
            Status = TeamStatus.Active,
            WorkflowType = WorkflowType.Sequential,
            Agents = new List<Agent>
            {
                new() { Id = "agent1", Name = "Agent1", Role = "Role1", LlmProviderId = "provider1", ModelName = "model1", Temperature = 0.7, MaxTokens = 2048, IsActive = true, OrderIndex = 0 }
            }
        };

        var llmClient = new Mock<ILlmClient>();
        llmClient.Setup(c => c.ChatAsync(It.IsAny<LlmRequest>(), It.IsAny<CancellationToken>()))
            .Throws(new OperationCanceledException());

        _llmClientFactoryMock.Setup(f => f.CreateClientAsync("provider1", It.IsAny<CancellationToken>()))
            .ReturnsAsync(llmClient.Object);

        _teamServiceMock.Setup(s => s.GetByIdWithAgentsAsync("team1"))
            .ReturnsAsync(team);
        _taskRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AgentTask>()))
            .Callback<AgentTask>(t => t.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((AgentTask t) => t);
        _taskRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<AgentTask>()));
        _logRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Log>()));
        _metricRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Metric>()));

        // Act
        var result = await _orchestratorService.ExecuteTaskAsync("team1", "Test task", cancellationToken: new CancellationToken(true));

        // Assert
        result.Should().NotBeNull();
        result.Success.Should().BeFalse();
        result.Error.Should().Be("Task cancelled");
    }
}
