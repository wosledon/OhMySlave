# AI 生成团队保存流程

## 问题描述
AI 生成团队后，配置只是在前端显示，但没有保存到后端。

## 解决方案

### 1. 修改 `src/OhMySlave.Web/src/pages/Teams.tsx`

#### 添加状态

```typescript
// 存储生成的团队配置
const [generatedTeamConfig, setGeneratedTeamConfig] = useState<GeneratedTeam | null>(null)

// LLM Provider 选择
const [llmProviders, setLlmProviders] = useState<LlmProvider[]>([])
const [selectedProviderId, setSelectedProviderId] = useState<string>('')
```

#### 导入类型和服务

```typescript
import { GeneratedTeam } from '../services/ai'
import { llmProviderService } from '../services/llmProviders'
import type { LlmProvider } from '../types'
```

#### 加载 LLM Provider

```typescript
useEffect(() => {
  const loadLlmProviders = async () => {
    try {
      const providers = await llmProviderService.getEnabled()
      setLlmProviders(providers)
      if (providers.length > 0) {
        setSelectedProviderId(providers[0].id)
      }
    } catch (err) {
      console.error('加载 LLM 提供商失败:', err)
    }
  }
  loadLlmProviders()
}, [])
```

#### 修改 AI 生成处理

```typescript
<AIGenerator
  type="team"
  onGenerated={(data) => {
    // 保存生成的团队配置
    setGeneratedTeamConfig(data as GeneratedTeam)
    
    // 自动填充表单
    setFormData({
      name: data.name,
      description: data.description || '',
      workflowType: data.workflowType === 'sequential' ? 'sequential' : data.workflowType === 'parallel' ? 'parallel' : 'conditional',
      workflowConfig: data.workflowConfig || '',
      status: 'active',
    })
    
    setAiGeneratorOpen(false)
    setCreateDialogOpen(true)
    showSnackbar('团队配置已生成，请检查并提交', 'success')
  }}
/>
```

#### 修改表单提交

```typescript
const handleCreateSubmit = async () => {
  try {
    let teamId = ''
    
    // 如果有生成的团队配置，先创建团队
    if (generatedTeamConfig) {
      const createdTeam = await teamService.create({
        ...formData,
        ownerId: undefined,
        templateId: undefined,
        agents: undefined,
      })
      teamId = createdTeam.id
      
      // 为每个生成的 Agent 创建
      for (const agentConfig of generatedTeamConfig.agents) {
        await teamService.addAgent(teamId, {
          name: agentConfig.name,
          role: agentConfig.role,
          systemPrompt: agentConfig.systemPrompt,
          llmProviderId: selectedProviderId || '',
          modelName: agentConfig.recommendedModel || 'gpt-4o-mini',
          temperature: agentConfig.temperature,
        })
      }
      
      showSnackbar('团队和 Agent 创建成功', 'success')
    } else {
      // 普通创建
      await teamService.create({
        ...formData,
        ownerId: undefined,
        templateId: undefined,
        agents: undefined,
      })
      showSnackbar('团队创建成功', 'success')
    }
    
    setCreateDialogOpen(false)
    setGeneratedTeamConfig(null)
    loadTeams()
  } catch (err) {
    const message = err instanceof Error ? err.message : '创建团队失败'
    showSnackbar(message, 'error')
  }
}
```

## 工作流程

### AI 生成团队流程

```
1. 用户点击 "AI 生成" 按钮
   ↓
2. 打开 AI 生成对话框
   ↓
3. 用户输入描述，点击 "AI 生成"
   ↓
4. 调用后端 API 生成 Agent 配置
   ↓
5. 显示生成的配置预览
   ↓
6. 用户点击 "确认使用"
   ↓
7. 保存生成的配置到状态
   ↓
8. 自动填充创建表单
   ↓
9. 打开创建表单对话框
   ↓
10. 用户检查并提交
   ↓
11. 创建团队
   ↓
12. 为每个生成的 Agent 创建记录
   ↓
13. 刷新团队列表
```

### 数据流程

```typescript
// 1. AI 生成配置
GeneratedTeam {
  name: string
  description: string
  workflowType: 'sequential' | 'parallel' | 'conditional'
  agents: GeneratedAgent[]
  workflowConfig?: string
}

// 2. Agent 配置
GeneratedAgent {
  name: string
  role: string
  systemPrompt: string
  recommendedModel: string
  temperature: number
  tools?: string[]
}

// 3. 创建团队
teamService.create({
  name: data.name,
  description: data.description,
  workflowType: data.workflowType,
  workflowConfig: data.workflowConfig,
})

// 4. 创建 Agent
teamService.addAgent(teamId, {
  name: agent.name,
  role: agent.role,
  systemPrompt: agent.systemPrompt,
  llmProviderId: selectedProviderId,
  modelName: agent.recommendedModel,
  temperature: agent.temperature,
})
```

## 修改的文件

- `src/OhMySlave.Web/src/pages/Teams.tsx` - 团队页面
  - 添加 `generatedTeamConfig` 状态
  - 添加 `llmProviders` 和 `selectedProviderId` 状态
  - 加载 LLM Provider 列表
  - 修改 AI 生成处理逻辑
  - 修改表单提交逻辑

## 测试场景

### 1. AI 生成团队
```
1. 打开 Teams 页面
2. 点击 "AI 生成" 按钮
3. 输入描述："创建一个包含 5 个角色的内容创作团队"
4. 点击 "AI 生成"
5. 检查生成的配置
6. 点击 "确认使用"
7. 验证表单已自动填充
8. 点击 "创建"
9. 验证团队和 Agent 都已创建
```

### 2. 普通创建团队（不使用 AI）
```
1. 点击 "创建团队" 按钮
2. 填写表单
3. 点击 "创建"
4. 验证团队已创建
```

## 注意事项

1. **LLM Provider 选择**：
   - 系统会自动加载可用的 LLM Provider
   - 默认选择第一个可用的 Provider
   - 用户可以在创建 Team 时修改

2. **Agent 创建**：
   - 生成的每个 Agent 都会被创建
   - 使用选择的 LLM Provider
   - 基于 AI 推荐的模型和配置

3. **用户体验**：
   - 生成配置后自动填充表单
   - 用户可以检查和调整配置
   - 提供清晰的成功提示

## 相关文件

- `src/OhMySlave.Web/src/pages/Teams.tsx` - 团队页面
- `src/OhMySlave.Web/src/components/AIGenerator.tsx` - AI 生成组件
- `src/OhMySlave.Web/src/services/ai.ts` - AI 生成服务
- `src/OhMySlave.Web/src/services/teams.ts` - 团队服务
- `src/OhMySlave.Core/Services/AIGenerateService.cs` - 后端 AI 生成服务
