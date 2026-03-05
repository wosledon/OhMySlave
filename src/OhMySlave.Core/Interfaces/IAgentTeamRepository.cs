using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// Agent 团队仓储接口
/// </summary>
public interface IAgentTeamRepository : IRepository<AgentTeam>
{
    Task<AgentTeam?> GetByIdWithAgentsAsync(string id);
    Task<IEnumerable<AgentTeam>> GetActiveAsync();
    Task<IEnumerable<AgentTeam>> GetByOwnerAsync(string ownerId);
}
