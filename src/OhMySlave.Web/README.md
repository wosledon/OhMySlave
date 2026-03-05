# OhMySlave Web - React Frontend

## 技术栈

- **React 18** - UI 框架
- **Vite 5** - 构建工具
- **Material-UI (MUI) v5** - UI 组件库（Material Design 3）
- **TypeScript 5** - 类型系统
- **React Router 6** - 路由
- **Axios** - HTTP 客户端

## 开发指南

### 1. 安装依赖

```bash
cd src/OhMySlave.Web
npm install
```

### 2. 启动开发服务器

```bash
# 确保 API 项目已在运行
# 启动 React 前端
npm run dev
```

访问 http://localhost:5001

### 3. 构建生产版本

```bash
npm run build
```

构建输出到 `wwwroot` 目录，由 .NET 后端提供静态文件服务。

### 4. 预览生产构建

```bash
npm run preview
```

## 项目结构

```
src/OhMySlave.Web/
├── src/
│   ├── components/     # React 组件
│   │   └── Layout.tsx  # 主布局组件
│   ├── pages/          # 页面组件
│   │   ├── Dashboard.tsx
│   │   ├── Teams.tsx
│   │   ├── Agents.tsx
│   │   ├── Tasks.tsx
│   │   ├── LlmProviders.tsx
│   │   ├── Badges.tsx
│   │   ├── Metrics.tsx
│   │   ├── Monitor.tsx
│   │   └── Settings.tsx
│   ├── services/       # API 服务
│   │   ├── api.ts
│   │   ├── llmProviders.ts
│   │   ├── teams.ts
│   │   └── tasks.ts
│   ├── types/          # TypeScript 类型
│   │   └── index.ts
│   ├── App.tsx         # 根组件
│   ├── main.tsx        # 入口文件
│   └── index.css       # 全局样式
├── public/             # 静态资源
├── index.html          # HTML 模板
├── package.json        # NPM 依赖
├── tsconfig.json       # TypeScript 配置
├── vite.config.ts      # Vite 配置
└── .env                # 环境变量
```

## API 服务

已实现的 API 服务：

- `llmProviderService` - LLM 提供商管理
- `teamService` - Agent Teams 管理
- `taskService` - 任务管理

## 页面路由

| 路由 | 页面 | 说明 |
|------|------|------|
| `/` | Dashboard | 仪表盘 |
| `/teams` | Teams | Agent Teams 管理 |
| `/agents` | Agents | Agent 管理 |
| `/tasks` | Tasks | 任务管理 |
| `/llm-providers` | LlmProviders | LLM 提供商管理 |
| `/badges` | Badges | 徽章中心 |
| `/metrics` | Metrics | 指标统计 |
| `/monitor` | Monitor | 实时监控 |
| `/settings` | Settings | 设置 |

## 与 .NET Aspire 集成

在 .NET Aspire AppHost 中：

```csharp
var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.OhMySlave_Api>("ohmyslave-api");

builder.AddProject<Projects.OhMySlave_Web>("ohmyslave-web")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
```

## 注意事项

1. **开发环境**: 需要先启动 API 项目 (`dotnet run --project src/OhMySlave.Api`)
2. **代理配置**: Vite 已配置 API 代理到 `http://localhost:5000`
3. **生产环境**: 运行 `npm run build` 后由 .NET 后端提供静态文件

---

**更新时间**: 2024 年
**版本**: v1.0.0
