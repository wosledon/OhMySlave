using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Services;

namespace OhMySlave.ServiceTests;

public class MetricServiceTests
{
    private readonly Mock<IRepository<Metric>> _metricRepositoryMock;
    private readonly Mock<IRepository<AgentTask>> _taskRepositoryMock;
    private readonly Mock<IRepository<AgentTeam>> _teamRepositoryMock;
    private readonly Mock<ILogger<MetricService>> _loggerMock;
    private readonly MetricService _metricService;

    public MetricServiceTests()
    {
        _metricRepositoryMock = new Mock<IRepository<Metric>>();
        _taskRepositoryMock = new Mock<IRepository<AgentTask>>();
        _teamRepositoryMock = new Mock<IRepository<AgentTeam>>();
        _loggerMock = new Mock<ILogger<MetricService>>();
        _metricService = new MetricService(
            _metricRepositoryMock.Object,
            _taskRepositoryMock.Object,
            _teamRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task RecordMetricAsync_AddsMetric()
    {
        // Arrange
        _metricRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Metric>()))
            .Callback<Metric>(m => m.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((Metric m) => m);

        // Act
        await _metricService.RecordMetricAsync("team1", "test_metric", 100.5, "test metadata");

        // Assert
        _metricRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Metric>()), Times.Once);
    }

    [Fact]
    public async Task GetTeamMetricsAsync_WithTimeRangeFilter_ReturnsFilteredMetrics()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var metrics = new List<Metric>
        {
            new() { Id = "1", TeamId = "team1", RecordedAt = now.AddDays(-1) },
            new() { Id = "2", TeamId = "team1", RecordedAt = now },
            new() { Id = "3", TeamId = "team2", RecordedAt = now }
        };

        _metricRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(metrics);

        // Act
        var startDate = now.AddDays(-2);
        var endDate = now;
        var result = await _metricService.GetTeamMetricsAsync("team1", startDate, endDate);

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(m => m.TeamId == "team1");
    }

    [Fact]
    public async Task GetStatisticsAsync_WithTimeRangeFilter_ReturnsFilteredStatistics()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tasks = new List<AgentTask>
        {
            new() { Id = "1", TeamId = "team1", Status = TaskStatusEnum.Completed, CreatedAt = now.AddDays(-2), StartedAt = now.AddDays(-2), CompletedAt = now.AddDays(-1), Cost = 1.0 },
            new() { Id = "2", TeamId = "team1", Status = TaskStatusEnum.Completed, CreatedAt = now.AddDays(-2), StartedAt = now.AddDays(-3), CompletedAt = now.AddDays(-2), Cost = 2.0 },
            new() { Id = "3", TeamId = "team1", Status = TaskStatusEnum.Pending, CreatedAt = now },
            new() { Id = "4", TeamId = "team2", Status = TaskStatusEnum.Completed, CreatedAt = now.AddDays(-2), StartedAt = now.AddDays(-2), CompletedAt = now.AddDays(-1), Cost = 3.0 }
        };

        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var startDate = now.AddDays(-3);
        var endDate = now;
        var result = await _metricService.GetStatisticsAsync("team1", startDate, endDate);

        // Assert
        result.TotalTasks.Should().Be(3);
        result.Completed.Should().Be(2);
        result.TotalCost.Should().Be(3.0);
        result.SuccessRate.Should().Be(66.66666666666666);
    }

    [Fact]
    public async Task GetStatisticsAsync_WithCompletedTasks_CalculatesAvgDuration()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tasks = new List<AgentTask>
        {
            new() { Id = "1", TeamId = "team1", Status = TaskStatusEnum.Completed, StartedAt = now.AddDays(-1), CompletedAt = now, Cost = 1.0 },
            new() { Id = "2", TeamId = "team1", Status = TaskStatusEnum.Pending, CreatedAt = now }
        };

        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _metricService.GetStatisticsAsync("team1");

        // Assert
        result.AvgDuration.Should().Be(86400); // 1 day in seconds
    }

    [Fact]
    public async Task GetStatisticsAsync_WithoutCompletedTasks_AvgDurationIsZero()
    {
        // Arrange
        var tasks = new List<AgentTask>
        {
            new() { Id = "1", TeamId = "team1", Status = TaskStatusEnum.Pending, CreatedAt = DateTime.UtcNow }
        };

        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _metricService.GetStatisticsAsync("team1");

        // Assert
        result.AvgDuration.Should().Be(0);
    }

    [Fact]
    public async Task GetStatisticsAsync_CalculatesTrends()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var tasks = new List<AgentTask>
        {
            new() { Id = "1", TeamId = "team1", Status = TaskStatusEnum.Completed, CreatedAt = now.Date.AddDays(-1), StartedAt = now.Date.AddDays(-2), CompletedAt = now.Date.AddDays(-1), Cost = 1.0 },
            new() { Id = "2", TeamId = "team1", Status = TaskStatusEnum.Completed, CreatedAt = now.Date, StartedAt = now.Date.AddDays(-1), CompletedAt = now.Date, Cost = 2.0 },
            new() { Id = "3", TeamId = "team1", Status = TaskStatusEnum.Completed, CreatedAt = now.Date, StartedAt = now.Date.AddDays(-1), CompletedAt = now.Date, Cost = 3.0 }
        };

        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _metricService.GetStatisticsAsync("team1");

        // Assert
        result.Trends.Should().NotBeEmpty();
        result.Trends.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetOverallMetricsAsync_ReturnsOverallMetrics()
    {
        // Arrange
        var teams = new List<AgentTeam>
        {
            new() { Id = "team1", Name = "Team1" },
            new() { Id = "team2", Name = "Team2" }
        };

        var tasks = new List<AgentTask>
        {
            new() { Id = "1", TeamId = "team1", Status = TaskStatusEnum.Completed, StartedAt = DateTime.UtcNow.AddDays(-1), CompletedAt = DateTime.UtcNow, Cost = 1.0 },
            new() { Id = "2", TeamId = "team1", Status = TaskStatusEnum.Failed, Cost = 0.5 },
            new() { Id = "3", TeamId = "team2", Status = TaskStatusEnum.Completed, StartedAt = DateTime.UtcNow.AddDays(-1), CompletedAt = DateTime.UtcNow, Cost = 2.0 }
        };

        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(teams);
        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _metricService.GetOverallMetricsAsync();

        // Assert
        result.TotalTeams.Should().Be(2);
        result.TotalTasks.Should().Be(3);
        result.TotalCost.Should().Be(3.5);
        result.AvgSuccessRate.Should().Be(66.66666666666666);
        result.TopTeams.Should().HaveCount(2);
    }

    [Fact]
    public async Task GetOverallMetricsAsync_WithTimeRangeFilter_ReturnsFilteredMetrics()
    {
        // Arrange
        var now = DateTime.UtcNow;
        var teams = new List<AgentTeam>
        {
            new() { Id = "team1", Name = "Team1" },
            new() { Id = "team2", Name = "Team2" }
        };

        var tasks = new List<AgentTask>
        {
            new() { Id = "1", TeamId = "team1", Status = TaskStatusEnum.Completed, CreatedAt = now.AddDays(-1) },
            new() { Id = "2", TeamId = "team2", Status = TaskStatusEnum.Completed, CreatedAt = now.AddDays(-2) },
            new() { Id = "3", TeamId = "team1", Status = TaskStatusEnum.Completed, CreatedAt = now }
        };

        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(teams);
        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var startDate = now.AddDays(-1);
        var endDate = now;
        var result = await _metricService.GetOverallMetricsAsync(startDate, endDate);

        // Assert
        result.TotalTasks.Should().Be(2);
    }

    [Fact]
    public async Task GetOverallMetricsAsync_CalculatesTopTeams()
    {
        // Arrange
        var teams = new List<AgentTeam>
        {
            new() { Id = "team1", Name = "Team1" },
            new() { Id = "team2", Name = "Team2" },
            new() { Id = "team3", Name = "Team3" }
        };

        var tasks = new List<AgentTask>
        {
            new() { Id = "1", TeamId = "team1", Status = TaskStatusEnum.Completed },
            new() { Id = "2", TeamId = "team1", Status = TaskStatusEnum.Completed },
            new() { Id = "3", TeamId = "team1", Status = TaskStatusEnum.Failed },
            new() { Id = "4", TeamId = "team2", Status = TaskStatusEnum.Completed },
            new() { Id = "5", TeamId = "team3", Status = TaskStatusEnum.Completed }
        };

        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(teams);
        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _metricService.GetOverallMetricsAsync();

        // Assert
        result.TopTeams.Should().HaveCount(3);
        result.TopTeams[0].TeamId.Should().Be("team1"); // Team with most tasks
        result.TopTeams[0].TaskCount.Should().Be(3);
    }

    [Fact]
    public async Task GetOverallMetricsAsync_CalculatesTotalAgents()
    {
        // Arrange
        var teams = new List<AgentTeam>
        {
            new() { Id = "team1", Name = "Team1", Agents = new List<Agent> { new(), new() } },
            new() { Id = "team2", Name = "Team2", Agents = new List<Agent> { new() } }
        };

        var tasks = new List<AgentTask>();

        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(teams);
        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);

        // Act
        var result = await _metricService.GetOverallMetricsAsync();

        // Assert
        result.TotalAgents.Should().Be(3);
    }
}
