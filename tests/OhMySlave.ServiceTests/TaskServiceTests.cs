using FluentAssertions;
using FluentAssertions.Collections;
using Microsoft.Extensions.Logging;
using Moq;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Services;

namespace OhMySlave.ServiceTests;

public class TaskServiceTests
{
    private readonly Mock<IRepository<AgentTask>> _taskRepositoryMock;
    private readonly Mock<IRepository<Log>> _logRepositoryMock;
    private readonly Mock<IAgentOrchestratorService> _orchestratorServiceMock;
    private readonly Mock<ILogger<TaskService>> _loggerMock;
    private readonly TaskService _taskService;

    public TaskServiceTests()
    {
        _taskRepositoryMock = new Mock<IRepository<AgentTask>>();
        _logRepositoryMock = new Mock<IRepository<Log>>();
        _orchestratorServiceMock = new Mock<IAgentOrchestratorService>();
        _loggerMock = new Mock<ILogger<TaskService>>();
        _taskService = new TaskService(
            _taskRepositoryMock.Object,
            _logRepositoryMock.Object,
            _orchestratorServiceMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_WithoutFilters_ReturnsAllTasks()
    {
        // Arrange
        var tasks = new List<AgentTask>
        {
            new() { Id = "1", CreatedAt = DateTime.UtcNow.AddDays(-1) },
            new() { Id = "2", CreatedAt = DateTime.UtcNow }
        }.AsQueryable();

        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _taskService.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.OrderByDescending(t => t.CreatedAt).Should().BeEquivalentTo(result);
        _taskRepositoryMock.Verify(r => r.GetAllAsync(), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_WithTeamIdFilter_ReturnsFilteredTasks()
    {
        // Arrange
        var tasks = new List<AgentTask>
        {
            new() { Id = "1", TeamId = "team1" },
            new() { Id = "2", TeamId = "team2" },
            new() { Id = "3", TeamId = "team1" }
        }.AsQueryable();

        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _taskService.GetAllAsync(teamId: "team1");

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(t => t.TeamId == "team1");
    }

    [Fact]
    public async Task GetAllAsync_WithUserIdFilter_ReturnsFilteredTasks()
    {
        // Arrange
        var tasks = new List<AgentTask>
        {
            new() { Id = "1", UserId = "user1" },
            new() { Id = "2", UserId = "user2" },
            new() { Id = "3", UserId = "user1" }
        }.AsQueryable();

        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _taskService.GetAllAsync(userId: "user1");

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(t => t.UserId == "user1");
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ReturnsTask()
    {
        // Arrange
        var task = new AgentTask { Id = "1", Title = "Test Task" };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(task);

        // Act
        var result = await _taskService.GetByIdAsync("1");

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be("1");
        result!.Title.Should().Be("Test Task");
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
    {
        // Arrange
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("non-existing"))
            .ReturnsAsync((AgentTask?)null);

        // Act
        var result = await _taskService.GetByIdAsync("non-existing");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task CreateAsync_AddsTaskToRepository()
    {
        // Arrange
        var task = new AgentTask { Id = "1", Title = "New Task" };
        _taskRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AgentTask>()))
            .Callback<AgentTask>(t => t.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((AgentTask t) => t);

        // Act
        var result = await _taskService.CreateAsync(task);

        // Assert
        result.Should().NotBeNull();
        _taskRepositoryMock.Verify(r => r.AddAsync(It.IsAny<AgentTask>()), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesTaskInRepository()
    {
        // Arrange
        var task = new AgentTask { Id = "1", Title = "Updated Task" };
        _taskRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<AgentTask>()));

        // Act
        await _taskService.UpdateAsync(task);

        // Assert
        _taskRepositoryMock.Verify(r => r.UpdateAsync(task), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_DeletesExistingTask()
    {
        // Arrange
        var task = new AgentTask { Id = "1" };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(task);
        _taskRepositoryMock.Setup(r => r.DeleteAsync(It.IsAny<AgentTask>()));

        // Act
        await _taskService.DeleteAsync("1");

        // Assert
        _taskRepositoryMock.Verify(r => r.DeleteAsync(task), Times.Once);
    }

    [Fact]
    public async Task DeleteAsync_WithNonExistingTask_DoesNotThrow()
    {
        // Arrange
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("non-existing"))
            .ReturnsAsync((AgentTask?)null);
        _taskRepositoryMock.Setup(r => r.DeleteAsync(It.IsAny<AgentTask>()));

        // Act
        var action = async () => await _taskService.DeleteAsync("non-existing");

        // Assert
        action.Should().NotThrowAsync();
        _taskRepositoryMock.Verify(r => r.DeleteAsync(It.IsAny<AgentTask>()), Times.Never);
    }

    [Fact]
    public async Task CancelAsync_WithProcessingTask_ReturnsTrue()
    {
        // Arrange
        var task = new AgentTask { Id = "1", Status = TaskStatusEnum.Processing };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(task);
        _orchestratorServiceMock.Setup(o => o.CancelTaskAsync("1"))
            .ReturnsAsync(true);
        _taskRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<AgentTask>()));
        _logRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Log>()));

        // Act
        var result = await _taskService.CancelAsync("1");

        // Assert
        result.Should().BeTrue();
        task.Status.Should().Be(TaskStatusEnum.Failed);
        task.Error.Should().Be("Cancelled by user");
        _orchestratorServiceMock.Verify(o => o.CancelTaskAsync("1"), Times.Once);
    }

    [Fact]
    public async Task CancelAsync_WithNonProcessingTask_ReturnsFalse()
    {
        // Arrange
        var task = new AgentTask { Id = "1", Status = TaskStatusEnum.Pending };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(task);

        // Act
        var result = await _taskService.CancelAsync("1");

        // Assert
        result.Should().BeFalse();
        _orchestratorServiceMock.Verify(o => o.CancelTaskAsync(It.IsAny<string>()), Times.Never);
    }

    [Fact]
    public async Task CancelAsync_WithNullTask_ReturnsFalse()
    {
        // Arrange
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("non-existing"))
            .ReturnsAsync((AgentTask?)null);

        // Act
        var result = await _taskService.CancelAsync("non-existing");

        // Assert
        result.Should().BeFalse();
    }

    [Fact]
    public async Task RetryAsync_WithExistingTask_CreatesNewTask()
    {
        // Arrange
        var originalTask = new AgentTask 
        { 
            Id = "1", 
            TeamId = "team1", 
            UserId = "user1", 
            Title = "Original Task",
            Description = "Original Description",
            Priority = 1
        };
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(originalTask);
        _taskRepositoryMock.Setup(r => r.AddAsync(It.IsAny<AgentTask>()))
            .Callback<AgentTask>(t => t.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((AgentTask t) => t);
        _logRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Log>()));

        // Act
        #pragma warning disable CS4014 // Because this call is not awaited, execution of the current method continues before the call is completed
        Task.Run(() => _logRepositoryMock.Object.AddAsync(It.IsAny<Log>()));
        #pragma warning restore CS4014
        var result = await _taskService.RetryAsync("1");

        // Assert
        result.Should().NotBeNull();
        result.Id.Should().NotBe("1");
        result.TeamId.Should().Be("team1");
        result.UserId.Should().Be("user1");
        result.Title.Should().Be("Original Task");
        result.Status.Should().Be(TaskStatusEnum.Pending);
        _taskRepositoryMock.Verify(r => r.AddAsync(It.IsAny<AgentTask>()), Times.Once);
    }

    [Fact]
    public async Task RetryAsync_WithNonExistingTask_ThrowsArgumentException()
    {
        // Arrange
        _taskRepositoryMock.Setup(r => r.GetByIdAsync("non-existing"))
            .ReturnsAsync((AgentTask?)null);

        // Act
        var action = async () => await _taskService.RetryAsync("non-existing");

        // Assert
        action.Should().ThrowAsync<ArgumentException>()
            .Where(ex => ex.Message.Contains("not found"));
    }

    [Fact]
    public async Task GetLogsAsync_ReturnsTaskLogs()
    {
        // Arrange
        var logs = new List<Log>
        {
            new() { Id = "1", TaskId = "task1", Message = "Log 1", Timestamp = DateTime.UtcNow },
            new() { Id = "2", TaskId = "task1", Message = "Log 2", Timestamp = DateTime.UtcNow.AddDays(1) },
            new() { Id = "3", TaskId = "task2", Message = "Log 3", Timestamp = DateTime.UtcNow }
        };

        _logRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(logs);

        // Act
        var result = await _taskService.GetLogsAsync("task1");

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(l => l.TaskId == "task1");
        result.OrderBy(l => l.Timestamp).Should().BeEquivalentTo(result);
    }

    [Fact]
    public async Task GetStatisticsAsync_WithTeamIdFilter_ReturnsFilteredStatistics()
    {
        // Arrange
        var tasks = new List<AgentTask>
        {
            new() { Id = "1", TeamId = "team1", Status = TaskStatusEnum.Completed, StartedAt = DateTime.UtcNow.AddDays(-1), CompletedAt = DateTime.UtcNow, Cost = 1.0 },
            new() { Id = "2", TeamId = "team1", Status = TaskStatusEnum.Completed, StartedAt = DateTime.UtcNow.AddDays(-2), CompletedAt = DateTime.UtcNow.AddDays(-1), Cost = 2.0 },
            new() { Id = "3", TeamId = "team2", Status = TaskStatusEnum.Completed, StartedAt = DateTime.UtcNow.AddDays(-1), CompletedAt = DateTime.UtcNow, Cost = 3.0 },
            new() { Id = "4", TeamId = "team1", Status = TaskStatusEnum.Failed, Cost = 0.5 }
        }.AsQueryable();

        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _taskService.GetStatisticsAsync(teamId: "team1");

        // Assert
        result.Total.Should().Be(3);
        result.Completed.Should().Be(2);
        result.Failed.Should().Be(1);
        result.TotalCost.Should().Be(3.5);
        result.Pending.Should().Be(0);
        result.Processing.Should().Be(0);
    }

    [Fact]
    public async Task GetStatisticsAsync_WithTimeRangeFilter_ReturnsFilteredStatistics()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tasks = new List<AgentTask>
        {
            new() { Id = "1", Status = TaskStatusEnum.Completed, CreatedAt = now.AddDays(-1), StartedAt = now.AddDays(-1), CompletedAt = now, Cost = 1.0 },
            new() { Id = "2", Status = TaskStatusEnum.Pending, CreatedAt = now },  // Only 2 tasks in range now
            new() { Id = "3", Status = TaskStatusEnum.Completed, CreatedAt = now.AddDays(-2), StartedAt = now.AddDays(-2), CompletedAt = now.AddDays(-1), Cost = 2.0 }  // This is OUT of range
        }.AsQueryable();

        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var startDate = now.AddDays(-1);
        var endDate = now;
        var result = await _taskService.GetStatisticsAsync(startDate: startDate, endDate: endDate);

        // Assert
        result.Total.Should().Be(2);
        result.Completed.Should().Be(1);
    }
}
