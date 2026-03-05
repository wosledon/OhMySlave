using Microsoft.EntityFrameworkCore;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;
using OhMySlave.Db.Data;

namespace OhMySlave.Db.Repositories;

/// <summary>
/// 团队模板仓储实现
/// </summary>
public class TeamTemplateRepository : Repository<TeamTemplate>, ITeamTemplateRepository
{
    public TeamTemplateRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<TeamTemplate>> GetByCategoryAsync(string category)
    {
        return await _dbSet
            .Where(t => t.Category == category)
            .ToListAsync();
    }

    public async Task<IEnumerable<TeamTemplate>> GetBuiltInAsync()
    {
        return await _dbSet
            .Where(t => t.IsBuiltIn)
            .ToListAsync();
    }
}
