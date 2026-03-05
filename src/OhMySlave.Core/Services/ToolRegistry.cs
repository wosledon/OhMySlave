using Microsoft.Extensions.Logging;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 工具注册表实现
/// </summary>
public class ToolRegistry : IToolRegistry
{
    private readonly Dictionary<string, ITool> _tools = new(StringComparer.OrdinalIgnoreCase);
    private readonly ILogger<ToolRegistry> _logger;

    public ToolRegistry(ILogger<ToolRegistry> logger)
    {
        _logger = logger;
    }

    public void Register(ITool tool)
    {
        _tools[tool.Name] = tool;
        _logger.LogInformation("Registered tool: {ToolName}", tool.Name);
    }

    public ITool? GetTool(string name)
    {
        return _tools.GetValueOrDefault(name);
    }

    public List<ITool> ListTools()
    {
        return _tools.Values.ToList();
    }

    public async Task<ToolResult> ExecuteToolAsync(string name, string input, AgentContext context, CancellationToken cancellationToken = default)
    {
        if (!_tools.TryGetValue(name, out var tool))
        {
            return ToolResult.Fail($"Tool '{name}' not found");
        }

        try
        {
            _logger.LogInformation("Executing tool {ToolName} with input: {Input}", name, input);
            var result = await tool.ExecuteAsync(input, context, cancellationToken);
            
            if (result.Success)
            {
                _logger.LogInformation("Tool {ToolName} executed successfully", name);
            }
            else
            {
                _logger.LogWarning("Tool {ToolName} failed: {Error}", name, result.Error);
            }
            
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing tool {ToolName}", name);
            return ToolResult.Fail($"Error executing tool: {ex.Message}");
        }
    }
}
