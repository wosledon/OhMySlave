using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// LLM 提供商服务接口
/// </summary>
public interface ILlmProviderService
{
    Task<IEnumerable<LlmProvider>> GetAllAsync();
    Task<IEnumerable<LlmProvider>> GetEnabledAsync();
    Task<LlmProvider?> GetByIdAsync(string id);
    Task<LlmProvider> CreateAsync(LlmProvider provider);
    Task UpdateAsync(LlmProvider provider);
    Task DeleteAsync(string id);
    Task<bool> TestConnectionAsync(string id);
    Task<bool> TestConnectionAsync(LlmProvider provider);
    Task<IEnumerable<string>> GetAvailableModelsAsync(string id);
}
