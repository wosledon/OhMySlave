using Microsoft.EntityFrameworkCore;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Services;
using OhMySlave.Core.Tools;
using OhMySlave.Db.Data;
using OhMySlave.Db.Repositories;
using OhMySlave.Db.Services;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add Aspire service defaults
builder.AddServiceDefaults();

// Add services to the container
builder.Services.AddControllers().AddJsonOptions(options =>
{
  // 配置 JSON 序列化选项，避免循环引用
  options.JsonSerializerOptions.ReferenceHandler = System.Text.Json.Serialization.ReferenceHandler.IgnoreCycles;
  options.JsonSerializerOptions.MaxDepth = 64;
});
builder.Services.AddOpenApi();

// Add CORS
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
    {
        policy.AllowAnyOrigin()
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

// Configure database
var dataPath = builder.Configuration.GetValue<string>("AppSettings:DataPath") ?? "./data";
Directory.CreateDirectory(dataPath);
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? $"Data Source={dataPath}/agentteam.db";

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlite(connectionString));

// Register HttpClient
builder.Services.AddHttpClient();

// Register repositories
builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
builder.Services.AddScoped<ILlmProviderRepository, LlmProviderRepository>();
builder.Services.AddScoped<IAgentTeamRepository, AgentTeamRepository>();
builder.Services.AddScoped<ITeamTemplateRepository, TeamTemplateRepository>();

// Register services
builder.Services.AddScoped<ILlmProviderService, LlmProviderService>();
builder.Services.AddScoped<ILlmClientFactory, LlmClientFactory>();
builder.Services.AddScoped<IAgentOrchestratorService, AgentOrchestratorService>();
builder.Services.AddScoped<ITaskService, TaskService>();
builder.Services.AddScoped<IAgentTeamService, AgentTeamService>();
builder.Services.AddScoped<ITeamTemplateService, TeamTemplateService>();
builder.Services.AddScoped<IBadgeService, BadgeService>();
builder.Services.AddScoped<IMetricService, MetricService>();

// 新增服务
builder.Services.AddSingleton<IToolRegistry, ToolRegistry>();
builder.Services.AddSingleton<IMessageBus, InMemoryMessageBus>();
builder.Services.AddScoped<BlackboardManager>();
builder.Services.AddScoped<IMemoryStore, OhMySlave.Db.Services.MemoryStore>();
builder.Services.AddScoped<IReviewWorkflow, ReviewWorkflow>();
builder.Services.AddScoped<IWorkflowEngine, WorkflowEngine>();

// 注册工具
builder.Services.AddSingleton<CodeExecutionTool>();
builder.Services.AddSingleton<FileSystemTool>();
builder.Services.AddSingleton<ApiCallTool>();
builder.Services.AddSingleton<WebSearchTool>();
builder.Services.AddScoped<DatabaseQueryTool>(sp =>
{
    var dataPath = sp.GetRequiredService<IConfiguration>().GetValue<string>("AppSettings:DataPath") ?? "./data";
    var logger = sp.GetRequiredService<ILogger<DatabaseQueryTool>>();
    return new DatabaseQueryTool($"Data Source={dataPath}/agentteam.db", logger);
});

// 语义搜索服务
builder.Services.AddSingleton<IEmbeddingService, LocalEmbeddingService>();
builder.Services.AddSingleton<IVectorIndex, InMemoryVectorIndex>();

// AI 生成服务
builder.Services.AddScoped<IAIGenerateService, AIGenerateService>();

// 初始化工具注册
builder.Services.AddHostedService<ToolInitializer>();

builder.Services.AddScoped<DbInitializer>();

var app = builder.Build();

// Initialize database (skip in Testing environment)
if (!app.Environment.IsEnvironment("Testing"))
{
    using (var scope = app.Services.CreateScope())
    {
        var initializer = scope.ServiceProvider.GetRequiredService<DbInitializer>();
        await initializer.InitializeAsync();
    }
}

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference(options =>
    {
        options.Title = "OhMySlave API";
        options.Theme = ScalarTheme.DeepSpace;
    });
}

app.UseHttpsRedirection();
app.UseCors("AllowAll");
app.UseAuthorization();
app.MapControllers();

// Map default endpoints (health checks, etc.)
app.MapDefaultEndpoints();

app.Run();
