using System.Net.Http.Headers;
using System.Text.Json;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Enums;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// LLM 提供商服务实现
/// </summary>
public class LlmProviderService : ILlmProviderService
{
    private readonly ILlmProviderRepository _repository;
    private readonly HttpClient _httpClient;

    public LlmProviderService(ILlmProviderRepository repository, HttpClient httpClient)
    {
        _repository = repository;
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<LlmProvider>> GetAllAsync()
    {
        return await _repository.GetAllAsync();
    }

    public async Task<IEnumerable<LlmProvider>> GetEnabledAsync()
    {
        return await _repository.GetEnabledAsync();
    }

    public async Task<LlmProvider?> GetByIdAsync(string id)
    {
        return await _repository.GetByIdAsync(id);
    }

    public async Task<LlmProvider> CreateAsync(LlmProvider provider)
    {
        provider.Id = Guid.NewGuid().ToString();
        provider.CreatedAt = DateTime.UtcNow;
        provider.UpdatedAt = DateTime.UtcNow;
        return await _repository.AddAsync(provider);
    }

    public async Task UpdateAsync(LlmProvider provider)
    {
        provider.UpdatedAt = DateTime.UtcNow;
        await _repository.UpdateAsync(provider);
    }

    public async Task DeleteAsync(string id)
    {
        var provider = await _repository.GetByIdAsync(id);
        if (provider != null)
        {
            await _repository.DeleteAsync(provider);
        }
    }

    public async Task<bool> TestConnectionAsync(string id)
    {
        var provider = await _repository.GetByIdAsync(id);
        if (provider == null) return false;
        return await TestConnectionAsync(provider);
    }

    public async Task<bool> TestConnectionAsync(LlmProvider provider)
    {
        try
        {
            // 根据不同提供商类型测试连接
            return provider.ProviderType switch
            {
                LlmProviderType.Ollama => await TestOllamaConnectionAsync(provider),
                LlmProviderType.LMStudio => await TestLMStudioConnectionAsync(provider),
                LlmProviderType.OpenAI => await TestOpenAIConnectionAsync(provider),
                _ => await TestGenericConnectionAsync(provider)
            };
        }
        catch
        {
            return false;
        }
    }

    public async Task<IEnumerable<string>> GetAvailableModelsAsync(string id)
    {
        var provider = await _repository.GetByIdAsync(id);
        if (provider == null) return new List<string>();

        try
        {
            return provider.ProviderType switch
            {
                LlmProviderType.Ollama => await GetOllamaModelsAsync(provider),
                LlmProviderType.LMStudio => await GetLMStudioModelsAsync(provider),
                LlmProviderType.OpenAI => GetOpenAIModels(),
                _ => new List<string>()
            };
        }
        catch
        {
            return new List<string>();
        }
    }

    private async Task<bool> TestOllamaConnectionAsync(LlmProvider provider)
    {
        var response = await _httpClient.GetAsync($"{provider.BaseUrl}/api/tags");
        return response.IsSuccessStatusCode;
    }

    private async Task<bool> TestLMStudioConnectionAsync(LlmProvider provider)
    {
        var response = await _httpClient.GetAsync($"{provider.BaseUrl}/models");
        return response.IsSuccessStatusCode;
    }

    private async Task<bool> TestOpenAIConnectionAsync(LlmProvider provider)
    {
        _httpClient.DefaultRequestHeaders.Authorization = 
            new AuthenticationHeaderValue("Bearer", provider.ApiKey);
        var response = await _httpClient.GetAsync($"{provider.BaseUrl}/models");
        return response.IsSuccessStatusCode;
    }

    private async Task<bool> TestGenericConnectionAsync(LlmProvider provider)
    {
        if (!string.IsNullOrEmpty(provider.ApiKey))
        {
            _httpClient.DefaultRequestHeaders.Authorization = 
                new AuthenticationHeaderValue("Bearer", provider.ApiKey);
        }
        var response = await _httpClient.GetAsync($"{provider.BaseUrl}/models");
        return response.IsSuccessStatusCode;
    }

    private async Task<IEnumerable<string>> GetOllamaModelsAsync(LlmProvider provider)
    {
        var response = await _httpClient.GetStringAsync($"{provider.BaseUrl}/api/tags");
        using var doc = JsonDocument.Parse(response);
        var models = new List<string>();
        foreach (var element in doc.RootElement.GetProperty("models").EnumerateArray())
        {
            models.Add(element.GetProperty("name").GetString()!);
        }
        return models;
    }

    private async Task<IEnumerable<string>> GetLMStudioModelsAsync(LlmProvider provider)
    {
        var response = await _httpClient.GetStringAsync($"{provider.BaseUrl}/models");
        using var doc = JsonDocument.Parse(response);
        var models = new List<string>();
        foreach (var element in doc.RootElement.GetProperty("data").EnumerateArray())
        {
            models.Add(element.GetProperty("id").GetString()!);
        }
        return models;
    }

    private static IEnumerable<string> GetOpenAIModels()
    {
        return new[] { "gpt-4o", "gpt-4o-mini", "gpt-4-turbo", "gpt-3.5-turbo" };
    }
}
