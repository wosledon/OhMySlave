using Microsoft.EntityFrameworkCore;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;
using OhMySlave.Db.Data;

namespace OhMySlave.Db.Repositories;

/// <summary>
/// Agent 团队仓储实现
/// </summary>
public class AgentTeamRepository : Repository<AgentTeam>, IAgentTeamRepository
{
    public AgentTeamRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<AgentTeam?> GetByIdWithAgentsAsync(string id)
    {
        return await _dbSet
            .Include(t => t.Agents)
            .ThenInclude(a => a.LlmProvider)
            .FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task<IEnumerable<AgentTeam>> GetActiveAsync()
    {
        return await _dbSet
            .Where(t => t.Status == TeamStatus.Active)
            .Include(t => t.Agents)
            .ToListAsync();
    }

    public async Task<IEnumerable<AgentTeam>> GetByOwnerAsync(string ownerId)
    {
        return await _dbSet
            .Where(t => t.OwnerId == ownerId)
            .Include(t => t.Agents)
            .ToListAsync();
    }
}
