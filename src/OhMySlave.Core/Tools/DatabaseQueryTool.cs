using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Tools;

/// <summary>
/// SQLite 数据库查询工具
/// </summary>
public class DatabaseQueryTool : ITool
{
    private readonly string _connectionString;
    private readonly ILogger<DatabaseQueryTool> _logger;

    public string Name => "database_query";
    public string Description => "执行 SQLite 数据库查询，支持 SELECT/INSERT/UPDATE/DELETE 操作。";

    public DatabaseQueryTool(string connectionString, ILogger<DatabaseQueryTool> logger)
    {
        _connectionString = connectionString;
        _logger = logger;
    }

    public async Task<ToolResult> ExecuteAsync(string input, AgentContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            var config = System.Text.Json.JsonSerializer.Deserialize<DbConfig>(input);
            if (config == null || string.IsNullOrEmpty(config.Query))
            {
                return ToolResult.Fail("Invalid input: missing query");
            }

            // 安全检查：限制危险操作
            if (IsDangerousQuery(config.Query))
            {
                return ToolResult.Fail("Dangerous query detected: DROP/TRUNCATE operations are not allowed");
            }

            using var connection = new SqliteConnection(_connectionString);
            await connection.OpenAsync(cancellationToken);

            using var command = connection.CreateCommand();
            command.CommandText = config.Query;
            command.CommandTimeout = config.TimeoutSeconds > 0 ? config.TimeoutSeconds : 30;

            // 添加参数
            if (config.Parameters != null)
            {
                foreach (var param in config.Parameters)
                {
                    command.Parameters.AddWithValue(param.Key, param.Value ?? (object)DBNull.Value);
                }
            }

            var result = config.Query.TrimStart().ToUpper().StartsWith("SELECT")
                ? await ExecuteQueryAsync(command, cancellationToken)
                : await ExecuteNonQueryAsync(command, cancellationToken);

            return ToolResult.Ok(
                System.Text.Json.JsonSerializer.Serialize(result, new System.Text.Json.JsonSerializerOptions { WriteIndented = true }),
                new Dictionary<string, object>
                {
                    ["rows_affected"] = result.RowsAffected,
                    ["row_count"] = result.Rows?.Count ?? 0
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing database query");
            return ToolResult.Fail($"Database query error: {ex.Message}");
        }
    }

    private async Task<QueryResult> ExecuteQueryAsync(SqliteCommand command, CancellationToken cancellationToken)
    {
        var result = new QueryResult();
        
        using var reader = await command.ExecuteReaderAsync(cancellationToken);
        var columns = new List<string>();
        for (int i = 0; i < reader.FieldCount; i++)
        {
            columns.Add(reader.GetName(i));
        }
        result.Columns = columns;

        var rows = new List<List<object?>>();
        while (await reader.ReadAsync(cancellationToken))
        {
            var row = new List<object?>();
            for (int i = 0; i < reader.FieldCount; i++)
            {
                row.Add(reader.IsDBNull(i) ? null : reader.GetValue(i));
            }
            rows.Add(row);
        }
        result.Rows = rows;
        result.RowsAffected = rows.Count;

        return result;
    }

    private async Task<QueryResult> ExecuteNonQueryAsync(SqliteCommand command, CancellationToken cancellationToken)
    {
        var affected = await command.ExecuteNonQueryAsync(cancellationToken);
        return new QueryResult { RowsAffected = affected };
    }

    private bool IsDangerousQuery(string query)
    {
        var upperQuery = query.ToUpper();
        return upperQuery.Contains("DROP ") || 
               upperQuery.Contains("TRUNCATE ") ||
               upperQuery.Contains("DETACH ") ||
               upperQuery.Contains("PRAGMA writable_schema");
    }

    private class DbConfig
    {
        public string Query { get; set; } = string.Empty;
        public Dictionary<string, object?>? Parameters { get; set; }
        public int TimeoutSeconds { get; set; } = 30;
    }

    private class QueryResult
    {
        public List<string> Columns { get; set; } = new();
        public List<List<object?>> Rows { get; set; } = new();
        public int RowsAffected { get; set; }
    }
}
