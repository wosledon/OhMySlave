using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Services;

namespace OhMySlave.ServiceTests;

public class BadgeServiceTests
{
    private readonly Mock<IRepository<Badge>> _badgeRepositoryMock;
    private readonly Mock<IRepository<User>> _userRepositoryMock;
    private readonly Mock<IRepository<AgentTask>> _taskRepositoryMock;
    private readonly Mock<IRepository<AgentTeam>> _teamRepositoryMock;
    private readonly Mock<ILogger<BadgeService>> _loggerMock;
    private readonly BadgeService _badgeService;

    public BadgeServiceTests()
    {
        _badgeRepositoryMock = new Mock<IRepository<Badge>>();
        _userRepositoryMock = new Mock<IRepository<User>>();
        _taskRepositoryMock = new Mock<IRepository<AgentTask>>();
        _teamRepositoryMock = new Mock<IRepository<AgentTeam>>();
        _loggerMock = new Mock<ILogger<BadgeService>>();
        _badgeService = new BadgeService(
            _badgeRepositoryMock.Object,
            _userRepositoryMock.Object,
            _taskRepositoryMock.Object,
            _teamRepositoryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task GetUserBadgesAsync_ReturnsUserBadges()
    {
        // Arrange
        var badges = new List<Badge>
        {
            new() { Id = "1", UserId = "user1", BadgeType = "FirstTask" },
            new() { Id = "2", UserId = "user1", BadgeType = "TaskMaster10" },
            new() { Id = "3", UserId = "user2", BadgeType = "FirstTeam" }
        };

        _badgeRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(badges);

        // Act
        var result = await _badgeService.GetUserBadgesAsync("user1");

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(b => b.UserId == "user1");
    }

    [Fact]
    public async Task AwardBadgeAsync_UniqueBadge_AddsBadge()
    {
        // Arrange
        var badges = new List<Badge>();

        _badgeRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(badges);
        _badgeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Badge>()))
            .Callback<Badge>(b => b.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((Badge b) => b);

        var user = new User { Id = "user1", Points = 100 };
        _userRepositoryMock.Setup(r => r.GetByIdAsync("user1"))
            .ReturnsAsync(user);
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>()));

        // Act
        var result = await _badgeService.AwardBadgeAsync("user1", BadgeType.FirstTask);

        // Assert
        result.Should().NotBeNull();
        result.UserId.Should().Be("user1");
        result.BadgeType.Should().Be("FirstTask");
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Badge>()), Times.Once);
        user.Points.Should().Be(110); // 100 + 10 points
    }

    [Fact]
    public async Task AwardBadgeAsync_ExistingBadge_ThrowsInvalidOperationException()
    {
        // Arrange
        var badges = new List<Badge>
        {
            new() { Id = "1", UserId = "user1", BadgeType = "FirstTask" }
        };

        _badgeRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(badges);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _badgeService.AwardBadgeAsync("user1", BadgeType.FirstTask));
    }

    [Fact]
    public async Task CheckAndAwardAchievementsAsync_FirstTeamBadge_GrantsBadge()
    {
        // Arrange
        var badges = new List<Badge>();

        _badgeRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(badges);

        _userRepositoryMock.Setup(r => r.GetByIdAsync("user1"))
            .ReturnsAsync(new User { Id = "user1", CreatedAt = DateTime.UtcNow });

        var teams = new List<AgentTeam>
        {
            new() { Id = "team1", OwnerId = "user1" }
        };

        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(teams);
        _badgeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Badge>()))
            .Callback<Badge>(b => b.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((Badge b) => b);
        _userRepositoryMock.Setup(r => r.UpdateAsync(It.IsAny<User>()));

        // Act
        await _badgeService.CheckAndAwardAchievementsAsync("user1");

        // Assert
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Badge>()), Times.Once);
        // Verify FirstTeam badge was awarded
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.Is<Badge>(b => b.BadgeType == "FirstTeam")), Times.Once);
    }

    [Fact]
    public async Task CheckAndAwardAchievementsAsync_FirstTaskBadge_GrantsBadge()
    {
        // Arrange
        var badges = new List<Badge>();
        var tasks = new List<AgentTask>
        {
            new() { Id = "task1", UserId = "user1", Status = OhMySlave.Core.Enums.TaskStatusEnum.Completed, CreatedAt = DateTime.UtcNow }
        };

        _badgeRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(badges);
        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);
        _userRepositoryMock.Setup(r => r.GetByIdAsync("user1"))
            .ReturnsAsync(new User { Id = "user1", CreatedAt = DateTime.UtcNow });
        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<AgentTeam>());
        _badgeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Badge>()))
            .Callback<Badge>(b => b.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((Badge b) => b);

        // Act
        await _badgeService.CheckAndAwardAchievementsAsync("user1");

        // Assert
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Badge>()), Times.Once);
        // Verify FirstTask badge was awarded
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.Is<Badge>(b => b.BadgeType == "FirstTask")), Times.Once);
    }

    [Fact]
    public async Task CheckAndAwardAchievementsAsync_TaskMaster10Badge_GrantsBadge()
    {
        // Arrange
        var badges = new List<Badge>();
        var tasks = Enumerable.Range(1, 10).Select(i => new AgentTask
        {
            Id = $"task{i}",
            UserId = "user1",
            Status = OhMySlave.Core.Enums.TaskStatusEnum.Completed,
            CreatedAt = DateTime.UtcNow.AddDays(-i)
        }).ToList();

        _badgeRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(badges);
        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);
        _userRepositoryMock.Setup(r => r.GetByIdAsync("user1"))
            .ReturnsAsync(new User { Id = "user1", CreatedAt = DateTime.UtcNow });
        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<AgentTeam>());
        _badgeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Badge>()))
            .Callback<Badge>(b => b.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((Badge b) => b);

        // Act
        await _badgeService.CheckAndAwardAchievementsAsync("user1");

        // Assert
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Badge>()), Times.AtLeastOnce());
        // Verify TaskMaster10 badge was awarded (when completed >= 10)
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.Is<Badge>(b => b.BadgeType == "TaskMaster10")), Times.Once);
    }

    [Fact]
    public void GetAvailableBadgeTypes_ReturnsAllBadgeTypes()
    {
        // Act
        var result = _badgeService.GetAvailableBadgeTypes();

        // Assert
        result.Should().HaveCount(11);
        result.Should().Contain(b => b.Type == BadgeType.FirstTask);
        result.Should().Contain(b => b.Type == BadgeType.FirstTeam);
        result.Should().Contain(b => b.Type == BadgeType.TaskMaster10);
        result.Should().Contain(b => b.Type == BadgeType.TaskMaster50);
        result.Should().Contain(b => b.Type == BadgeType.TaskMaster100);
        result.Should().Contain(b => b.Type == BadgeType.TeamBuilder3);
        result.Should().Contain(b => b.Type == BadgeType.TeamBuilder5);
        result.Should().Contain(b => b.Type == BadgeType.SpeedDemon);
        result.Should().Contain(b => b.Type == BadgeType.NightOwl);
        result.Should().Contain(b => b.Type == BadgeType.EarlyAdopter);
        result.Should().Contain(b => b.Type == BadgeType.PowerUser);
    }

    [Fact]
    public async Task CheckAndAwardAchievementsAsync_SpeedDemonBadge_GrantsBadge()
    {
        // Arrange
        var badgeCount = 0;
        // Use a shared list that gets updated when AddAsync is called
        var badges = new List<Badge>();
        var task = new AgentTask
        {
            Id = "task1",
            UserId = "user1",
            Status = OhMySlave.Core.Enums.TaskStatusEnum.Completed,
            StartedAt = DateTime.UtcNow.AddSeconds(-30),  // 30 seconds to be safe
            CompletedAt = DateTime.UtcNow
        };
        var tasks = new List<AgentTask> { task };

        _badgeRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(() => badges.AsQueryable()); // Use Func to get fresh reference
        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks.AsQueryable()); // Use AsQueryable for proper filtering
        _userRepositoryMock.Setup(r => r.GetByIdAsync("user1"))
            .ReturnsAsync(new User { Id = "user1", CreatedAt = DateTime.UtcNow, Points = 0 });
        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<AgentTeam>().AsQueryable());
        _badgeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Badge>()))
            .Callback<Badge>(b =>
            {
                b.Id = Guid.NewGuid().ToString();
                badgeCount++;
                badges.Add(b); // Add to the shared list
                Console.WriteLine($"Badge added: {b.BadgeType} (total: {badgeCount})");
            })
            .ReturnsAsync((Badge b) => b);

        // Act
        await _badgeService.CheckAndAwardAchievementsAsync("user1");

        // Assert
        Console.WriteLine($"Total badges awarded: {badgeCount}");
        // Verify how many badges were awarded
        badgeCount.Should().BeGreaterOrEqualTo(2); // Should have at least FirstTask and SpeedDemon
        // Verify SpeedDemon badge was awarded
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.Is<Badge>(b => b.BadgeType == "SpeedDemon")), Times.Once());
        // Also verify FirstTask was awarded (it comes first alphabetically)
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.Is<Badge>(b => b.BadgeType == "FirstTask")), Times.Once());
    }

    [Fact]
    public async Task CheckAndAwardAchievementsAsync_EarlyAdopterBadge_GrantsBadge()
    {
        // Arrange
        var badges = new List<Badge>();
        var tasks = new List<AgentTask>();

        _badgeRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(badges);
        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks);
        _userRepositoryMock.Setup(r => r.GetByIdAsync("user1"))
            .ReturnsAsync(new User { Id = "user1", CreatedAt = new DateTime(2024, 12, 15) });
        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<AgentTeam>());
        _badgeRepositoryMock.Setup(r => r.AddAsync(It.IsAny<Badge>()))
            .Callback<Badge>(b => b.Id = Guid.NewGuid().ToString())
            .ReturnsAsync((Badge b) => b);

        // Act
        await _badgeService.CheckAndAwardAchievementsAsync("user1");

        // Assert
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.IsAny<Badge>()), Times.AtLeastOnce());
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.Is<Badge>(b => b.BadgeType == "EarlyAdopter")), Times.Once());
    }

    [Fact]
    public async Task CheckAndAwardAchievementsAsync_PowerUserBadge_GrantsBadge()
    {
        // Arrange
        // PowerUser 需要至少10个徽章
        // Start with 10 badges with different types (all for user1)
        var badges = new List<Badge>
        {
            new() { UserId = "user1", BadgeType = "FirstTask" },
            new() { UserId = "user1", BadgeType = "TaskMaster10" },
            new() { UserId = "user1", BadgeType = "TeamBuilder3" },
            new() { UserId = "user1", BadgeType = "SpeedDemon" },
            new() { UserId = "user1", BadgeType = "NightOwl" },
            new() { UserId = "user1", BadgeType = "EarlyAdopter" },
            new() { UserId = "user1", BadgeType = "Badge7" },
            new() { UserId = "user1", BadgeType = "Badge8" },
            new() { UserId = "user1", BadgeType = "Badge9" },
            new() { UserId = "user1", BadgeType = "Badge10" }
        };
        
        var tasks = new List<AgentTask>();

        _badgeRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(badges.AsQueryable()); // Use AsQueryable for proper filtering
        _taskRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(tasks.AsQueryable());
        _userRepositoryMock.Setup(r => r.GetByIdAsync("user1"))
            .ReturnsAsync(new User { Id = "user1", CreatedAt = DateTime.UtcNow, Points = 0 });
        _teamRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(new List<AgentTeam>().AsQueryable());
        
        // Set up to only add PowerUser badge
        _badgeRepositoryMock.Setup(r => r.AddAsync(It.Is<Badge>(b => b.BadgeType == "PowerUser")))
            .Callback<Badge>(b =>
            {
                b.Id = Guid.NewGuid().ToString();
            })
            .ReturnsAsync((Badge b) => b);

        // Act
        await _badgeService.CheckAndAwardAchievementsAsync("user1");

        // Assert
        // With 10 existing badges (none being PowerUser), PowerUser should be awarded
        _badgeRepositoryMock.Verify(r => r.AddAsync(It.Is<Badge>(b => b.BadgeType == "PowerUser")), Times.Once());
    }
}
