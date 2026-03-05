# OhMySlave - 本地智能体协作工具

## 项目概述

### 目标
构建一个基于 .NET 10 + .NET Aspire 的**本地化多智能体协作工具**，无需云端部署，支持单机运行或 Docker 一键部署，实现 Agent Teams 的高效管理和可视化展示。

### 核心价值
- **离线运行**：完全本地化，数据不外传，保障隐私安全
- **开箱即用**：本地启动或 Docker 一键部署，无需复杂配置
- **自动化协作**：多个 AI Agent 协同工作，完成复杂任务
- **可视化管理**：直观的界面展示 Agent 工作状态和绩效指标
- **趣味化体验**：通过工牌系统、成就系统等增强使用体验
- **多模型支持**：灵活配置多种 LLM 提供商，包括云端和本地模型

### 技术选型
- **后端框架**：.NET 10 Web API（MVC 模式，非 Minimal API）
- **前端框架**：MudBlazor 混合模式（Server + WASM）
- **应用栈**：.NET Aspire（集成监控、健康检查）
- **Agent框架**：Microsoft Agent Framework + AutoGen
- **数据库**：SQLite（本地单文件）

## 使用场景
- **个人开发者**：本地测试和调试多 Agent 工作流
- **小型团队**：内部部署，共享 Agent Teams 配置
- **企业内网**：私有化部署，处理敏感数据
- **离线环境**：无网络环境下使用预训练的 Agent

## 用户角色

### 单用户模式（默认）
- **本地用户**：拥有全部权限，管理所有 Agent Teams
- **无需认证**：本地工具，启动即用（可选密码保护）

### 多用户模式（可选）
- **管理员**：管理所有 Teams 和系统配置
- **普通用户**：使用分配的 Teams，查看个人工牌和成就

## 核心功能模块

### 1. Agent Teams 管理（动态配置）
- **团队创建**：可视化创建多 Agent 协作团队，保存到数据库
- **角色配置**：为每个 Agent 定义角色、能力和工具
- **工作流设计**：拖拽式设计 Agent 之间的协作流程
- **模板库**：预置常用场景的 Agent Teams 模板（可导出/导入）
- **动态管理**：
  - 添加/编辑/删除 Team（实时生效，无需重启）
  - 为每个 Agent 动态选择 LLM 提供商和模型
  - 启用/禁用 Team 或单个 Agent
- **配置导出**：支持将 Teams 配置导出为 JSON/YAML，便于分享

### 2. 工牌系统
- **数字工牌**：为本地用户生成个性化数字工牌
- **工牌等级**：根据使用频率和贡献度升级工牌
- **徽章系统**：完成特定任务获得成就徽章
- **工牌展示**：在仪表盘展示工牌墙
- **本地存储**：所有工牌数据存储在本地 SQLite/JSON

### 3. 指标展示面板
- **实时监控**：显示各 Agent 的工作状态和负载
- **绩效统计**：任务完成率、响应时间、准确率等
- **资源使用**：CPU、内存、API 调用次数等
- **趋势分析**：历史数据可视化和趋势预测
- **本地日志**：所有指标数据本地存储，支持导出

### 4. 趣味化功能
- **成就系统**：解锁各种成就和奖励
- **排行榜**：本地历史任务排名（可选）
- **虚拟货币**：完成任务获得积分，可兑换奖励
- **互动元素**：Agent 个性化头像、对话气泡等
- **彩蛋功能**：隐藏成就、特殊工牌等

### 5. 任务管理
- **任务提交**：用户提交需要处理的任务
- **任务分配**：智能分配给合适的 Agent Teams
- **进度追踪**：实时查看任务处理进度
- **结果反馈**：查看任务结果和评价
- **任务历史**：本地存储所有任务记录，支持搜索和筛选

### 6. 本地部署管理
- **一键启动**：双击 exe 或运行脚本即可启动
- **Docker 支持**：提供 Dockerfile 和 docker-compose.yml
- **配置向导**：首次启动时的配置引导
- **系统托盘**：Windows 系统托盘图标，快速访问
- **自动更新**：检查新版本并提示更新（可选）

## 系统架构

### 单机架构

```
┌─────────────────────────────────────────┐
│           本地应用 (Local App)           │
│  ┌─────────────┐  ┌──────────────────┐  │
│  │  Blazor     │  │  MudBlazor UI    │  │
│  │  Server     │  │  Components      │  │
│  └─────────────┘  └──────────────────┘  │
└─────────────────────────────────────────┘
┌─────────────────────────────────────────┐
│           应用服务层                     │
│  ┌─────────────┐  ┌──────────────────┐  │
│  │  Agent      │  │  Task &          │  │
│  │  Manager    │  │  Workflow        │  │
│  └─────────────┘  └──────────────────┘  │
└─────────────────────────────────────────┘
┌─────────────────────────────────────────┐
│           Agent 核心层                   │
│  ┌─────────────┐  ┌──────────────────┐  │
│  │  AutoGen    │  │  Agent           │  │
│  │  Framework  │  │  Framework       │  │
│  └─────────────┘  └──────────────────┘  │
└─────────────────────────────────────────┘
┌─────────────────────────────────────────┐
│           本地数据层                     │
│  ┌─────────────┐  ┌──────────────────┐  │
│  │  SQLite     │  │  File System     │  │
│  │  Database   │  │  (JSON/Config)   │  │
│  └─────────────┘  └──────────────────┘  │
└─────────────────────────────────────────┘
```

### Docker 架构

```
┌─────────────────────────────────────────┐
│           Docker 容器                    │
│  ┌─────────────────────────────────────┐ │
│  │  OhMySlave Application              │ │
│  │  ┌─────────┐  ┌─────────────────┐  │ │
│  │  │ Blazor  │  │ Agent Services  │  │ │
│  │  └─────────┘  └─────────────────┘  │ │
│  │  ┌─────────┐  ┌─────────────────┐  │ │
│  │  │ SQLite  │  │ Config Files    │  │ │
│  │  └─────────┘  └─────────────────┘  │ │
│  └─────────────────────────────────────┘ │
│  Volume Mounts:                          │
│  - ./data:/app/data (持久化数据)         │
│  - ./config:/app/config (配置文件)       │
└─────────────────────────────────────────┘
```

### 技术栈
- **应用框架**：.NET Aspire（现代化应用栈，集成监控、健康检查等）
- **前端**：MudBlazor 混合模式（Server + WASM）
  - **Server 模式**：用于管理后台、数据密集型操作
  - **WASM 模式**：用于前端展示、离线功能
  - **共享组件库**：统一的 UI 组件
- **后端**：.NET 10 Web API（MVC 模式）
- **Agent框架**：Microsoft Agent Framework + AutoGen
- **本地数据库**：SQLite（轻量级，单文件）
- **配置存储**：JSON 文件 + appsettings.json
- **本地缓存**：MemoryCache
- **任务队列**：Hangfire（本地后台任务）
- **文件存储**：本地文件系统

## 部署方式

### 方式一：本地直接运行
```bash
# 下载发布包
OhMySlave.exe

# 双击运行或命令行启动
.\OhMySlave.exe

# 访问地址
http://localhost:5000
```

### 方式二：Docker 部署
```bash
# 拉取镜像
docker pull ohmyslave:latest

# 运行容器
docker run -d -p 5000:80 \
  -v ./data:/app/data \
  -v ./config:/app/config \
  --name ohmyslave \
  ohmyslave:latest

# 访问地址
http://localhost:5000
```

### 方式三：源码构建
```bash
# 克隆仓库
git clone https://github.com/your-repo/ohmyslave.git

# 还原依赖
dotnet restore

# 构建
dotnet build -c Release

# 运行
dotnet run --project src/OhMySlave/OhMySlave.csproj
```

## 技术选型详解

### .NET Aspire 应用
- **应用栈**：使用 .NET Aspire 构建现代化应用栈
- **健康检查**：集成 Health Checks，监控应用状态
- **服务发现**：支持本地服务注册和发现
- **配置中心**：集中式配置管理
- **仪表板**：内置 Aspire Dashboard，可视化监控应用
- **依赖注入**：内置 DI 容器
- **配置系统**：appsettings.json + 环境变量
- **Top-level statements**：简化 Program.cs

### .NET 10 Web API（MVC 模式）
- **Controllers**：使用传统 MVC 控制器模式，便于组织和测试
- **路由配置**：支持属性路由和约定路由
- **模型绑定**：自动绑定请求参数到模型
- **过滤器**：统一处理认证、授权、异常等
- **Swagger/OpenAPI**：自动生成 API 文档
- **AOT 编译**：提升启动速度和运行性能（发布时启用）
- **Native AOT**：生成独立可执行文件，无需安装 .NET Runtime
- **System.Text.Json**：高性能 JSON 序列化

### MudBlazor 混合模式
- **Server 模式**：
  - 服务端渲染，减少客户端资源占用
  - SignalR 双向通信，实时更新（任务进度、指标等）
  - 适合数据密集型操作和管理后台
- **WASM 模式**：
  - 客户端渲染，支持离线功能
  - 适合前端展示、静态内容
  - 可独立部署，减轻服务器压力
- **共享组件库**：统一的 UI 组件，减少代码重复
- **响应式设计**：适配桌面和移动设备
- **主题切换**：支持亮色/暗色主题

### 本地数据存储
- **SQLite**：单文件数据库，无需安装数据库服务
- **JSON 配置**：Teams 配置、用户设置等存储为 JSON
- **文件系统**：任务日志、导出文件等存储在本地目录
- **数据备份**：支持一键备份/恢复

### LLM 集成（动态多提供商支持）
- **动态提供商管理**：
  - 通过 UI 添加/编辑/删除 LLM 提供商（实时生效）
  - 支持 OpenAI、Azure OpenAI、Anthropic、Google、Ollama、LM Studio、Custom
  - API Key 加密存储在数据库中
  - 测试连接功能，验证配置是否正确
- **模型动态选择**：
  - 为每个 Agent 独立选择 LLM 提供商和模型
  - 支持不同 Agent 使用不同提供商（如架构师用 GPT-4，本地助手用 Ollama）
  - 模型参数动态调整（Temperature、MaxTokens 等）
- **提供商类型**：
  - **OpenAI**：GPT-3.5、GPT-4 系列模型
  - **Azure OpenAI**：企业级 Azure OpenAI 服务
  - **Anthropic**：Claude 系列模型
  - **Google Gemini**：Gemini 系列模型
  - **Ollama**：本地开源模型（Llama、Mistral 等）
  - **LM Studio**：桌面 LLM 工具集成
  - **Custom**：任意兼容 OpenAI API 的模型

### Microsoft Agent Framework + AutoGen 集成
- **Agent 定义**：使用框架定义各种角色 Agent
- **对话管理**：AutoGen 的 GroupChat 管理多 Agent 对话
- **工具集成**：为 Agent 配置各种工具（API、数据库等）
- **记忆管理**：长期记忆存储在本地 SQLite
- **离线模式**：支持使用本地 LLM（如 Ollama、LM Studio）

## 数据库设计（SQLite）

### 核心表结构

#### 1. Users（用户）
```sql
CREATE TABLE Users (
    Id TEXT PRIMARY KEY,          -- GUID
    Username TEXT NOT NULL,
    Email TEXT,
    AvatarUrl TEXT,
    BadgeLevel INTEGER DEFAULT 1,
    Points INTEGER DEFAULT 0,
    Settings TEXT,                -- JSON 配置
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
```

#### 2. AgentTeams（智能体团队）
```sql
CREATE TABLE AgentTeams (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    Description TEXT,
    OwnerId TEXT,
    TemplateId TEXT,
    WorkflowType TEXT DEFAULT 'Sequential', -- Sequential, Parallel, GroupChat
    WorkflowConfig TEXT,          -- JSON 工作流配置
    Status TEXT DEFAULT 'Active', -- Active, Inactive, Archived
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
```

#### 3. Agents（智能体）
```sql
CREATE TABLE Agents (
    Id TEXT PRIMARY KEY,
    TeamId TEXT NOT NULL,
    Name TEXT NOT NULL,
    Role TEXT NOT NULL,
    SystemPrompt TEXT,
    LlmProviderId TEXT NOT NULL,  -- 关联 LLM 提供商
    ModelName TEXT NOT NULL,      -- 模型名称
    Temperature REAL DEFAULT 0.7,
    MaxTokens INTEGER,
    Tools TEXT,                   -- JSON array
    OrderIndex INTEGER DEFAULT 0,
    IsActive BOOLEAN DEFAULT 1,
    FOREIGN KEY (TeamId) REFERENCES AgentTeams(Id),
    FOREIGN KEY (LlmProviderId) REFERENCES LlmProviders(Id)
);
```

#### 4. Tasks（任务）
```sql
CREATE TABLE Tasks (
    Id TEXT PRIMARY KEY,
    TeamId TEXT NOT NULL,
    UserId TEXT,
    Title TEXT NOT NULL,
    Description TEXT,
    Status TEXT DEFAULT 'Pending', -- Pending, Processing, Completed, Failed
    Priority INTEGER DEFAULT 0,
    Result TEXT,
    Error TEXT,
    StartedAt DATETIME,
    CompletedAt DATETIME,
    Cost REAL DEFAULT 0,
    Metadata TEXT,                 -- JSON
    FOREIGN KEY (TeamId) REFERENCES AgentTeams(Id),
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```

#### 5. Badges（徽章）
```sql
CREATE TABLE Badges (
    Id TEXT PRIMARY KEY,
    UserId TEXT NOT NULL,
    BadgeType TEXT NOT NULL,
    AwardedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    Description TEXT,
    FOREIGN KEY (UserId) REFERENCES Users(Id)
);
```

#### 6. Metrics（指标）
```sql
CREATE TABLE Metrics (
    Id TEXT PRIMARY KEY,
    TeamId TEXT,
    MetricType TEXT NOT NULL,
    Value REAL NOT NULL,
    RecordedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    Metadata TEXT,                 -- JSON
    FOREIGN KEY (TeamId) REFERENCES AgentTeams(Id)
);
```

#### 7. Logs（日志）
```sql
CREATE TABLE Logs (
    Id TEXT PRIMARY KEY,
    TaskId TEXT,
    Level TEXT NOT NULL,           -- Info, Warning, Error
    Message TEXT NOT NULL,
    Timestamp DATETIME DEFAULT CURRENT_TIMESTAMP,
    FOREIGN KEY (TaskId) REFERENCES Tasks(Id)
);
```

#### 8. LlmProviders（LLM 提供商）
```sql
CREATE TABLE LlmProviders (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,           -- 显示名称，如 "OpenAI GPT-4"
    ProviderType TEXT NOT NULL,   -- OpenAI, AzureOpenAI, Anthropic, Google, Ollama, LMStudio, Custom
    ApiKey TEXT,                  -- 加密存储
    BaseUrl TEXT,                 -- API 端点
    DefaultModel TEXT,            -- 默认模型
    IsEnabled BOOLEAN DEFAULT 1,
    Config TEXT,                  -- JSON 扩展配置
    Priority INTEGER DEFAULT 0,   -- 优先级，用于排序
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
```

#### 9. TeamTemplates（团队模板）
```sql
CREATE TABLE TeamTemplates (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    Description TEXT,
    Category TEXT,                -- 分类：开发、写作、分析等
    Icon TEXT,                    -- 图标
    TeamConfig TEXT NOT NULL,     -- JSON 团队配置（包含 agents 定义）
    IsBuiltIn BOOLEAN DEFAULT 0,  -- 是否内置模板
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
```

## 配置文件设计

### appsettings.json（仅保留基础配置）
```json
{
  "AppSettings": {
    "AppName": "OhMySlave",
    "Version": "1.0.0",
    "DataPath": "./data",
    "EnableAuth": false,
    "DefaultPort": 5000,
    "EnableAutoUpdate": true
  },
  "AgentSettings": {
    "MaxRetries": 3,
    "TimeoutSeconds": 300
  },
  "Database": {
    "ConnectionString": "Data Source=./data/agentteam.db"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Information",
      "Microsoft": "Warning"
    }
  }
}
```

> **注意**：LLM 提供商和 Teams 配置已从配置文件迁移到数据库，支持通过 UI 动态管理。

### 内置 LLM 提供商模板
系统首次启动时，会自动在数据库中创建以下默认提供商模板（用户可修改或删除）：

| 提供商类型 | 默认 BaseUrl | 说明 |
|-----------|-------------|------|
| OpenAI | https://api.openai.com/v1 | 需要 API Key |
| AzureOpenAI | - | 需要 Endpoint + API Key + Deployment |
| Anthropic | https://api.anthropic.com | 需要 API Key |
| Google | https://generativelanguage.googleapis.com | 需要 API Key |
| Ollama | http://localhost:11434 | 本地运行，无需 API Key |
| LMStudio | http://localhost:1234/v1 | 本地运行，无需 API Key |
| Custom | - | 任意兼容 OpenAI API 的服务 |

### 内置 Team 模板
系统预置以下团队模板，用户可基于模板快速创建团队：

```json
{
  "templates": [
    {
      "name": "代码审查团队",
      "category": "开发",
      "description": "多 Agent 协作进行代码审查",
      "agents": [
        {
          "name": "架构师",
          "role": "审查代码架构和设计模式",
          "llmProviderType": "OpenAI",
          "model": "gpt-4o"
        },
        {
          "name": "安全专家",
          "role": "检查安全漏洞和最佳实践",
          "llmProviderType": "Anthropic",
          "model": "claude-3-sonnet"
        }
      ],
      "workflow": { "type": "sequential" }
    },
    {
      "name": "写作助手团队",
      "category": "写作",
      "description": "协助内容创作和润色",
      "agents": [
        {
          "name": "创意写手",
          "role": "生成创意内容",
          "llmProviderType": "OpenAI",
          "model": "gpt-4o"
        },
        {
          "name": "编辑",
          "role": "润色和校对",
          "llmProviderType": "OpenAI",
          "model": "gpt-4o-mini"
        }
      ],
      "workflow": { "type": "sequential" }
    }
  ]
}
```

## 本地部署流程

### 首次启动向导
1. **欢迎页面**：介绍工具功能
2. **数据目录选择**：选择数据存储位置（默认 ./data）
3. **LLM 提供商配置**：
   - 系统预置常用提供商模板（OpenAI、Anthropic、Ollama 等）
   - 用户填写 API Key 或本地 LLM 地址
   - 支持测试连接验证配置
4. **创建第一个 Team**：
   - 从模板库选择或从头创建
   - 为 Agent 选择 LLM 提供商
5. **初始设置**：用户名、主题等
6. **完成**：进入主界面

### 系统托盘功能（Windows）
- 📊 快速打开仪表盘
- ⚙️ 打开设置
- 📝 查看最近任务
- 🔌 启动/停止服务
- 🔄 检查更新
- ❌ 退出应用

### 自动备份
- **定时备份**：每天自动备份数据库
- **手动备份**：设置页面一键备份
- **备份位置**：./backups 目录
- **恢复功能**：从备份文件恢复

## 安全考虑（本地化）

### 1. 数据安全
- **本地存储**：所有数据存储在本地，不上传云端
- **数据库加密**：SQLite 支持加密（可选）
- **配置加密**：敏感配置（如 API Key）加密存储
- **文件权限**：限制数据目录访问权限

### 2. 网络安全
- **本地访问**：默认只监听 localhost
- **可选局域网访问**：配置文件中开启
- **HTTPS 支持**：可配置 SSL 证书（本地自签名）
- **CORS 限制**：只允许本地域名

### 3. 隐私保护
- **无遥测**：默认不收集任何使用数据
- **可选统计**：用户可选择是否发送匿名使用统计
- **数据导出**：支持一键导出所有个人数据
- **数据清除**：支持彻底清除所有数据

### 4. 认证（可选）
- **本地密码**：可设置访问密码
- **Windows 集成认证**：Windows 环境下支持
- **API Key 管理**：加密存储第三方 API Key

## API 接口设计（核心）

### LLM 提供商管理 API

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/llm-providers` | 获取所有 LLM 提供商列表 |
| GET | `/api/llm-providers/{id}` | 获取单个提供商详情 |
| POST | `/api/llm-providers` | 创建新提供商 |
| PUT | `/api/llm-providers/{id}` | 更新提供商配置 |
| DELETE | `/api/llm-providers/{id}` | 删除提供商 |
| POST | `/api/llm-providers/{id}/test` | 测试连接 |
| GET | `/api/llm-providers/{id}/models` | 获取可用模型列表 |

**创建提供商请求示例**：
```json
{
  "name": "我的 OpenAI",
  "providerType": "OpenAI",
  "apiKey": "sk-xxx",
  "baseUrl": "https://api.openai.com/v1",
  "defaultModel": "gpt-4o",
  "isEnabled": true
}
```

### Team 管理 API

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/teams` | 获取所有 Teams |
| GET | `/api/teams/{id}` | 获取 Team 详情（包含 Agents） |
| POST | `/api/teams` | 创建 Team |
| PUT | `/api/teams/{id}` | 更新 Team |
| DELETE | `/api/teams/{id}` | 删除 Team |
| POST | `/api/teams/{id}/clone` | 克隆 Team |
| POST | `/api/teams/{id}/export` | 导出 Team 配置 |
| POST | `/api/teams/import` | 导入 Team 配置 |

**创建 Team 请求示例**：
```json
{
  "name": "代码审查团队",
  "description": "多 Agent 协作进行代码审查",
  "workflowType": "Sequential",
  "agents": [
    {
      "name": "架构师",
      "role": "审查代码架构",
      "llmProviderId": "provider-001",
      "modelName": "gpt-4o",
      "temperature": 0.3,
      "tools": ["code_analyzer"]
    },
    {
      "name": "安全专家",
      "role": "检查安全漏洞",
      "llmProviderId": "provider-002",
      "modelName": "claude-3-sonnet",
      "temperature": 0.2
    }
  ]
}
```

### Agent 管理 API

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/teams/{teamId}/agents` | 获取 Team 下所有 Agents |
| POST | `/api/teams/{teamId}/agents` | 为 Team 添加 Agent |
| PUT | `/api/agents/{id}` | 更新 Agent |
| DELETE | `/api/agents/{id}` | 删除 Agent |
| PATCH | `/api/agents/{id}/enable` | 启用 Agent |
| PATCH | `/api/agents/{id}/disable` | 禁用 Agent |

### 模板 API

| 方法 | 路径 | 说明 |
|------|------|------|
| GET | `/api/templates` | 获取所有模板 |
| GET | `/api/templates/{id}` | 获取模板详情 |
| POST | `/api/templates/{id}/create-team` | 基于模板创建 Team |

## 开发路线图

### Phase 1（MVP - 本地基础版）
- [x] 项目设计文档
- [ ] 基础架构搭建（.NET 10 + MudBlazor）
- [ ] SQLite 数据库设计
- [ ] Agent Teams CRUD
- [ ] 基础任务管理
- [ ] 简单指标展示
- [ ] 本地启动脚本
- [ ] Windows 系统托盘集成

### Phase 2（增强版）
- [ ] 工牌和徽章系统
- [ ] 工作流可视化设计器
- [ ] 实时监控面板
- [ ] 成就系统
- [ ] 配置导出/导入
- [ ] Docker 支持
- [ ] 自动备份功能

### Phase 3（优化版）
- [ ] 本地 LLM 集成（Ollama/LM Studio）
- [ ] 离线模式支持
- [ ] 插件系统
- [ ] 模板市场（本地共享）
- [ ] 多用户模式（可选）
- [ ] 自动更新功能
- [ ] 性能优化和 AOT 编译

## 未来扩展

### 1. 跨平台支持
- **Windows**：exe + 系统托盘
- **macOS**：dmg + 菜单栏图标
- **Linux**：deb/rpm 包 + systemd 服务

### 2. 本地 LLM 集成
- **Ollama**：支持本地运行开源模型
- **LM Studio**：集成桌面 LLM 工具
- **llama.cpp**：高性能本地推理

### 3. 插件生态
- **社区插件**：用户可开发和分享插件
- **插件市场**：本地插件管理器
- **自定义工具**：为 Agent 开发自定义工具

---

## 附录：快速开始

### 最小化配置示例

首次启动后，通过 Web UI 配置：

1. **添加 LLM 提供商**：
   - 进入 "设置 > LLM 提供商"
   - 点击 "添加提供商"
   - 选择类型（如 OpenAI），填写 API Key
   - 点击 "测试连接" 验证

2. **创建 Team**：
   - 进入 "Teams 管理"
   - 点击 "新建 Team" 或从模板创建
   - 添加 Agent，选择 LLM 提供商和模型
   - 保存即可使用

3. **导出/导入配置**（可选）：
   - 支持导出 Teams 配置为 JSON/YAML
   - 支持导入配置快速恢复或分享

### 支持的 LLM 提供商

| 提供商 | 模型示例 | 配置方式 | 离线支持 |
|--------|----------|----------|----------|
| OpenAI | gpt-4o, gpt-4-turbo, gpt-3.5-turbo | API Key + BaseUrl | ❌ |
| Azure OpenAI | gpt-4, gpt-35-turbo | Endpoint + API Key + Deployment | ❌ |
| Anthropic | claude-3-sonnet, claude-3-opus | API Key + BaseUrl | ❌ |
| Google Gemini | gemini-1.5-pro, gemini-1.5-flash | API Key + BaseUrl | ❌ |
| Ollama | llama3, mistral, codellama | BaseUrl (http://localhost:11434) | ✅ |
| LM Studio | 任意本地模型 | BaseUrl (http://localhost:1234/v1) | ✅ |
| Custom | 任意兼容 OpenAI API 的模型 | BaseUrl + API Key | 取决于配置 |

### OhMySlave 特色

- 🎯 **本地化部署**：数据完全本地存储，隐私安全
- 🤖 **多 Agent 协作**：多个 AI 协同完成复杂任务
- 🎨 **工牌系统**：个性化数字工牌，等级徽章
- 📊 **实时监控**：可视化展示 Agent 工作状态
- 🔌 **多模型支持**：灵活切换不同 LLM 提供商
- 🚀 **一键启动**：双击 exe 或 Docker 一键部署

### 常见问题

**Q: 需要联网吗？**
A: 首次启动需要联网下载依赖，之后可以离线使用（如果配置了本地 LLM）。

**Q: 数据存储在哪里？**
A: 默认在 `./data` 目录下，包括 SQLite 数据库和配置文件。

**Q: 如何备份数据？**
A: 复制整个 `./data` 目录即可，或使用内置的备份功能。

**Q: 支持哪些 LLM？**
A: 支持 OpenAI、Azure OpenAI、Anthropic Claude、Google Gemini、Ollama、LM Studio 等，可通过配置切换。

**Q: 可以在局域网内使用吗？**
A: 可以，在 `appsettings.json` 中设置 `Host: "0.0.0.0"` 即可。

**Q: 如何配置多个 LLM 提供商？**
A: 在 Web UI 的 "设置 > LLM 提供商" 页面，点击 "添加提供商" 即可动态添加。支持为不同 Agent 配置不同提供商，如架构师用 GPT-4，本地助手用 Ollama。

**Q: 支持本地运行的开源模型吗？**
A: 支持！可以配置 Ollama 或 LM Studio 作为 LLM 提供商，完全离线运行。

**Q: 为什么叫 OhMySlave？**
A: "Slave" 在这里是"助手"、"仆人"的意思，代表 AI 助手团队为用户提供服务，类似"Digital Assistant"的概念。
