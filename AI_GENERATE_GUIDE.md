# AI 自动生成 Agent 和 Team 功能使用说明

## 概述

OhMySlave 现在支持使用 AI 自动生成 Agent 和 Team 配置。通过 LLM 的智能分析，您可以根据简单的描述快速创建专业的 Agent 和 Team 配置，大大提高了配置效率。

## 功能特性

### 1. AI 生成 Agent
根据用户的描述自动生成完整的 Agent 配置，包括：
- Agent 名称和角色
- 系统提示词
- 推荐模型
- 温度参数
- 工具选择

### 2. AI 生成 Team
根据任务需求自动生成多 Agent 协作的 Team 配置，包括：
- Team 名称和描述
- 工作流类型（Sequential/Parallel/Hierarchical）
- 多个专业 Agent 及其配置
- 协作说明

### 3. AI 优化配置
对现有配置进行智能优化：
- 改进系统提示词
- 调整参数设置
- 优化工具选择
- 提供变更说明

### 4. AI 验证配置
验证配置的有效性和质量：
- 检查必填字段
- 评估配置合理性
- 识别潜在问题
- 提供改进建议

## API 端点

### 基础 URL
```
http://localhost:5000/api/aigenerate
```

### 1. 生成 Agent 配置

**端点**: `POST /api/aigenerate/agents`

**请求体**:
```json
{
  "prompt": "我需要一个能够帮助我分析数据并生成报告的 Agent",
  "providerId": "openai-provider-1",
  "model": "gpt-4o",
  "context": "主要用于处理销售数据和客户反馈"
}
```

**响应示例**:
```json
{
  "success": true,
  "data": {
    "name": "数据分析报告助手",
    "role": "数据分析和报告生成专家",
    "systemPrompt": "你是一个专业的数据分析和报告生成助手。你擅长处理销售数据、客户反馈等各类业务数据，并能够生成清晰、专业的分析报告。你的工作包括：1. 数据清洗和预处理 2. 统计分析 3. 可视化建议 4. 报告撰写",
    "recommendedModel": "gpt-4o",
    "temperature": 0.7,
    "maxTokens": 2048,
    "tools": ["database_query", "code_execution", "file_system"],
    "generationNotes": "此 Agent 适合处理结构化数据分析和报告生成任务"
  },
  "usedModel": "gpt-4o",
  "usage": {
    "promptTokens": 150,
    "completionTokens": 280,
    "totalTokens": 430,
    "estimatedCost": 0.0015
  },
  "suggestions": [
    "Temperature 值适中，适合平衡创造性和准确性",
    "配置的工具适合数据分析任务"
  ]
}
```

### 2. 生成 Team 配置

**端点**: `POST /api/aigenerate/teams`

**请求体**:
```json
{
  "prompt": "我需要一个团队来处理客户支持请求，包括接收请求、分析问题、提供解决方案和跟进反馈",
  "providerId": "openai-provider-1",
  "model": "gpt-4o"
}
```

**响应示例**:
```json
{
  "success": true,
  "data": {
    "name": "客户支持团队",
    "description": "专业的客户支持团队，处理客户请求从接收到跟进的全流程",
    "workflowType": "Sequential",
    "agents": [
      {
        "name": "请求接收员",
        "role": "客户请求接收和分类",
        "systemPrompt": "你是客户支持团队的第一联系人。负责接收客户请求，理解问题类型，进行初步分类，并记录关键信息。",
        "recommendedModel": "gpt-4o-mini",
        "temperature": 0.5,
        "tools": ["api_call"]
      },
      {
        "name": "问题分析专家",
        "role": "深入分析客户问题",
        "systemPrompt": "你是问题分析专家。负责深入理解客户问题，查找相关信息，确定问题根源，并提出初步解决方案。",
        "recommendedModel": "gpt-4o",
        "temperature": 0.6,
        "tools": ["database_query", "web_search"]
      },
      {
        "name": "解决方案提供者",
        "role": "提供专业解决方案",
        "systemPrompt": "你是解决方案专家。根据问题分析结果，提供详细、可执行的解决方案，并用客户易懂的语言进行说明。",
        "recommendedModel": "gpt-4o",
        "temperature": 0.7,
        "tools": ["code_execution", "file_system"]
      },
      {
        "name": "跟进协调员",
        "role": "跟进客户反馈和满意度",
        "systemPrompt": "你是客户跟进专员。负责在解决方案提供后跟进客户，收集反馈，确保问题得到满意解决，并记录案例供团队学习。",
        "recommendedModel": "gpt-4o-mini",
        "temperature": 0.6,
        "tools": ["api_call"]
      }
    ],
    "workflowConfigNotes": "采用顺序工作流，每个 Agent 依次处理任务。建议配置消息传递机制确保信息流畅。",
    "generationNotes": "此团队设计考虑了客户支持的完整流程，4 个 Agent 各司其职"
  },
  "usedModel": "gpt-4o",
  "usage": {
    "promptTokens": 200,
    "completionTokens": 850,
    "totalTokens": 1050,
    "estimatedCost": 0.0035
  },
  "suggestions": [
    "多个 Agent 的团队建议添加一个 Manager/Coordinator 角色来协调工作",
    "考虑添加质量检查环节以确保解决方案的准确性"
  ]
}
```

### 3. 优化 Agent 配置

**端点**: `POST /api/aigenerate/agents/optimize`

**请求体**:
```json
{
  "currentConfig": "{\n  \"name\": \"数据助手\",\n  \"role\": \"处理数据\",\n  \"systemPrompt\": \"帮助处理数据\",\n  \"temperature\": 1.5,\n  \"tools\": [\"code_execution\"]\n}",
  "optimizationGoal": "提高专业性和准确性",
  "providerId": "openai-provider-1"
}
```

**响应示例**:
```json
{
  "success": true,
  "optimizedConfig": {
    "name": "数据分析助手",
    "role": "数据处理和分析专家",
    "systemPrompt": "你是一个专业的数据处理和分析助手。你擅长：1. 数据清洗和验证 2. 数据统计分析 3. 数据转换和格式化 4. 生成数据洞察。请始终保持准确性，对不确定的数据明确标注。",
    "recommendedModel": "gpt-4o",
    "temperature": 0.5,
    "maxTokens": 2048,
    "tools": ["code_execution", "database_query"],
    "generationNotes": "优化后的配置"
  },
  "changes": [
    {
      "field": "name",
      "oldValue": "数据助手",
      "newValue": "数据分析助手",
      "reason": "更具体地描述 Agent 职责"
    },
    {
      "field": "role",
      "oldValue": "处理数据",
      "newValue": "数据处理和分析专家",
      "reason": "增强专业性和明确性"
    },
    {
      "field": "systemPrompt",
      "oldValue": "帮助处理数据",
      "newValue": "你是一个专业的数据处理和分析助手...",
      "reason": "详细说明职责和工作范围"
    },
    {
      "field": "temperature",
      "oldValue": "1.5",
      "newValue": "0.5",
      "reason": "降低温度值以提高准确性和一致性"
    },
    {
      "field": "tools",
      "oldValue": "[\"code_execution\"]",
      "newValue": "[\"code_execution\", \"database_query\"]",
      "reason": "添加数据库查询工具以扩展数据处理能力"
    }
  ],
  "usedModel": "gpt-4o",
  "usage": {
    "promptTokens": 180,
    "completionTokens": 320,
    "totalTokens": 500,
    "estimatedCost": 0.0018
  }
}
```

### 4. 优化 Team 配置

**端点**: `POST /api/aigenerate/teams/optimize`

**请求体**:
```json
{
  "currentConfig": "{...Team 配置 JSON...}",
  "optimizationGoal": "提高响应速度并降低成本"
}
```

**响应示例**:
```json
{
  "success": true,
  "optimizedConfig": {...},
  "changes": [...],
  "usedModel": "gpt-4o",
  "usage": {...}
}
```

### 5. 验证 Agent 配置

**端点**: `POST /api/aigenerate/agents/validate`

**请求体**:
```json
{
  "config": "{\n  \"name\": \"测试 Agent\",\n  \"role\": \"测试角色\",\n  \"systemPrompt\": \"你是一个测试助手\",\n  \"temperature\": 0.7,\n  \"tools\": [\"code_execution\"]\n}",
  "providerId": "openai-provider-1"
}
```

**响应示例**:
```json
{
  "isValid": true,
  "score": 75,
  "issues": [
    {
      "severity": "info",
      "field": "systemPrompt",
      "message": "系统提示词较为简单，可以更详细地描述职责",
      "suggestion": "建议添加具体的工作任务和行为准则"
    }
  ],
  "suggestions": [
    "建议添加 maxTokens 限制以防止输出过长",
    "考虑添加更多相关工具以增强能力"
  ]
}
```

### 6. 验证 Team 配置

**端点**: `POST /api/aigenerate/teams/validate`

**请求体**:
```json
{
  "config": "{...Team 配置 JSON...}",
  "providerId": "openai-provider-1"
}
```

**响应示例**:
```json
{
  "isValid": false,
  "score": 40,
  "issues": [
    {
      "severity": "error",
      "field": "agents",
      "message": "Agent 列表为空",
      "suggestion": "至少需要一个 Agent"
    },
    {
      "severity": "warning",
      "field": "workflowType",
      "message": "工作流类型未指定",
      "suggestion": "明确指定 Sequential、Parallel 或 Hierarchical"
    }
  ],
  "suggestions": [
    "添加至少一个 Agent 到团队中",
    "为团队添加清晰的描述说明其用途"
  ]
}
```

## 请求参数说明

### AIGenerateRequest

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| prompt | string | 是 | 用户描述/提示词 |
| providerId | string | 否 | LLM 提供商 ID，不填使用默认 |
| model | string | 否 | 生成使用的模型，不填使用默认 |
| context | string | 否 | 额外的上下文信息 |

### AIOptimizeRequest

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| currentConfig | string | 是 | 当前配置（JSON 字符串） |
| optimizationGoal | string | 否 | 优化目标描述 |
| providerId | string | 否 | LLM 提供商 ID |
| model | string | 否 | 优化使用的模型 |

### AIValidateRequest

| 字段 | 类型 | 必填 | 说明 |
|------|------|------|------|
| config | string | 是 | 待验证配置（JSON 字符串） |
| validateType | string | 否 | 验证类型（Agent/Team） |
| providerId | string | 否 | LLM 提供商 ID |

## 响应字段说明

### AIGenerateResponse<T>

| 字段 | 类型 | 说明 |
|------|------|------|
| success | boolean | 是否成功 |
| data | T | 生成的配置（GeneratedAgent 或 GeneratedTeam） |
| error | string | 错误消息（失败时） |
| usedModel | string | 实际使用的模型 |
| usage | AIUsageInfo | Token 使用信息 |
| suggestions | string[] | 建议列表 |

### AIOptimizeResponse<T>

| 字段 | 类型 | 说明 |
|------|------|------|
| success | boolean | 是否成功 |
| optimizedConfig | T | 优化后的配置 |
| changes | ConfigChange[] | 变更说明列表 |
| error | string | 错误消息（失败时） |
| usedModel | string | 实际使用的模型 |
| usage | AIUsageInfo | Token 使用信息 |

### AIValidateResponse

| 字段 | 类型 | 说明 |
|------|------|------|
| isValid | boolean | 是否有效 |
| score | number | 验证得分（0-100） |
| issues | ValidationIssue[] | 问题列表 |
| suggestions | string[] | 建议列表 |
| error | string | 错误消息（失败时） |

## 使用示例（TypeScript/JavaScript）

```typescript
// 生成 Agent
async function generateAgent(prompt: string) {
  const response = await fetch('http://localhost:5000/api/aigenerate/agents', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      prompt: prompt,
      model: 'gpt-4o'
    })
  });
  
  const result = await response.json();
  if (result.success) {
    console.log('生成的 Agent:', result.data);
    console.log('建议:', result.suggestions);
  } else {
    console.error('生成失败:', result.error);
  }
}

// 生成 Team
async function generateTeam(prompt: string) {
  const response = await fetch('http://localhost:5000/api/aigenerate/teams', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      prompt: prompt,
      model: 'gpt-4o'
    })
  });
  
  const result = await response.json();
  return result;
}

// 优化配置
async function optimizeAgent(config: any) {
  const response = await fetch('http://localhost:5000/api/aigenerate/agents/optimize', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      currentConfig: JSON.stringify(config),
      optimizationGoal: '提高准确性和专业性'
    })
  });
  
  const result = await response.json();
  return result;
}

// 验证配置
async function validateAgent(config: any) {
  const response = await fetch('http://localhost:5000/api/aigenerate/agents/validate', {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify({
      config: JSON.stringify(config)
    })
  });
  
  const result = await response.json();
  console.log(`验证得分：${result.score}/100`);
  console.log('问题:', result.issues);
  console.log('建议:', result.suggestions);
  return result;
}

// 使用示例
generateAgent('我需要一个 Python 代码审查助手')
  .then(agent => {
    if (agent.success) {
      // 使用生成的配置创建 Agent
      createAgent(agent.data);
    }
  });
```

## 最佳实践

### 1. 编写有效的 Prompt

**好的 Prompt 示例**:
```
我需要一个能够帮助我进行市场调研的 Agent。
主要任务包括：
- 收集行业数据和竞品信息
- 分析市场趋势
- 生成调研报告

目标用户是市场部门，需要专业的分析结果。
```

**不好的 Prompt 示例**:
```
帮我做一个调研的 Agent
```

### 2. 合理使用上下文

提供额外的上下文可以帮助 AI 生成更准确的配置：
```json
{
  "prompt": "我需要一个数据分析 Agent",
  "context": "我们是一家电商公司，主要分析销售数据、用户行为和库存数据。数据存储在 PostgreSQL 数据库中。"
}
```

### 3. 验证生成的配置

始终验证 AI 生成的配置：
```typescript
const generated = await generateAgent(prompt);
const validation = await validateAgent(generated.data);

if (validation.score < 70) {
  // 考虑优化或重新生成
  const optimized = await optimizeAgent(generated.data);
}
```

### 4. 选择合适的模型

- 简单任务：使用 `gpt-4o-mini` 或类似的经济型模型
- 复杂配置：使用 `gpt-4o` 或 `claude-3-5-sonnet` 获得更好的生成质量
- 本地测试：使用 Ollama 或 LM Studio

### 5. 注意成本控制

- 监控 Token 使用量
- 对于批量生成，考虑使用较便宜的模型
- 优化请求长度，避免不必要的上下文

## 故障排除

### 常见问题

1. **生成失败，返回错误**
   - 检查 LLM 提供商配置是否正确
   - 确认 API Key 有效
   - 检查网络连接

2. **生成的配置不完整**
   - 尝试提供更详细的 prompt
   - 增加 maxTokens 限制
   - 使用更强大的模型

3. **验证得分低**
   - 仔细阅读问题和建议
   - 手动补充缺失的信息
   - 考虑重新生成或优化

### 日志查看

服务日志包含详细的诊断信息：
```
信息：开始生成 Agent 配置，Prompt: ...
信息：LLM 响应收到，Token 使用：150/280
错误：生成 Agent 配置失败 - System.Net.Http.HttpRequestException: ...
```

## 技术架构

```
┌─────────────────┐     ┌──────────────────┐     ┌─────────────────┐
│  API Controller │────▶│ AIGenerateService│────▶│  LLM Providers  │
│                 │     │                  │     │                 │
│ - 参数验证      │     │ - 提示词构建     │     │ - OpenAI        │
│ - 请求路由      │     │ - 响应解析       │     │ - Anthropic     │
│ - 错误处理      │     │ - 建议生成       │     │ - Ollama        │
└─────────────────┘     └──────────────────┘     └─────────────────┘
         │                       │
         ▼                       ▼
┌─────────────────┐     ┌──────────────────┐
│  数据类型定义   │     │  日志记录        │
│                 │     │                  │
│ - GeneratedAgent│     │ - 操作日志       │
│ - GeneratedTeam │     │ - 错误追踪       │
│ - 请求/响应类型 │     │ - Token 统计     │
└─────────────────┘     └──────────────────┘
```

## 扩展开发

### 添加新的生成模板

修改 `AIGenerateService.cs` 中的提示词构建方法：

```csharp
private static string BuildAgentGenerationSystemPrompt()
{
    return @"你的自定义提示词...";
}
```

### 支持新的 LLM 提供商

在 `LlmClientFactory.cs` 中添加新的提供商支持。

## 版本历史

- **v1.0.0** - 初始版本
  - AI 生成 Agent 配置
  - AI 生成 Team 配置
  - AI 优化配置
  - AI 验证配置

## 相关文件

- `src/OhMySlave.Core/Entities/AIGenerateTypes.cs` - 数据类型定义
- `src/OhMySlave.Core/Interfaces/IAIGenerateService.cs` - 服务接口
- `src/OhMySlave.Core/Services/AIGenerateService.cs` - 服务实现
- `src/OhMySlave.Api/Controllers/AIGenerateController.cs` - API 控制器
