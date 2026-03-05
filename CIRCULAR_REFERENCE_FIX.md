# 循环引用问题修复

## 问题描述

**错误信息**：
```
System.Text.Json.JsonException: A possible object cycle was detected. This can either be due to a cycle or if the object depth is larger than the maximum allowed depth of 32.
Path: $.Team.Agents.Team.Agents.Team.Agents...
```

**根本原因**：
- `AgentTeam` 实体有 `Agents` 导航属性
- `Agent` 实体有 `Team` 导航属性
- 这形成了循环引用：`Team -> Agents -> Team -> Agents...`

### 实体关系

```csharp
public class AgentTeam
{
    public ICollection<Agent> Agents { get; set; }  // ← 导航到 Agent
}

public class Agent
{
    public AgentTeam Team { get; set; }  // ← 导航回 Team
}
```

## 解决方案

### 1. 配置 JSON 序列化选项

在 `src/OhMySlave.Api/Program.cs` 中添加 JSON 序列化配置：

```csharp
builder.Services.AddControllers().AddJsonOptions(options =>
{
  // 配置 JSON 序列化选项，避免循环引用
  options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
  options.JsonSerializerOptions.MaxDepth = 64;
});
```

**配置说明**：
- `ReferenceHandler.IgnoreCycles`：忽略循环引用，遇到循环时跳过
- `MaxDepth = 64`：增加最大深度限制（默认为 32）

### 2. 其他可能的解决方案（备选）

#### 方案 A：使用 DTO（推荐用于生产环境）

创建专门的 DTO 类来避免暴露实体的导航属性：

```csharp
public class TeamDto
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string? Description { get; set; }
    public IEnumerable<AgentDto> Agents { get; set; }
}

public class AgentDto
{
    public string Id { get; set; }
    public string Name { get; set; }
    public string Role { get; set; }
    // 注意：不包含 Team 属性
}
```

#### 方案 B：使用 `[JsonIgnore]` 属性

在实体中使用 `[JsonIgnore]` 属性忽略循环引用：

```csharp
public class Agent
{
    [JsonIgnore]
    public AgentTeam Team { get; set; } = null!;
}
```

但这种方法会完全忽略该属性，可能影响业务逻辑。

#### 方案 C：使用 `Items` 替代导航属性

在 EF Core 中配置导航属性，但在 JSON 序列化时忽略。

## 修改的文件

- `src/OhMySlave.Api/Program.cs` - 添加 JSON 序列化配置

## 验证测试

### 测试场景 1：获取所有团队

```bash
GET /api/teams
```

**预期结果**：
- 返回团队列表
- 每个团队包含_agents_数组
- 没有循环引用错误

### 测试场景 2：获取团队详情

```bash
GET /api/teams/{id}
```

**预期结果**：
- 返回团队详情
- 包含关联的 Agents
- 每个 Agent 不包含 `Team` 属性（或为 null）

### 测试场景 3：AI 生成团队

```bash
POST /api/aigenerate/teams
```

**预期结果**：
- 生成的团队配置可以正常序列化
- 可以成功创建团队和 Agents

## 注意事项

### 当前配置的影响

1. **循环引用**：遇到循环引用时，序列化器会跳过重复的对象
2. **性能**：`IgnoreCycles` 可能会有轻微的性能影响，但通常可以忽略
3. **数据完整性**：确保关键数据不会因为循环引用而被跳过

### 最佳实践

1. **使用 DTO**：在生产环境中，建议使用专门的 DTO 类
2. **明确序列化行为**：使用 `[JsonPropertyName]` 和 `[JsonIgnore]` 明确控制序列化
3. **测试覆盖**：确保所有 API 端点都经过测试

## 后续优化建议

1. **创建 DTO 类**：
   - `TeamSummaryDto` - 团队摘要（不包含 Agents）
   - `TeamDetailDto` - 团队详情（包含 Agents）
   - `AgentDto` - Agent 信息（不包含 Team）

2. **使用 Automapper**：
   - 配置实体到 DTO 的映射
   - 自动处理循环引用

3. **添加版本控制**：
   - 使用不同的 DTO 版本
   - 保持 API 的向后兼容性

## 相关文件

- `src/OhMySlave.Api/Program.cs` - JSON 序列化配置
- `src/OhMySlave.Core/Entities/AgentTeam.cs` - 团队实体
- `src/OhMySlave.Core/Entities/Agent.cs` - Agent 实体
- `src/OhMySlave.Core/Entities/LlmProvider.cs` - LLM 提供商实体
