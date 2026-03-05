using Microsoft.AspNetCore.Mvc;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Api.Controllers;

/// <summary>
/// 模板 API
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class TemplatesController : ControllerBase
{
    private readonly ITeamTemplateService _service;

    public TemplatesController(ITeamTemplateService service)
    {
        _service = service;
    }

    /// <summary>
    /// 获取所有模板
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IEnumerable<TeamTemplate>>> GetAll()
    {
        var templates = await _service.GetAllAsync();
        return Ok(templates);
    }

    /// <summary>
    /// 获取内置模板
    /// </summary>
    [HttpGet("builtin")]
    public async Task<ActionResult<IEnumerable<TeamTemplate>>> GetBuiltIn()
    {
        var templates = await _service.GetBuiltInAsync();
        return Ok(templates);
    }

    /// <summary>
    /// 按分类获取模板
    /// </summary>
    [HttpGet("category/{category}")]
    public async Task<ActionResult<IEnumerable<TeamTemplate>>> GetByCategory(string category)
    {
        var templates = await _service.GetByCategoryAsync(category);
        return Ok(templates);
    }

    /// <summary>
    /// 获取模板详情
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<TeamTemplate>> GetById(string id)
    {
        var template = await _service.GetByIdAsync(id);
        if (template == null)
            return NotFound();
        return Ok(template);
    }
}
