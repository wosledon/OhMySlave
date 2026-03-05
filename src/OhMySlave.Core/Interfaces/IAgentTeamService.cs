using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// Agent 团队服务接口
/// </summary>
public interface IAgentTeamService
{
    Task<IEnumerable<AgentTeam>> GetAllAsync();
    Task<AgentTeam?> GetByIdAsync(string id);
    Task<AgentTeam?> GetByIdWithAgentsAsync(string id);
    Task<IEnumerable<AgentTeam>> GetActiveAsync();
    Task<AgentTeam> CreateAsync(AgentTeam team, IEnumerable<Agent> agents);
    Task UpdateAsync(AgentTeam team);
    Task DeleteAsync(string id);
    Task<AgentTeam> CloneAsync(string id, string newName);
    Task<string> ExportAsync(string id);
    Task<AgentTeam> ImportAsync(string jsonConfig);
    
    /// <summary>
    /// 获取所有 Agent（跨所有团队）
    /// </summary>
    Task<IEnumerable<Agent>> GetAllAgentsAsync();
}
