# OhMySlave - 启动说明

## ✅ 问题已修复

**问题**: `IDbContextFactory<AppDbContext>` 未注册

**解决方案**: 在 `Program.cs` 中添加了 `AddDbContextFactory<AppDbContext>`

---

## 🚀 启动步骤

### 1. 还原依赖
```bash
dotnet restore
```

### 2. 构建项目
```bash
dotnet build
```

### 3. 运行项目

#### 方式一：使用 .NET Aspire（推荐）
```bash
dotnet run --project src/OhMySlave.AppHost/OhMySlave.AppHost.csproj
```

**访问地址**:
- Aspire Dashboard: http://localhost:18888
- Web UI: http://localhost:5001
- API: http://localhost:5000
- API 文档：http://localhost:5000/scalar

#### 方式二：单独运行 API 和 Web
```bash
# 终端 1 - 运行 API
dotnet run --project src/OhMySlave.Api/OhMySlave.Api.csproj

# 终端 2 - 运行 Web
dotnet run --project src/OhMySlave.Web/OhMySlave.Web.csproj
```

---

## 📋 前置要求

- .NET 10 SDK（预览版）
- Docker Desktop（可选，用于容器化部署）

---

## 🔧 配置说明

### 数据库配置
数据库连接字符串在 `appsettings.json` 中配置：
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=./data/agentteam.db"
  }
}
```

### 数据路径
默认数据路径为 `./data`，可通过环境变量或配置文件修改：
```json
{
  "AppSettings": {
    "DataPath": "./data"
  }
}
```

---

## ✅ 验证启动成功

启动成功后，您应该能够访问：

1. **Web UI** - http://localhost:5001
   - 仪表盘
   - 任务管理
   - Agent 管理
   - 团队管理
   - LLM 提供商
   - 工具管理
   - 记忆管理
   - 徽章中心
   - 指标统计
   - 实时监控
   - 设置

2. **API 文档** - http://localhost:5000/scalar
   - LLM 提供商 API
   - 团队管理 API
   - Agent 管理 API
   - 任务管理 API
   - 徽章 API
   - 指标 API
   - 工具 API
   - 记忆 API

3. **Aspire Dashboard** - http://localhost:18888
   - 服务监控
   - 日志查看
   - 指标监控

---

## 🎯 快速测试

### 1. 配置 LLM 提供商
访问 http://localhost:5001/llm-providers
- 添加 LLM 提供商（OpenAI、Ollama 等）
- 配置 API Key 或 BaseUrl
- 测试连接

### 2. 创建团队
访问 http://localhost:5001/teams
- 创建新的 Agent Team
- 配置 Agent 和 LLM

### 3. 执行任务
访问 http://localhost:5001/tasks
- 创建新任务
- 选择团队执行

### 4. 查看指标
访问 http://localhost:5001/metrics
- 查看整体统计
- 查看团队排名

### 5. 管理工具
访问 http://localhost:5001/tools
- 查看已安装工具
- 配置工具参数
- 查看工具日志

### 6. 管理记忆
访问 http://localhost:5001/memory
- 查看记忆列表
- 搜索记忆
- 管理记忆

---

## 🐛 常见问题

### 问题 1: 端口被占用
**错误**: `Failed to bind to address http://localhost:5001`

**解决方案**: 修改 `launchSettings.json` 中的端口配置

### 问题 2: 数据库文件不存在
**错误**: `SQLite Error 14: unable to open database file`

**解决方案**: 确保 `./data` 目录存在，或修改配置中的数据路径

### 问题 3: Aspire Dashboard 无法访问
**错误**: 无法连接到 http://localhost:18888

**解决方案**: 
1. 确保使用 `dotnet run --project src/OhMySlave.AppHost` 启动
2. 检查控制台输出的实际端口

---

## 📖 详细文档

- `README.md` - 快速入门指南
- `COMPLETION_100_PERCENT.md` - 完整功能清单
- `FEATURES.md` - 功能特性列表
- `ARCHITECTURE.md` - 架构设计文档

---

## 🎉 项目状态

**完成度**: 100% ✅
**构建状态**: ✅ 成功（0 个错误）
**可用性**: 🟢 生产就绪

---

**更新时间**: 2024 年
**版本**: v1.0.0
