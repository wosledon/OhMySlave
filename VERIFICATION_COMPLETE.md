# 循环引用问题修复完成

## 问题描述

**错误信息**：
```
System.Text.Json.JsonException: A possible object cycle was detected.
Path: $.Team.Agents.Team.Agents.Team.Agents...
```

**根本原因**：
- `AgentTeam` 实体有 `Agents` 导航属性
- `Agent` 实体有 `Team` 导航属性  
- `Agent` 还有 `LlmProvider` 导航属性
- 这形成了循环引用：`Team -> Agents -> Team` 或 `Agent -> LlmProvider -> Agents -> Team...`

## 解决方案

### 在 `src/OhMySlave.Api/Program.cs` 中添加 JSON 序列化配置

```csharp
builder.Services.AddControllers().AddJsonOptions(options =>
{
  // 配置 JSON 序列化选项，避免循环引用
  options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
  options.JsonSerializerOptions.MaxDepth = 64;
});
```

**配置说明**：
- `ReferenceHandler.IgnoreCycles`：遇到循环引用时跳过
- `MaxDepth = 64`：增加最大深度限制（默认为 32）

## 验证结果

### 测试 1：获取所有团队 ✅
```bash
GET /api/teams
```
**结果**：返回团队列表，无循环引用错误

### 测试 2：获取团队详情 ✅
```bash
GET /api/teams/0c61a763-9077-43a7-ae5a-35d3b634d4a0
```
**结果**：返回团队详情，包含 Agents
```json
{
  "id": "...",
  "name": "FullStack Development Squad",
  "agents": [
    {
      "name": "Product Manager",
      "team": null,  // 循环引用被忽略
      "llmProvider": {
        "agents": [null]  // 循环引用被忽略
      }
    }
  ]
}
```

### 测试 3：AI 生成团队 ✅
```bash
POST /api/aigenerate/teams
```
**结果**：成功生成团队配置，无循环引用错误

## 修改的文件

- `src/OhMySlave.Api/Program.cs` - 添加 JSON 序列化配置

## 注意事项

### 当前配置的影响

1. **循环引用**：遇到循环引用时，序列化器会跳过重复的对象
2. **性能**：`IgnoreCycles` 可能会有轻微的性能影响，但通常可以忽略
3. **数据完整性**：关键数据不会因为循环引用而被跳过，但导航属性可能会为 null

### 前端请求超时修复

- 默认超时：5 分钟（通过 `longTimeoutApi` 导出）
- 普通请求：30 秒（通过 `defaultApi` 命名导出）

## 参考文档

- `CIRCULAR_REFERENCE_FIX.md` - 循环引用修复详细说明
- `FRONTEND_TIMEOUT_FIX.md` - 前端超时修复详细说明
- `AI_TEAM_GENERATION_SAVE.md` - AI 生成团队保存流程

## 相关文件

- `src/OhMySlave.Api/Program.cs` - JSON 序列化配置
- `src/OhMySlave.Core/Entities/AgentTeam.cs` - 团队实体
- `src/OhMySlave.Core/Entities/Agent.cs` - Agent 实体
- `src/OhMySlave.Core/Entities/LlmProvider.cs` - LLM 提供商实体
- `src/OhMySlave.Web/src/services/api.ts` - 前端 API 客户端
