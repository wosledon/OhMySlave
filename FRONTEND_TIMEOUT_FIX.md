# 前端请求超时修复

## 问题描述
前端请求超时时间太短（30 秒），导致 AI 生成团队等长时间运行的操作出现超时错误。

## 解决方案

### 1. 修改 `src/OhMySlave.Web/src/services/api.ts`

创建了两个不同的 API 实例：

- **`defaultApi`**：30 秒超时，用于普通请求（如获取列表、详情等）
- **`longTimeoutApi`**：5 分钟超时，用于 AI 生成等长时间运行的操作

**默认导出**：`longTimeoutApi`（5 分钟超时），这样所有现有的代码（使用默认导入）都会自动使用长超时

```typescript
// 创建默认的 API 实例（30秒超时，用于普通请求）
const defaultApi = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 30000, // 30 秒超时
})

// 创建长超时的 API 实例（5分钟超时，用于 AI 生成等长时间运行的操作）
const longTimeoutApi = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 300000, // 5 分钟超时
})

// 默认导出 - 使用长超时 API 作为默认导出（向后兼容）
export default longTimeoutApi

// 命名导出
export { defaultApi, longTimeoutApi }
```

### 2. 所有服务使用默认导入

所有服务现在都使用默认导入 `import api from './api'`，因为默认导出是 `longTimeoutApi`（5 分钟超时）：

```typescript
// 任何服务文件现在都可以使用默认导入
import api from './api'

// API 调用会自动使用 5 分钟超时
const response = await api.get<AgentTeam[]>('/teams')
```

### 3. 后端配置

后端已经配置了足够的超时时间：

- **`AgentSettings.TimeoutSeconds`**：300 秒（5 分钟）
- **`OpenAiClient.HttpClient.Timeout`**：5 分钟

## 修改后的超时设置

| 服务 | 超时时间 | 说明 |
|------|---------|------|
| 默认 API 导出 | 5 分钟 | 所有使用默认导入的请求 |
| `defaultApi` 命名导出 | 30 秒 | 可以通过命名导入使用短超时 |

## 修改的文件

- `src/OhMySlave.Web/src/services/api.ts` - API 客户端配置（默认导出改为 `longTimeoutApi`）
- `src/OhMySlave.Web/src/services/teams.ts` - 团队服务（现在使用默认导入）
- `src/OhMySlave.Web/src/services/ai.ts` - AI 生成服务（现在使用默认导入）
- `src/OhMySlave.Web/src/services/tasks.ts` - 任务服务（现在使用默认导入）
- `src/OhMySlave.Web/src/services/llmProviders.ts` - LLM 提供商服务（现在使用默认导入）
- `src/OhMySlave.Web/src/services/metrics.ts` - 指标服务（现在使用默认导入）
- `src/OhMySlave.Web/src/services/badges.ts` - 徽章服务（现在使用默认导入）
- `src/OhMySlave.Web/src/services/templates.ts` - 模板服务（现在使用默认导入）
- `src/OhMySlave.Web/src/services/agentService.ts` - Agent 服务（现在使用默认导入）

## 测试场景

### 1. AI 生成团队（默认导出 - 5 分钟超时）
```
1. 打开 Teams 页面
2. 点击 "AI 生成" 按钮
3. 输入描述："创建一个包含 5 个角色的内容创作团队"
4. 验证请求能在 5 分钟内完成
```

### 2. 普通请求（默认导出 - 5 分钟超时）
```
1. 刷新团队列表
2. 获取团队详情
3. 验证这些操作在 5 分钟内完成
```

## 注意事项

1. **后端需要相应配置**：
   - 确保后端的 `TimeoutSeconds` 设置足够大（至少 300 秒）
   - 确保 LLM 提供商的 API 调用有适当的超时设置

2. **用户体验优化**：
   - 在 AI 生成过程中显示加载进度
   - 提供取消操作的按钮
   - 在生成完成后及时通知用户

3. **资源管理**：
   - 长时间运行的请求会占用服务器资源
   - 建议在生产环境中使用队列系统处理 AI 生成请求
   - 考虑添加请求队列和进度跟踪

## 相关文件

- `src/OhMySlave.Web/src/services/api.ts` - API 客户端配置
- `src/OhMySlave.Web/src/services/teams.ts` - 团队服务
- `src/OhMySlave.Web/src/services/ai.ts` - AI 生成服务
- `src/OhMySlave.Core/Services/AIGenerateService.cs` - 后端 AI 生成服务
- `src/OhMySlave.Core/Services/LlmClientFactory.cs` - LLM 客户端工厂
- `src/OhMySlave.Api/appsettings.json` - 后端配置

## 后续优化建议

1. **添加请求队列**：
   - 使用后台服务处理 AI 生成请求
   - 提供请求进度跟踪
   - 支持请求取消

2. **添加重试机制**：
   - 对于临时失败的请求，自动重试
   - 使用指数回退策略

3. **添加进度提示**：
   - 显示 AI 生成的进度
   - 提供预计完成时间
   - 支持实时更新

4. **资源限制**：
   - 限制同时运行的 AI 生成请求数量
   - 为不同用户设置配额
   - 防止资源滥用
