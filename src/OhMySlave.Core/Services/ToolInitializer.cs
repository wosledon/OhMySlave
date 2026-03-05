using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Tools;

namespace OhMySlave.Core.Services;

/// <summary>
/// 工具初始化服务
/// </summary>
public class ToolInitializer : IHostedService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ToolInitializer> _logger;

    public ToolInitializer(
        IServiceProvider serviceProvider,
        ILogger<ToolInitializer> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    public Task StartAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("Initializing tools...");

        using var scope = _serviceProvider.CreateScope();
        var toolRegistry = scope.ServiceProvider.GetRequiredService<IToolRegistry>();

        var toolsToRegister = new List<(string name, Func<ITool> factory)>
        {
            ("CodeExecution", () => scope.ServiceProvider.GetRequiredService<CodeExecutionTool>()),
            ("FileSystem", () => scope.ServiceProvider.GetRequiredService<FileSystemTool>()),
            ("ApiCall", () => scope.ServiceProvider.GetRequiredService<ApiCallTool>()),
            ("WebSearch", () => scope.ServiceProvider.GetRequiredService<WebSearchTool>()),
            ("DatabaseQuery", () => scope.ServiceProvider.GetRequiredService<DatabaseQueryTool>())
        };

        foreach (var (name, factory) in toolsToRegister)
        {
            try
            {
                var tool = factory();
                toolRegistry.Register(tool);
                _logger.LogInformation("Registered tool: {ToolName}", tool.Name);
            }
            catch (Exception ex)
            {
                // ✅ 修复：记录工具注册失败但不中断整个初始化过程
                _logger.LogError(ex, "Failed to register tool: {ToolName}. Continuing with other tools.", name);
            }
        }

        var registeredTools = toolRegistry.ListTools();
        _logger.LogInformation(
            "Tools initialized: {Count} tools registered: {Tools}",
            registeredTools.Count,
            string.Join(", ", registeredTools.Select(t => t.Name)));

        return Task.CompletedTask;
    }

    public Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("ToolInitializer stopping...");
        return Task.CompletedTask;
    }
}
