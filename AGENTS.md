# OhMySlave - AI Agent 协作工具

## 项目概述

OhMySlave 是一个基于 .NET 10 + .NET Aspire 的**本地化多智能体协作工具**，无需云端部署，支持单机运行或 Docker 一键部署，实现 Agent Teams 的高效管理和可视化展示。

### 核心价值

- **离线运行**：完全本地化，数据不外传，保障隐私安全
- **开箱即用**：本地启动或 Docker 一键部署，无需复杂配置
- **自动化协作**：多个 AI Agent 协同工作，完成复杂任务
- **可视化管理**：直观的界面展示 Agent 工作状态和绩效指标
- **趣味化体验**：通过工牌系统、成就系统等增强使用体验
- **多模型支持**：灵活配置多种 LLM 提供商，包括云端和本地模型

### 当前状态

⚠️ **项目处于早期设计阶段** - 目前仅包含设计文档，核心代码尚未实现。

## 技术栈

| 层级 | 技术 |
|------|------|
| 应用框架 | .NET 10 + .NET Aspire |
| 后端 API | .NET 10 Web API (MVC 模式) |
| 前端 | MudBlazor (Server + WASM 混合模式) |
| Agent 框架 | Microsoft Agent Framework + AutoGen |
| 数据库 | SQLite (单文件本地存储) |
| 任务队列 | Hangfire (本地后台任务) |
| 缓存 | MemoryCache |

## 项目结构

```
OhMySlave/
├── DESIGN.md              # 详细设计文档 (中文)
├── OhMySlave.slnx         # .NET Solution 文件 (当前为空)
├── src/                   # 源代码目录 (待创建)
│   ├── OhMySlave.Api/           # Web API 项目
│   ├── OhMySlave.Web/           # MudBlazor 前端
│   ├── OhMySlave.Core/          # 核心业务逻辑
│   ├── OhMySlave.Db/            # 数据库访问层
│   └── OhMySlave.ServiceDefaults/  # .NET Aspire 服务默认配置
├── tests/                 # 测试项目目录 (待创建)
└── AGENTS.md             # 本文件
```

## 构建和运行

### 前置要求

- .NET 10 SDK (预览版)
- Docker (可选，用于容器化部署)

### 构建命令

```bash
# 还原依赖
dotnet restore

# 构建项目
dotnet build -c Release

# 运行项目
dotnet run --project src/OhMySlave.Api/OhMySlave.Api.csproj
```

### Docker 部署

```bash
# 构建镜像
docker build -t ohmyslave:latest .

# 运行容器
docker run -d -p 5000:80 \
  -v ./data:/app/data \
  -v ./config:/app/config \
  --name ohmyslave \
  ohmyslave:latest
```

## 数据库设计

使用 SQLite 单文件数据库，核心表包括：

- **Users** - 用户信息
- **AgentTeams** - Agent 团队配置
- **Agents** - 单个 Agent 定义
- **Tasks** - 任务记录
- **Badges** - 用户徽章/成就
- **Metrics** - 性能指标
- **Logs** - 系统日志
- **LlmProviders** - LLM 提供商配置
- **TeamTemplates** - 团队模板

详细表结构定义见 `DESIGN.md` 第 268-409 行。

## 开发约定

### 代码风格

- 使用 C# 12/13 最新特性
- 优先使用 `record` 类型定义 DTO
- 使用文件作用域命名空间 (File-scoped namespaces)
- 使用顶级语句简化 Program.cs
- 异步方法使用 `Async` 后缀

### 命名规范

- 类/接口：PascalCase (如 `AgentService`, `ITaskRepository`)
- 方法：PascalCase (如 `CreateTeamAsync`)
- 私有字段：camelCase 加 `_` 前缀 (如 `_dbContext`)
- 常量：PascalCase (如 `MaxRetryCount`)
- 配置键：PascalCase (如 `AgentSettings`)

### 项目组织

- 按功能分层组织代码
- 接口定义在 Core 层，实现在 Service/Api 层
- 使用依赖注入管理组件生命周期
- Repository 模式封装数据访问

## 测试策略

### 测试项目规划

```
tests/
├── OhMySlave.UnitTests/       # 单元测试
├── OhMySlave.IntegrationTests/ # 集成测试
└── OhMySlave.E2ETests/        # 端到端测试
```

### 测试框架

- xUnit - 测试框架
- Moq 或 NSubstitute - Mock 框架
- FluentAssertions - 断言库
- Bogus - 测试数据生成

## 配置说明

### appsettings.json

```json
{
  "AppSettings": {
    "AppName": "OhMySlave",
    "Version": "1.0.0",
    "DataPath": "./data",
    "EnableAuth": false,
    "DefaultPort": 5000
  },
  "AgentSettings": {
    "MaxRetries": 3,
    "TimeoutSeconds": 300
  },
  "Database": {
    "ConnectionString": "Data Source=./data/agentteam.db"
  }
}
```

### 环境变量

配置可通过环境变量覆盖，前缀为 `OhMySlave__`：

```bash
set OhMySlave__Database__ConnectionString="Data Source=/custom/path.db"
```

## 安全考虑

### 数据安全

- 所有数据本地存储，不上传云端
- API Key 等敏感配置加密存储
- SQLite 支持数据库加密 (可选)

### 网络安全

- 默认只监听 localhost (`http://localhost:5000`)
- 可选开启局域网访问 (配置 `Host: "0.0.0.0"`)
- 支持 HTTPS/SSL 配置

### 隐私保护

- 默认不收集任何遥测数据
- 支持一键导出/清除所有个人数据

## 开发路线图

### Phase 1 (MVP - 本地基础版) - 进行中

- [x] 项目设计文档
- [ ] 基础架构搭建 (.NET 10 + MudBlazor)
- [ ] SQLite 数据库设计
- [ ] Agent Teams CRUD
- [ ] 基础任务管理
- [ ] 简单指标展示
- [ ] 本地启动脚本
- [ ] Windows 系统托盘集成

### Phase 2 (增强版)

- [ ] 工牌和徽章系统
- [ ] 工作流可视化设计器
- [ ] 实时监控面板
- [ ] 成就系统
- [ ] 配置导出/导入
- [ ] Docker 支持
- [ ] 自动备份功能

### Phase 3 (优化版)

- [ ] 本地 LLM 集成 (Ollama/LM Studio)
- [ ] 离线模式支持
- [ ] 插件系统
- [ ] 模板市场 (本地共享)
- [ ] 多用户模式 (可选)
- [ ] 自动更新功能
- [ ] 性能优化和 AOT 编译

## 参考文档

- `DESIGN.md` - 详细设计文档 (包含架构图、API 设计、数据库 Schema)

## 注意事项

1. 本项目文档使用**中文**编写
2. 当前项目处于早期设计阶段，代码结构需根据实际开发逐步完善
3. 使用 .NET 10 预览版 SDK，需关注版本更新
4. 数据库使用 SQLite，适合单机部署，不适合高并发场景
