using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// LLM 提供商仓储接口
/// </summary>
public interface ILlmProviderRepository : IRepository<LlmProvider>
{
    Task<IEnumerable<LlmProvider>> GetEnabledAsync();
    Task<LlmProvider?> GetByTypeAsync(Core.Enums.LlmProviderType providerType);
}
