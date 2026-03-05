using FluentAssertions;
using Moq;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Services;

namespace OhMySlave.ServiceTests;

public class TeamTemplateServiceTests
{
    private readonly Mock<ITeamTemplateRepository> _templateRepositoryMock;
    private readonly Mock<IAgentTeamService> _teamServiceMock;
    private readonly TeamTemplateService _teamTemplateService;

    public TeamTemplateServiceTests()
    {
        _templateRepositoryMock = new Mock<ITeamTemplateRepository>();
        _teamServiceMock = new Mock<IAgentTeamService>();
        _teamTemplateService = new TeamTemplateService(_templateRepositoryMock.Object, _teamServiceMock.Object);
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllTemplates()
    {
        // Arrange
        var templates = new List<TeamTemplate>
        {
            new() { Id = "1", Name = "Template1" },
            new() { Id = "2", Name = "Template2" }
        };

        _templateRepositoryMock.Setup(r => r.GetAllAsync())
            .ReturnsAsync(templates);

        // Act
        var result = await _teamTemplateService.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(t => t.Id == "1");
        result.Should().Contain(t => t.Id == "2");
    }

    [Fact]
    public async Task GetByIdAsync_WithExistingId_ReturnsTemplate()
    {
        // Arrange
        var template = new TeamTemplate { Id = "1", Name = "Template1" };
        _templateRepositoryMock.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(template);

        // Act
        var result = await _teamTemplateService.GetByIdAsync("1");

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be("1");
        result!.Name.Should().Be("Template1");
    }

    [Fact]
    public async Task GetByIdAsync_WithNonExistingId_ReturnsNull()
    {
        // Arrange
        _templateRepositoryMock.Setup(r => r.GetByIdAsync("non-existing"))
            .ReturnsAsync((TeamTemplate?)null);

        // Act
        var result = await _teamTemplateService.GetByIdAsync("non-existing");

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetByCategoryAsync_ReturnsTemplatesByCategory()
    {
        // Arrange
        var templates = new List<TeamTemplate>
        {
            new() { Id = "1", Name = "Template1", Category = "Development" },
            new() { Id = "2", Name = "Template2", Category = "Writing" },
            new() { Id = "3", Name = "Template3", Category = "Development" }
        };

        _templateRepositoryMock.Setup(r => r.GetByCategoryAsync("Development"))
            .ReturnsAsync(templates.Where(t => t.Category == "Development"));

        // Act
        var result = await _teamTemplateService.GetByCategoryAsync("Development");

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(t => t.Category == "Development");
    }

    [Fact]
    public async Task GetBuiltInAsync_ReturnsBuiltInTemplates()
    {
        // Arrange
        var templates = new List<TeamTemplate>
        {
            new() { Id = "1", Name = "BuiltIn1", IsBuiltIn = true },
            new() { Id = "2", Name = "BuiltIn2", IsBuiltIn = true },
            new() { Id = "3", Name = "Custom", IsBuiltIn = false }
        };

        _templateRepositoryMock.Setup(r => r.GetBuiltInAsync())
            .ReturnsAsync(templates.Where(t => t.IsBuiltIn));

        // Act
        var result = await _teamTemplateService.GetBuiltInAsync();

        // Assert
        result.Should().HaveCount(2);
        result.Should().OnlyContain(t => t.IsBuiltIn);
    }

    [Fact]
    public async Task CreateTeamFromTemplateAsync_WithExistingTemplate_CreatesTeam()
    {
        // Arrange
        var template = new TeamTemplate
        {
            Id = "1",
            Name = "Template1",
            Description = "Template Description",
            TeamConfig = """{"workflow":{"type":"Sequential"},"agents":[{"name":"Agent1","role":"Role1","systemPrompt":"Prompt1","model":"model1","temperature":0.7,"maxTokens":2048}]}"""
        };

        _templateRepositoryMock.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(template);

        AgentTeam? capturedTeam = null;
        _teamServiceMock.Setup(s => s.CreateAsync(It.IsAny<AgentTeam>(), It.IsAny<IEnumerable<Agent>>()))
            .Returns((AgentTeam team, IEnumerable<Agent> agents) =>
            {
                capturedTeam = team;
                return Task.FromResult(team);
            });

        // Act
        var result = await _teamTemplateService.CreateTeamFromTemplateAsync("1", "New Team");

        // Assert
        result.Should().NotBeNull();
        result!.Name.Should().Be("New Team");
        result!.Description.Should().Be("Template Description");
        result!.TemplateId.Should().Be("1");
        capturedTeam.Should().NotBeNull();
        capturedTeam!.TemplateId.Should().Be("1");
    }

    [Fact]
    public async Task CreateTeamFromTemplateAsync_WithNonExistingTemplate_ThrowsInvalidOperationException()
    {
        // Arrange
        _templateRepositoryMock.Setup(r => r.GetByIdAsync("non-existing"))
            .ReturnsAsync((TeamTemplate?)null);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _teamTemplateService.CreateTeamFromTemplateAsync("non-existing", "New Team"));
    }

    [Fact]
    public async Task CreateTeamFromTemplateAsync_WithInvalidConfig_ThrowsInvalidOperationException()
    {
        // Arrange
        var template = new TeamTemplate
        {
            Id = "1",
            TeamConfig = "invalid json"
        };

        _templateRepositoryMock.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(template);

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _teamTemplateService.CreateTeamFromTemplateAsync("1", "New Team"));
    }

    [Fact]
    public async Task CreateTeamFromTemplateAsync_CreatesAgentsFromTemplate()
    {
        // Arrange
        var template = new TeamTemplate
        {
            Id = "1",
            TeamConfig = """{"workflow":{"type":"Sequential"},"agents":[{"name":"Agent1","role":"Role1","systemPrompt":"Prompt1","model":"model1","temperature":0.7,"maxTokens":2048},{"name":"Agent2","role":"Role2","systemPrompt":"Prompt2"}]}"""
        };

        _templateRepositoryMock.Setup(r => r.GetByIdAsync("1"))
            .ReturnsAsync(template);

        _teamServiceMock.Setup(s => s.CreateAsync(It.IsAny<AgentTeam>(), It.IsAny<IEnumerable<Agent>>()))
            .ReturnsAsync(new AgentTeam());

        // Act
        await _teamTemplateService.CreateTeamFromTemplateAsync("1", "New Team");

        // Assert
        _teamServiceMock.Verify(s => s.CreateAsync(
            It.IsAny<AgentTeam>(),
            It.IsAny<IEnumerable<Agent>>()), Times.Once);
    }

    [Fact]
    public async Task InitializeBuiltInTemplatesAsync_WithNoExistingTemplates_AddsTemplates()
    {
        // Arrange
        _templateRepositoryMock.Setup(r => r.GetBuiltInAsync())
            .ReturnsAsync(new List<TeamTemplate>());
        _templateRepositoryMock.Setup(r => r.AddAsync(It.IsAny<TeamTemplate>()));

        // Act
        await _teamTemplateService.InitializeBuiltInTemplatesAsync();

        // Assert
        _templateRepositoryMock.Verify(r => r.AddAsync(It.IsAny<TeamTemplate>()), Times.AtLeast(3));
    }

    [Fact]
    public async Task InitializeBuiltInTemplatesAsync_WithExistingTemplates_DoesNotAdd()
    {
        // Arrange
        _templateRepositoryMock.Setup(r => r.GetBuiltInAsync())
            .ReturnsAsync(new List<TeamTemplate> { new() { Id = "1", IsBuiltIn = true } });
        _templateRepositoryMock.Setup(r => r.AddAsync(It.IsAny<TeamTemplate>()));

        // Act
        await _teamTemplateService.InitializeBuiltInTemplatesAsync();

        // Assert
        _templateRepositoryMock.Verify(r => r.AddAsync(It.IsAny<TeamTemplate>()), Times.Never);
    }
}
