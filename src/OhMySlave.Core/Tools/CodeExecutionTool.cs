using System.Diagnostics;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Tools;

/// <summary>
/// 代码执行工具
/// </summary>
public class CodeExecutionTool : ITool
{
    private readonly ILogger<CodeExecutionTool> _logger;

    public string Name => "code_execution";
    public string Description => "执行代码并返回结果。支持 Python、JavaScript、Shell 等语言。";

    public CodeExecutionTool(ILogger<CodeExecutionTool> logger)
    {
        _logger = logger;
    }

    public async Task<ToolResult> ExecuteAsync(string input, AgentContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            // 解析输入格式：{"language": "python", "code": "print('hello')"}
            var config = System.Text.Json.JsonSerializer.Deserialize<CodeConfig>(input);
            if (config == null || string.IsNullOrEmpty(config.Code))
            {
                return ToolResult.Fail("Invalid input: missing code");
            }

            return config.Language.ToLower() switch
            {
                "python" => await ExecutePythonAsync(config.Code, cancellationToken),
                "python3" => await ExecutePythonAsync(config.Code, cancellationToken),
                "shell" => await ExecuteShellAsync(config.Code, cancellationToken),
                "bash" => await ExecuteShellAsync(config.Code, cancellationToken),
                "cmd" => await ExecuteCmdAsync(config.Code, cancellationToken),
                _ => await ExecuteShellAsync(config.Code, cancellationToken)
            };
        }
        catch (Exception ex)
        {
            return ToolResult.Fail($"Code execution error: {ex.Message}");
        }
    }

    private async Task<ToolResult> ExecutePythonAsync(string code, CancellationToken cancellationToken)
    {
        // 检查是否安装了 Python
        var pythonPath = FindPythonPath();
        if (string.IsNullOrEmpty(pythonPath))
        {
            return ToolResult.Fail("Python not found. Please install Python and add it to PATH.");
        }

        var result = await RunProcessAsync(pythonPath, "-c", code, cancellationToken);
        return result.Success 
            ? ToolResult.Ok(result.Output, new() { ["language"] = "python" })
            : ToolResult.Fail(result.Error);
    }

    private async Task<ToolResult> ExecuteShellAsync(string code, CancellationToken cancellationToken)
    {
        var result = await RunProcessAsync("/bin/bash", "-c", code, cancellationToken);
        return result.Success 
            ? ToolResult.Ok(result.Output, new() { ["language"] = "shell" })
            : ToolResult.Fail(result.Error);
    }

    private async Task<ToolResult> ExecuteCmdAsync(string code, CancellationToken cancellationToken)
    {
        var result = await RunProcessAsync("cmd.exe", "/c", code, cancellationToken);
        return result.Success 
            ? ToolResult.Ok(result.Output, new() { ["language"] = "cmd" })
            : ToolResult.Fail(result.Error);
    }

    private async Task<(bool Success, string Output, string Error)> RunProcessAsync(
        string fileName, string arguments, string code, CancellationToken cancellationToken)
    {
        var tcs = new TaskCompletionSource<(bool, string, string)>();
        
        var startInfo = new ProcessStartInfo
        {
            FileName = fileName,
            Arguments = arguments,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            RedirectStandardInput = true,
            UseShellExecute = false,
            CreateNoWindow = true,
            StandardOutputEncoding = System.Text.Encoding.UTF8,
            StandardErrorEncoding = System.Text.Encoding.UTF8
        };

        using var process = new Process { StartInfo = startInfo };
        
        var output = new System.Text.StringBuilder();
        var error = new System.Text.StringBuilder();

        process.OutputDataReceived += (s, e) =>
        {
            if (e.Data != null) output.AppendLine(e.Data);
        };
        process.ErrorDataReceived += (s, e) =>
        {
            if (e.Data != null) error.AppendLine(e.Data);
        };

        process.EnableRaisingEvents = true;
        process.Exited += async (s, e) =>
        {
            await Task.Delay(100); // 等待输出缓冲
            tcs.SetResult((
                process.ExitCode == 0,
                output.ToString().Trim(),
                error.ToString().Trim()
            ));
        };

        try
        {
            process.Start();
            process.BeginOutputReadLine();
            process.BeginErrorReadLine();
            
            // 写入代码到标准输入
            await process.StandardInput.WriteAsync(code);
            await process.StandardInput.FlushAsync();
            process.StandardInput.Close();

            using (cancellationToken.Register(() =>
            {
                if (!process.HasExited)
                {
                    process.Kill();
                    tcs.TrySetResult((false, "", "Process cancelled"));
                }
            }))
            {
                return await tcs.Task;
            }
        }
        catch (OperationCanceledException)
        {
            return (false, "", "Process cancelled by timeout");
        }
        catch (Exception ex)
        {
            return (false, "", ex.Message);
        }
    }

    private string? FindPythonPath()
    {
        // 尝试常见路径
        var paths = new[]
        {
            "python",
            "python3",
            @"C:\Python39\python.exe",
            @"C:\Python38\python.exe",
            @"C:\Users\" + Environment.UserName + @"\AppData\Local\Programs\Python\Python39\python.exe"
        };

        foreach (var path in paths)
        {
            try
            {
                var testInfo = new ProcessStartInfo
                {
                    FileName = path,
                    Arguments = "--version",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };
                using var test = Process.Start(testInfo);
                if (test != null)
                {
                    test.WaitForExit(1000);
                    if (test.ExitCode == 0) return path;
                }
            }
            catch { }
        }

        return null;
    }

    private class CodeConfig
    {
        public string Language { get; set; } = "shell";
        public string Code { get; set; } = string.Empty;
        public int TimeoutSeconds { get; set; } = 30;
    }
}
