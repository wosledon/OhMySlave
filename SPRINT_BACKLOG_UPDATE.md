# 超时修复完成 - Sprint Backlog 更新

## 问题描述
前端请求超时时间太短（30 秒），导致 AI 生成团队等长时间运行的操作出现超时错误。

## 修复方案

### API 客户端配置 (`src/OhMySlave.Web/src/services/api.ts`)

创建了两个不同的 API 实例：

| API 实例 | 超时时间 | 用途 |
|---------|---------|------|
| `defaultApi` | 30 秒 | 普通请求（列表、详情、状态等） |
| `longTimeoutApi` | 5 分钟 | AI 生成、任务执行、连接测试等 |

```typescript
// 默认 API（30秒超时）
const defaultApi = axios.create({
  baseURL: API_BASE_URL,
  headers: { 'Content-Type': 'application/json' },
  timeout: 30000,
})

// 长超时 API（5分钟超时）
const longTimeoutApi = axios.create({
  baseURL: API_BASE_URL,
  headers: { 'Content-Type': 'application/json' },
  timeout: 300000, // 5 分钟
})
```

### 已更新的服务

以下服务已更新为使用长超时 API：

| 服务文件 | 超时时间 | 说明 |
|---------|---------|------|
| `ai.ts` | 5 分钟 | AI 生成 Agent/Team 配置 |
| `teams.ts` | 5 分钟 | 团队创建和更新 |
| `tasks.ts` | 5 分钟 | 任务执行和重试 |
| `llmProviders.ts` | 5 分钟 | 连接测试和模型列表 |
| `metrics.ts` | 5 分钟 | 统计计算 |
| `badges.ts` | 5 分钟 | 徽章检查和授予 |
| `templates.ts` | 5 分钟 | 模板操作 |

### 后端配置

后端已经配置了足够的超时时间：

| 配置项 | 值 | 说明 |
|-------|-----|------|
| `AgentSettings.TimeoutSeconds` | 300 | 5 分钟 |
| `OpenAiClient.HttpClient.Timeout` | 5 分钟 | OpenAI 客户端超时 |

## 修改的文件

- `src/OhMySlave.Web/src/services/api.ts` - API 客户端配置
- `src/OhMySlave.Web/src/services/teams.ts` - 团队服务
- `src/OhMySlave.Web/src/services/ai.ts` - AI 生成服务
- `src/OhMySlave.Web/src/services/tasks.ts` - 任务服务
- `src/OhMySlave.Web/src/services/llmProviders.ts` - LLM 提供商服务
- `src/OhMySlave.Web/src/services/metrics.ts` - 指标服务
- `src/OhMySlave.Web/src/services/badges.ts` - 徽章服务
- `src/OhMySlave.Web/src/services/templates.ts` - 模板服务

## 测试场景

### 1. AI 生成团队
```
1. 打开 Teams 页面
2. 点击 "AI 生成" 按钮
3. 输入描述："创建一个包含 5 个角色的内容创作团队"
4. 验证请求能在 5 分钟内完成
```

### 2. 普通请求
```
1. 刷新团队列表
2. 获取团队详情
3. 验证这些操作在 30 秒内完成
```

### 3. 网络超时
```
1. 断开网络连接
2. 验证 30 秒后普通请求超时
3. 验证 5 分钟后 AI 生成请求超时
```

## 后续优化建议

### 1. 添加请求队列
- 使用后台服务处理 AI 生成请求
- 提供请求进度跟踪
- 支持请求取消

### 2. 添加重试机制
- 对于临时失败的请求，自动重试
- 使用指数回退策略

### 3. 添加进度提示
- 显示 AI 生成的进度
- 提供预计完成时间
- 支持实时更新

### 4. 资源限制
- 限制同时运行的 AI 生成请求数量
- 为不同用户设置配额
- 防止资源滥用

## 完成状态

- [x] 修改 API 客户端配置
- [x] 更新 AI 生成服务
- [x] 更新团队服务
- [x] 更新任务服务
- [x] 更新 LLM 提供商服务
- [x] 更新指标服务
- [x] 更新徽章服务
- [x] 更新模板服务
- [x] 创建超时修复文档
- [ ] 添加请求队列（待办）
- [ ] 添加重试机制（待办）
- [ ] 添加进度提示（待办）
- [ ] 资源限制（待办）

## 运行测试

```bash
# 运行前端
cd src/OhMySlave.Web
npm run dev

# 运行后端
cd src/OhMySlave.Api
dotnet run

# 运行测试
cd tests/OhMySlave.ServiceTests
dotnet test
```
