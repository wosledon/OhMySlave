# OhMySlave - 本地智能体协作工具

基于 .NET 10 + MudBlazor 的本地化多智能体协作工具，无需云端部署，支持单机运行或 Docker 一键部署。

## 功能特性

- 🤖 **动态 Agent Teams 管理** - 可视化创建和管理多 Agent 协作团队
- 🔌 **动态 LLM 提供商** - 支持 OpenAI、Anthropic、Ollama、LM Studio 等多种 LLM
- 📊 **实时监控面板** - 查看 Agent 工作状态和性能指标
- 🎨 **MudBlazor 界面** - 现代化的响应式 Web UI
- 💾 **SQLite 本地存储** - 数据完全本地存储，保障隐私
- 🐳 **Docker 支持** - 一键容器化部署

## 技术栈

| 层级 | 技术 |
|------|------|
| 应用框架 | .NET Aspire 9.0 |
| 后端 API | .NET 10 Web API |
| 前端 | MudBlazor (Server) |
| 数据库 | SQLite |
| ORM | Entity Framework Core |
| 可观测性 | OpenTelemetry |

## 快速开始

### 使用 .NET Aspire 运行（推荐）

```bash
# 克隆仓库
git clone <repository-url>
cd OhMySlave

# 还原依赖
dotnet restore

# 运行 Aspire AppHost（自动启动 API 和 Web）
dotnet run --project src/OhMySlave.AppHost/OhMySlave.AppHost.csproj --launch-profile "OhMySlave.AppHost"
```

访问地址：
- **Aspire Dashboard**: http://localhost:18888 - 查看所有服务、日志、指标
- **API**: http://localhost:5000
- **Web UI**: http://localhost:5001  
- **API 文档**: http://localhost:5000/scalar

> 注意：首次启动时会显示 Dashboard 登录令牌，请在控制台输出中查找登录链接。

### 单独运行

```bash
# 运行 API
dotnet run --project src/OhMySlave.Api/OhMySlave.Api.csproj

# 运行 Web (新终端)
dotnet run --project src/OhMySlave.Web/OhMySlave.Web.csproj
```

### Docker 部署

```bash
# 构建并运行
docker-compose up -d

# 访问
# API: http://localhost:5000
# Web: http://localhost:5001
```

## 使用指南

### 1. 配置 LLM 提供商

1. 打开 Web UI，进入 "LLM 提供商" 页面
2. 点击 "添加提供商"
3. 选择提供商类型（如 OpenAI、Ollama）
4. 填写 API Key 或 Base URL
5. 点击 "测试连接" 验证配置

### 2. 创建 Agent Team

1. 进入 "Agent Teams" 页面
2. 点击 "新建 Team" 或 "使用模板"
3. 配置 Team 名称和工作流类型
4. 添加 Agents，为每个 Agent 选择 LLM 提供商和模型
5. 保存即可使用

## 项目结构

```
OhMySlave/
├── src/
│   ├── OhMySlave.AppHost/       # .NET Aspire 编排项目
│   ├── OhMySlave.ServiceDefaults/ # Aspire 服务默认值
│   ├── OhMySlave.Core/          # 核心业务逻辑
│   ├── OhMySlave.Db/            # 数据库访问层
│   ├── OhMySlave.Api/           # Web API
│   └── OhMySlave.Web/           # MudBlazor 前端
├── tests/                       # 测试项目
├── DESIGN.md                    # 详细设计文档
├── docker-compose.yml           # Docker 配置
└── README.md                    # 本文件
```

## API 接口

### LLM 提供商管理

- `GET /api/llm-providers` - 获取所有提供商
- `POST /api/llm-providers` - 创建提供商
- `PUT /api/llm-providers/{id}` - 更新提供商
- `DELETE /api/llm-providers/{id}` - 删除提供商
- `POST /api/llm-providers/{id}/test` - 测试连接

### Team 管理

- `GET /api/teams` - 获取所有 Teams
- `POST /api/teams` - 创建 Team
- `GET /api/teams/{id}` - 获取 Team 详情
- `PUT /api/teams/{id}` - 更新 Team
- `DELETE /api/teams/{id}` - 删除 Team
- `POST /api/teams/{id}/clone` - 克隆 Team

## 开发路线图

- [x] 基础架构搭建
- [x] 数据库设计
- [x] LLM 提供商管理
- [x] Agent Teams CRUD
- [ ] 任务管理
- [ ] 工牌系统
- [ ] 实时监控
- [ ] 本地 LLM 集成

## 许可证

MIT
