using Aspire.Hosting;

var builder = DistributedApplication.CreateBuilder(args);

// Add API service
var apiService = builder.AddProject<Projects.OhMySlave_Api>("ohmyslave-api")
    .WithExternalHttpEndpoints();

// React 前端在开发时使用 npm run dev 独立运行
// 生产环境构建后由 API 项目提供静态文件服务

builder.Build().Run();
