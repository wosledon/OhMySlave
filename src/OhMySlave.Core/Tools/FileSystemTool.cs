using System.Security;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Tools;

/// <summary>
/// 文件操作工具
/// </summary>
public class FileSystemTool : ITool
{
    private readonly string _basePath;
    private readonly ILogger<FileSystemTool> _logger;

    public string Name => "file_system";
    public string Description => "文件操作工具，支持读取、写入、删除、列表文件等操作。";

    public FileSystemTool(ILogger<FileSystemTool> logger) : this("./data", logger)
    {
    }

    public FileSystemTool(string basePath, ILogger<FileSystemTool> logger)
    {
        _basePath = basePath;
        _logger = logger;
        
        // 确保基础路径存在
        Directory.CreateDirectory(_basePath);
    }

    public async Task<ToolResult> ExecuteAsync(string input, AgentContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var config = System.Text.Json.JsonSerializer.Deserialize<FileConfig>(input);
            if (config == null)
            {
                return ToolResult.Fail("Invalid input format");
            }

            return config.Operation.ToLower() switch
            {
                "read" => await ReadFileAsync(config.Path),
                "write" => await WriteFileAsync(config.Path, config.Content),
                "append" => await AppendFileAsync(config.Path, config.Content),
                "delete" => await DeleteFileAsync(config.Path),
                "list" => await ListFilesAsync(config.Path),
                "exists" => await CheckExistsAsync(config.Path),
                "mkdir" => await CreateDirectoryAsync(config.Path),
                _ => ToolResult.Fail($"Unknown operation: {config.Operation}")
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing file operation");
            return ToolResult.Fail($"File operation error: {ex.Message}");
        }
    }

    private async Task<ToolResult> ReadFileAsync(string path)
    {
        var fullPath = GetSafePath(path);
        if (!File.Exists(fullPath))
        {
            return ToolResult.Fail($"File not found: {path}");
        }

        var content = await File.ReadAllTextAsync(fullPath);
        return ToolResult.Ok(content, new() 
        { 
            ["path"] = path,
            ["size"] = new FileInfo(fullPath).Length,
            ["modified"] = File.GetLastWriteTime(fullPath)
        });
    }

    private async Task<ToolResult> WriteFileAsync(string path, string? content)
    {
        var fullPath = GetSafePath(path);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        await File.WriteAllTextAsync(fullPath, content ?? string.Empty);
        return ToolResult.Ok($"File written: {path}", new() { ["path"] = path });
    }

    private async Task<ToolResult> AppendFileAsync(string path, string? content)
    {
        var fullPath = GetSafePath(path);
        await File.AppendAllTextAsync(fullPath, content ?? string.Empty);
        return ToolResult.Ok($"Content appended to: {path}", new() { ["path"] = path });
    }

    private async Task<ToolResult> DeleteFileAsync(string path)
    {
        var fullPath = GetSafePath(path);
        if (!File.Exists(fullPath))
        {
            return ToolResult.Fail($"File not found: {path}");
        }

        await Task.Run(() => File.Delete(fullPath));
        return ToolResult.Ok($"File deleted: {path}", new() { ["path"] = path });
    }

    private async Task<ToolResult> ListFilesAsync(string path)
    {
        var fullPath = GetSafePath(path);
        if (!Directory.Exists(fullPath))
        {
            return ToolResult.Fail($"Directory not found: {path}");
        }

        var files = await Task.Run(() => Directory.GetFiles(fullPath, "*", SearchOption.AllDirectories));
        var fileList = files.Select(f => new
        {
            name = Path.GetFileName(f),
            path = Path.GetRelativePath(fullPath, f),
            size = new FileInfo(f).Length,
            modified = File.GetLastWriteTime(f)
        }).ToList();

        return ToolResult.Ok(
            System.Text.Json.JsonSerializer.Serialize(fileList, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }),
            new Dictionary<string, object> { ["count"] = fileList.Count });
    }

    private async Task<ToolResult> CheckExistsAsync(string path)
    {
        var fullPath = GetSafePath(path);
        var exists = File.Exists(fullPath) || Directory.Exists(fullPath);
        return ToolResult.Ok(exists.ToString(), new() { ["exists"] = exists, ["path"] = path });
    }

    private async Task<ToolResult> CreateDirectoryAsync(string path)
    {
        var fullPath = GetSafePath(path);
        await Task.Run(() => Directory.CreateDirectory(fullPath));
        return ToolResult.Ok($"Directory created: {path}", new() { ["path"] = path });
    }

    /// <summary>
    /// 获取安全的路径（防止路径遍历攻击）
    /// </summary>
    private string GetSafePath(string path)
    {
        // 如果是绝对路径，检查是否在 basePath 内
        if (Path.IsPathRooted(path))
        {
            var fullPath = Path.GetFullPath(path);
            var baseFullPath = Path.GetFullPath(_basePath);
            
            if (!fullPath.StartsWith(baseFullPath, StringComparison.OrdinalIgnoreCase))
            {
                throw new Exception($"Access denied: Path '{path}' is outside base directory");
            }
            
            return fullPath;
        }
        
        // 相对路径，基于 basePath
        return Path.GetFullPath(Path.Combine(_basePath, path));
    }

    private class FileConfig
    {
        public string Operation { get; set; } = "read";
        public string Path { get; set; } = string.Empty;
        public string? Content { get; set; }
    }
}
