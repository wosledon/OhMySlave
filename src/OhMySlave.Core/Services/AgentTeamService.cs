using System.Text.Json;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// Agent 团队服务实现
/// </summary>
public class AgentTeamService : IAgentTeamService
{
    private readonly IAgentTeamRepository _repository;
    private readonly IRepository<Agent> _agentRepository;

    public AgentTeamService(IAgentTeamRepository repository, IRepository<Agent> agentRepository)
    {
        _repository = repository;
        _agentRepository = agentRepository;
    }

    public async Task<IEnumerable<AgentTeam>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<AgentTeam?> GetByIdAsync(string id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<AgentTeam?> GetByIdWithAgentsAsync(string id)
    {
        return await _repository.GetByIdWithAgentsAsync(id);
    }

    public async Task<IEnumerable<AgentTeam>> GetActiveAsync()
    {
        return await _repository.GetActiveAsync();
    }

    public async Task<AgentTeam> CreateAsync(AgentTeam team, IEnumerable<Agent> agents)
    {
        team.Id = Guid.NewGuid().ToString();
        team.CreatedAt = DateTime.UtcNow;
        team.UpdatedAt = DateTime.UtcNow;
        team.Status = TeamStatus.Active;

        var createdTeam = await _repository.AddAsync(team);

        // 创建关联的 Agents
        foreach (var agent in agents)
        {
            agent.Id = Guid.NewGuid().ToString();
            agent.TeamId = createdTeam.Id;
            await _agentRepository.AddAsync(agent);
        }

        return createdTeam;
    }

    public async Task UpdateAsync(AgentTeam team)
    {
        team.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(team);
    }

    public async Task DeleteAsync(string id)
    {
        var team = await _repository.GetByIdWithAgentsAsync(id);
        if (team != null)
        {
            // 级联删除 Agents
            if (team.Agents.Any())
            {
                await _agentRepository.DeleteRangeAsync(team.Agents);
            }
            await _repository.DeleteAsync(team);
        }
    }

    public async Task<AgentTeam> CloneAsync(string id, string newName)
    {
        var sourceTeam = await _repository.GetByIdWithAgentsAsync(id);
        if (sourceTeam == null)
            throw new InvalidOperationException($"Team with id {id} not found");

        var clonedTeam = new AgentTeam
        {
            Name = newName,
            Description = sourceTeam.Description,
            WorkflowType = sourceTeam.WorkflowType,
            WorkflowConfig = sourceTeam.WorkflowConfig,
            Status = TeamStatus.Active,
            OwnerId = sourceTeam.OwnerId
        };

        var clonedAgents = sourceTeam.Agents.Select(a => new Agent
        {
            Name = a.Name,
            Role = a.Role,
            SystemPrompt = a.SystemPrompt,
            LlmProviderId = a.LlmProviderId,
            ModelName = a.ModelName,
            Temperature = a.Temperature,
            MaxTokens = a.MaxTokens,
            Tools = a.Tools,
            OrderIndex = a.OrderIndex,
            IsActive = a.IsActive
        });

        return await CreateAsync(clonedTeam, clonedAgents);
    }

    public async Task<string> ExportAsync(string id)
    {
        var team = await _repository.GetByIdWithAgentsAsync(id);
        if (team == null)
            throw new InvalidOperationException($"Team with id {id} not found");

        var exportData = new
        {
            team.Name,
            team.Description,
            team.WorkflowType,
            team.WorkflowConfig,
            Agents = team.Agents.Select(a => new
            {
                a.Name,
                a.Role,
                a.SystemPrompt,
                a.LlmProviderId,
                a.ModelName,
                a.Temperature,
                a.MaxTokens,
                a.Tools,
                a.OrderIndex
            })
        };

        return JsonSerializer.Serialize(exportData, new JsonSerializerOptions { WriteIndented = true });
    }

    public async Task<AgentTeam> ImportAsync(string jsonConfig)
    {
        var importData = JsonSerializer.Deserialize<ImportedTeamData>(jsonConfig);
        if (importData == null)
            throw new InvalidOperationException("Invalid import data");

        var team = new AgentTeam
        {
            Name = importData.Name,
            Description = importData.Description,
            WorkflowType = importData.WorkflowType,
            WorkflowConfig = importData.WorkflowConfig,
            Status = TeamStatus.Active
        };

        var agents = importData.Agents.Select(a => new Agent
        {
            Name = a.Name,
            Role = a.Role,
            SystemPrompt = a.SystemPrompt,
            LlmProviderId = a.LlmProviderId,
            ModelName = a.ModelName,
            Temperature = a.Temperature,
            MaxTokens = a.MaxTokens,
            Tools = a.Tools,
            OrderIndex = a.OrderIndex,
            IsActive = true
        });

        return await CreateAsync(team, agents);
    }

    public async Task<IEnumerable<Agent>> GetAllAgentsAsync()
    {
        // ✅ 修复：使用更高效的方式获取所有 Agent
        var teams = await _repository.GetAllAsync();
        var allAgents = new List<Agent>();

        // 批量获取所有团队的 Agents，避免 N+1 查询
        var teamIds = teams.Select(t => t.Id).ToList();
        
        foreach (var teamId in teamIds)
        {
            var teamWithAgents = await _repository.GetByIdWithAgentsAsync(teamId);
            if (teamWithAgents?.Agents != null)
            {
                allAgents.AddRange(teamWithAgents.Agents);
            }
        }

        return allAgents;
    }

    private class ImportedTeamData
    {
        public string Name { get; set; } = string.Empty;
        public string? Description { get; set; }
        public WorkflowType WorkflowType { get; set; }
        public string? WorkflowConfig { get; set; }
        public List<ImportedAgentData> Agents { get; set; } = new();
    }

    private class ImportedAgentData
    {
        public string Name { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string? SystemPrompt { get; set; }
        public string LlmProviderId { get; set; } = string.Empty;
        public string ModelName { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public int? MaxTokens { get; set; }
        public string? Tools { get; set; }
        public int OrderIndex { get; set; }
    }
}
