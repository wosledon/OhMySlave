using OhMySlave.Core.Entities;

namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 团队模板仓储接口
/// </summary>
public interface ITeamTemplateRepository : IRepository<TeamTemplate>
{
    Task<IEnumerable<TeamTemplate>> GetByCategoryAsync(string category);
    Task<IEnumerable<TeamTemplate>> GetBuiltInAsync();
}
