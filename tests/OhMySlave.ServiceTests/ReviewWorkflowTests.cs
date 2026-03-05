using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Services;

namespace OhMySlave.ServiceTests;

public class ReviewWorkflowTests
{
    private readonly Mock<IAgentOrchestratorService> _orchestratorServiceMock;
    private readonly Mock<IMessageBus> _messageBusMock;
    private readonly Mock<IRepository<AgentTask>> _taskRepositoryMock;
    private readonly Mock<ILogger<ReviewWorkflow>> _loggerMock;
    private readonly ReviewWorkflow _reviewWorkflow;

    public ReviewWorkflowTests()
    {
        _orchestratorServiceMock = new Mock<IAgentOrchestratorService>();
        _messageBusMock = new Mock<IMessageBus>();
        _taskRepositoryMock = new Mock<IRepository<AgentTask>>();
        _loggerMock = new Mock<ILogger<ReviewWorkflow>>();
        _reviewWorkflow = new ReviewWorkflow(
            _orchestratorServiceMock.Object,
            _messageBusMock.Object,
            _taskRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ReviewApproved_ReturnsApprovedResult()
    {
        // Arrange
        var task = new AgentTask { Id = "task1", TeamId = "team1" };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("task1"))
            .ReturnsAsync(task);

        // 确保返回的 JSON 格式正确
        string executionResultJson = "{\"approved\":true,\"score\":90,\"summary\":\"Approved\",\"comments\":[\"Great work\"],\"requiredChanges\":[]}";
        var executionResult = new ExecutionResult
        {
            Success = true,
            Result = executionResultJson
        };

        Console.WriteLine($"Mock setup with Result: {executionResultJson}");

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(executionResult);

        var criteria = new ReviewCriteria { MinScore = 70 };

        // Act
        var result = await _reviewWorkflow.ExecuteAsync("task1", "Content to review", criteria);

        // Debug: print the result
        Console.WriteLine($"Approved: {result!.Approved}, Score: {result!.Score}, Summary: {result!.Summary}");

        // Assert
        result.Should().NotBeNull();
        result!.Approved.Should().BeTrue();
        result!.Score.Should().Be(90);
        result!.Summary.Should().Contain("Approved");
    }

    [Fact]
    public async Task ExecuteAsync_ReviewNotApproved_ButPassesMinScore_ReturnsApproved()
    {
        // Arrange
        var task = new AgentTask { Id = "task1", TeamId = "team1" };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("task1"))
            .ReturnsAsync(task);

        // approved=false 但 score=75 >= MinScore=70，应该通过
        var executionResult = new ExecutionResult
        {
            Success = true,
            Result = "{\"approved\":false,\"score\":75,\"summary\":\"Approved by score\",\"comments\":[\"Good\"],\"requiredChanges\":[]}"
        };

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(executionResult);

        var criteria = new ReviewCriteria { MinScore = 70 };

        // Act
        var result = await _reviewWorkflow.ExecuteAsync("task1", "Content to review", criteria);

        // Assert
        result.Should().NotBeNull();
        result!.Approved.Should().BeTrue();
        result!.Score.Should().Be(75);
    }

    [Fact]
    public async Task ExecuteAsync_ReviewFailsAndRequestsRevisions_PerformsRevision()
    {
        // Arrange
        var task = new AgentTask { Id = "task1", TeamId = "team1" };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("task1"))
            .ReturnsAsync(task);

        // 第一轮评审失败（score=50 < 70，需要修改）
        var reviewResult = new ExecutionResult
        {
            Success = true,
            Result = "{\"approved\":false,\"score\":50,\"summary\":\"Needs revision\",\"comments\":[\"Needs improvement\"],\"requiredChanges\":[\"Change 1\",\"Change 2\"]}"
        };

        // 第二轮修改
        var reviseResult1 = new ExecutionResult
        {
            Success = true,
            Result = "{\"approved\":false,\"score\":60,\"summary\":\"Still needs work\",\"comments\":[\"Better but not enough\"],\"requiredChanges\":[]}"
        };
        
        var reviseResult2 = new ExecutionResult
        {
            Success = true,
            Result = "{\"approved\":true,\"score\":80,\"summary\":\"Approved after revision\",\"comments\":[\"Better now\"],\"requiredChanges\":[]}"
        };

        _orchestratorServiceMock.SetupSequence(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reviewResult)
            .ReturnsAsync(reviseResult1)
            .ReturnsAsync(reviseResult2);

        var criteria = new ReviewCriteria { MinScore = 70 };
        _reviewWorkflow.MaxRounds = 2;

        // Act
        var result = await _reviewWorkflow.ExecuteAsync("task1", "Original content", criteria);

        // Assert
        result.Should().NotBeNull();
        result!.Approved.Should().BeTrue();
        result!.Score.Should().Be(80);
        _orchestratorServiceMock.Verify(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()), Times.Exactly(3));
    }

    [Fact]
    public async Task ExecuteAsync_ExceedsMaxRounds_ReturnsLastResult()
    {
        // Arrange
        var task = new AgentTask { Id = "task1", TeamId = "team1" };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("task1"))
            .ReturnsAsync(task);

        var reviewResult = new ExecutionResult
        {
            Success = true,
            Result = "{\"approved\":false,\"score\":50,\"summary\":\"Still needs work\",\"comments\":[\"Needs more work\"],\"requiredChanges\":[\"Change 1\"]}"
        };

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reviewResult);

        var criteria = new ReviewCriteria { MinScore = 70 };
        _reviewWorkflow.MaxRounds = 3;

        // Act
        var result = await _reviewWorkflow.ExecuteAsync("task1", "Content", criteria);

        // Assert
        result.Should().NotBeNull();
        result!.Approved.Should().BeFalse();
        result!.Summary.Should().Contain("rounds");
    }

    [Fact]
    public async Task ExecuteAsync_TaskNotFound_ReturnsFailedResult()
    {
        // Arrange
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("non-existing"))
            .ReturnsAsync((AgentTask?)null);

        var criteria = new ReviewCriteria { MinScore = 70 };

        // Act
        var result = await _reviewWorkflow.ExecuteAsync("non-existing", "Content", criteria);

        // Assert
        result.Should().NotBeNull();
        result!.Approved.Should().BeFalse();
        result!.Summary.Should().Contain("not found");
        result!.Score.Should().Be(0);
    }

    [Fact]
    public async Task ExecuteAsync_FailedRevision_ReturnsFailedResult()
    {
        // Arrange
        var orchestratorMock = new Mock<IAgentOrchestratorService>();
        var messageBusMock = new Mock<IMessageBus>();
        var taskRepositoryMock = new Mock<IRepository<AgentTask>>();
        var loggerMock = new Mock<ILogger<ReviewWorkflow>>();
        
        var task = new AgentTask { Id = "task1", TeamId = "team1" };
        taskRepositoryMock.Setup(r => r.GetByIdAsync("task1"))
            .ReturnsAsync(task);

        var reviewResult = new ExecutionResult
        {
            Success = true,
            Result = "{\"approved\":false,\"score\":50,\"summary\":\"Needs revision\",\"comments\":[\"Needs improvement\"],\"requiredChanges\":[\"Change 1\"]}"
        };

        // 修复：修改失败时，Result 可能为 null，需要处理
        var reviseResult = new ExecutionResult
        {
            Success = false,
            Result = "test", // 使用非空字符串而不是空字符串
            Error = "Revision failed"
        };

        orchestratorMock.SetupSequence(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(reviewResult)
            .ReturnsAsync(reviseResult)
            .ReturnsAsync(new ExecutionResult { Success = true, Result = "{\"approved\":false,\"score\":40,\"summary\":\"Still needs work\",\"comments\":[\"Still not good\"],\"requiredChanges\":[]}" });

        var reviewWorkflow = new ReviewWorkflow(
            orchestratorMock.Object,
            messageBusMock.Object,
            taskRepositoryMock.Object,
            loggerMock.Object);
        
        reviewWorkflow.MaxRounds = 2;

        var criteria = new ReviewCriteria { MinScore = 70 };

        // Act
        var result = await reviewWorkflow.ExecuteAsync("task1", "Content", criteria);

        // Assert
        result.Should().NotBeNull();
        result!.Approved.Should().BeFalse();
    }

    [Fact]
    public async Task ExecuteAsync_ParseError_ReturnsFailedResult()
    {
        // Arrange
        var task = new AgentTask { Id = "task1", TeamId = "team1" };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("task1"))
            .ReturnsAsync(task);

        var executionResult = new ExecutionResult
        {
            Success = true,
            Result = "invalid json"
        };

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(executionResult);

        var criteria = new ReviewCriteria { MinScore = 70 };

        // Act
        var result = await _reviewWorkflow.ExecuteAsync("task1", "Content", criteria);

        // Assert
        result.Should().NotBeNull();
        result!.Approved.Should().BeFalse();
        result!.Summary.Should().Contain("Failed to parse");
    }

    [Fact]
    public async Task ExecuteAsync_CancellationRequested_ThrowsOperationCanceledException()
    {
        // Arrange
        var task = new AgentTask { Id = "task1", TeamId = "team1" };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("task1"))
            .ReturnsAsync(task);

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());

        var criteria = new ReviewCriteria { MinScore = 70 };

        // Act & Assert
        await Assert.ThrowsAsync<OperationCanceledException>(() => _reviewWorkflow.ExecuteAsync("task1", "Content", criteria, new CancellationToken(true)));
    }
}
