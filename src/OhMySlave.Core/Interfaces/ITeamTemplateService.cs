using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 团队模板服务接口
/// </summary>
public interface ITeamTemplateService
{
    Task<IEnumerable<TeamTemplate>> GetAllAsync();
    Task<TeamTemplate?> GetByIdAsync(string id);
    Task<IEnumerable<TeamTemplate>> GetByCategoryAsync(string category);
    Task<IEnumerable<TeamTemplate>> GetBuiltInAsync();
    Task<AgentTeam> CreateTeamFromTemplateAsync(string templateId, string teamName, string? ownerId = null);
    Task InitializeBuiltInTemplatesAsync();
}
