using Microsoft.EntityFrameworkCore;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;
using OhMySlave.Db.Data;

namespace OhMySlave.Db.Repositories;

/// <summary>
/// LLM 提供商仓储实现
/// </summary>
public class LlmProviderRepository : Repository<LlmProvider>, ILlmProviderRepository
{
    public LlmProviderRepository(AppDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<LlmProvider>> GetEnabledAsync()
    {
        return await _dbSet
            .Where(p => p.IsEnabled)
            .OrderBy(p => p.Priority)
            .ToListAsync();
    }

    public async Task<LlmProvider?> GetByTypeAsync(LlmProviderType providerType)
    {
        return await _dbSet
            .FirstOrDefaultAsync(p => p.ProviderType == providerType && p.IsEnabled);
    }
}
