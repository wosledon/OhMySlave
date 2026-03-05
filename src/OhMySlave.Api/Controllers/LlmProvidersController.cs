using Microsoft.AspNetCore.Mvc;
using OhMySlave.Api.Models;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Api.Controllers;

/// <summary>
/// LLM 提供商管理 API
/// </summary>
[ApiController]
[Route("api/llm-providers")]
public class LlmProvidersController : ControllerBase
{
    private readonly ILlmProviderService _service;

    public LlmProvidersController(ILlmProviderService service)
    {
        _service = service;
    }

    /// <summary>
    /// 获取所有 LLM 提供商
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<LlmProviderResponse>>> GetAll()
    {
        var providers = await _service.GetAllAsync();
        return Ok(providers.Select(LlmProviderResponse.FromEntity));
    }

    /// <summary>
    /// 获取启用的 LLM 提供商
    /// </summary>
    [HttpGet("enabled")]
    public async Task<ActionResult<IEnumerable<LlmProviderResponse>>> GetEnabled()
    {
        var providers = await _service.GetEnabledAsync();
        return Ok(providers.Select(LlmProviderResponse.FromEntity));
    }

    /// <summary>
    /// 获取单个提供商详情
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<LlmProviderResponse>> GetById(string id)
    {
        var provider = await _service.GetByIdAsync(id);
        if (provider == null)
            return NotFound();
        return Ok(LlmProviderResponse.FromEntity(provider));
    }

    /// <summary>
    /// 创建新提供商
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<LlmProviderResponse>> Create([FromBody] CreateLlmProviderRequest request)
    {
        var provider = new LlmProvider
        {
            Name = request.Name,
            ProviderType = request.GetProviderType(),
            ApiKey = request.ApiKey,
            BaseUrl = request.BaseUrl,
            DefaultModel = request.DefaultModel,
            IsEnabled = request.IsEnabled
        };

        var created = await _service.CreateAsync(provider);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, LlmProviderResponse.FromEntity(created));
    }

    /// <summary>
    /// 更新提供商配置
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<LlmProviderResponse>> Update(string id, [FromBody] UpdateLlmProviderRequest request)
    {
        var existing = await _service.GetByIdAsync(id);
        if (existing == null)
            return NotFound();

        existing.Name = request.Name;
        
        // 只在提供了新的 ApiKey 时才更新（空字符串表示不修改）
        if (!string.IsNullOrEmpty(request.ApiKey))
        {
            existing.ApiKey = request.ApiKey;
        }
        
        if (request.BaseUrl != null)
            existing.BaseUrl = request.BaseUrl;
        if (request.DefaultModel != null)
            existing.DefaultModel = request.DefaultModel;
        existing.IsEnabled = request.IsEnabled;

        await _service.UpdateAsync(existing);
        return Ok(LlmProviderResponse.FromEntity(existing));
    }

    /// <summary>
    /// 删除提供商
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }

    /// <summary>
    /// 测试连接
    /// </summary>
    [HttpPost("{id}/test")]
    public async Task<ActionResult<object>> TestConnection(string id)
    {
        var success = await _service.TestConnectionAsync(id);
        return Ok(new { success, message = success ? "连接成功" : "连接失败" });
    }

    /// <summary>
    /// 获取可用模型列表
    /// </summary>
    [HttpGet("{id}/models")]
    public async Task<ActionResult<IEnumerable<string>>> GetModels(string id)
    {
        var models = await _service.GetAvailableModelsAsync(id);
        return Ok(models);
    }
}
