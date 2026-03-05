# OhMySlave - 多 Agent 协作系统架构设计

## 系统概述

基于博客概念的多 Agent 协作系统，实现"AI 数字公司"理念，让多个专业 Agent 协同完成复杂任务。

## 核心架构

```
┌─────────────────────────────────────────────────────────┐
│                    用户请求                              │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│              Orchestrator (协调者)                       │
│   • 任务分解  • 工作流管理  • Agent 调度  • 状态管理      │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────┬─────────────┬─────────────┬─────────────┐
│ ProductMgr  │ Architect   │ Coder       │ Reviewer    │
│    Agent    │   Agent     │   Agent     │   Agent     │
└─────────────┴─────────────┴─────────────┴─────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│         通信机制 (消息传递 / 共享黑板)                    │
│         工具与知识库 (API、代码执行、搜索等)               │
└─────────────────────────────────────────────────────────┘
```

## 未实现功能设计

### 1. 工具系统 (Tool System)

#### 工具接口设计
```csharp
public interface ITool
{
    string Name { get; }
    string Description { get; }
    Task<ToolResult> ExecuteAsync(string input, AgentContext context);
}

// 内置工具
- CodeExecutionTool    // 代码执行
- WebSearchTool        // 网络搜索
- FileSystemTool       // 文件操作
- DatabaseQueryTool    // 数据库查询
- ApiCallTool          // API 调用
```

#### 工具注册和使用
```csharp
public class ToolRegistry
{
    private Dictionary<string, ITool> _tools = new();
    
    public void Register(ITool tool);
    public ITool GetTool(string name);
    public List<string> ListTools();
}
```

### 2. 共享黑板 (Shared Blackboard)

#### 黑板数据结构
```csharp
public class Blackboard
{
    public string TaskId { get; set; }
    public List<BlackboardItem> Items { get; set; }
    
    // 操作
    public void Write(string key, object value, string agentId);
    public T Read<T>(string key);
    public List<BlackboardItem> GetAll();
    public void Subscribe(string key, Action<object> callback);
}

public class BlackboardItem
{
    public string Key { get; set; }
    public object Value { get; set; }
    public string CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Type { get; set; }  // data, message, file, etc.
}
```

### 3. Agent 记忆管理 (Memory System)

#### 记忆类型
```csharp
public interface IMemoryStore
{
    // 短期记忆（当前会话）
    Task AddShortTermAsync(string taskId, Memory memory);
    Task<List<Memory>> GetShortTermAsync(string taskId);
    
    // 长期记忆（持久化）
    Task AddLongTermAsync(string agentId, Memory memory);
    Task<List<Memory>> GetLongTermAsync(string agentId, string query);
    
    // 语义搜索
    Task<List<Memory>> SearchAsync(string agentId, string query, int limit);
}

public class Memory
{
    public string Id { get; set; }
    public string Content { get; set; }
    public MemoryType Type { get; set; }  // Fact, Experience, Skill
    public int Importance { get; set; }   // 1-10
    public DateTime CreatedAt { get; set; }
    public List<string> Tags { get; set; }
}
```

### 4. 评审 - 修改循环 (Review-Revise Loop)

#### 评审流程
```csharp
public class ReviewWorkflow
{
    public int MaxRounds { get; set; } = 3;
    public List<string> Reviewers { get; set; }
    
    public async Task<ReviewResult> ExecuteAsync(
        string taskId, 
        string content,
        ReviewCriteria criteria);
}

public class ReviewCriteria
{
    public List<string> Requirements { get; set; }
    public List<string> Checkpoints { get; set; }
    public Dictionary<string, object> Standards { get; set; }
}
```

### 5. 结构化消息格式

#### 消息定义
```csharp
public class AgentMessage
{
    public string Id { get; set; }
    public string From { get; set; }
    public string To { get; set; }  // 可以是特定 Agent 或 "All"
    public MessageType Type { get; set; }
    public MessagePriority Priority { get; set; }
    
    // 内容
    public string Content { get; set; }
    public Dictionary<string, object> Metadata { get; set; }
    
    // 上下文
    public string TaskId { get; set; }
    public string ThreadId { get; set; }
    public DateTime Timestamp { get; set; }
}

public enum MessageType
{
    Task,           // 任务分配
    Request,        // 请求帮助
    Response,       // 响应
    Information,    // 信息共享
    Command,        // 命令
    Status,         // 状态更新
    Complete        // 完成通知
}
```

### 6. 图工作流 (Graph Workflow)

#### 图节点和边
```csharp
public class WorkflowGraph
{
    public string Id { get; set; }
    public List<WorkflowNode> Nodes { get; set; }
    public List<WorkflowEdge> Edges { get; set; }
    
    public async Task ExecuteAsync(string taskId, object inputData);
}

public class WorkflowNode
{
    public string Id { get; set; }
    public string Type { get; set; }  // Agent, Condition, Parallel, etc.
    public string AgentId { get; set; }
    public Dictionary<string, object> Config { get; set; }
}

public class WorkflowEdge
{
    public string From { get; set; }
    public string To { get; set; }
    public string Condition { get; set; }  // 条件表达式
}
```

## 实现计划

### Phase 1: 基础架构
- [ ] 工具系统接口和注册
- [ ] 共享黑板实现
- [ ] 结构化消息格式

### Phase 2: 核心功能
- [ ] 记忆存储系统
- [ ] 评审 - 修改循环
- [ ] 内置工具实现（代码执行、文件操作）

### Phase 3: 高级功能
- [ ] 图工作流引擎
- [ ] 语义记忆搜索
- [ ] 更多内置工具

## 数据库扩展

### Tools 表
```sql
CREATE TABLE Tools (
    Id TEXT PRIMARY KEY,
    Name TEXT NOT NULL,
    Description TEXT,
    Config TEXT,  -- JSON 配置
    IsEnabled BOOLEAN DEFAULT 1
);
```

### Memories 表
```sql
CREATE TABLE Memories (
    Id TEXT PRIMARY KEY,
    AgentId TEXT NOT NULL,
    TaskId TEXT,
    Content TEXT NOT NULL,
    Type TEXT NOT NULL,
    Importance INTEGER DEFAULT 5,
    Tags TEXT,  -- JSON array
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
```

### BlackboardItems 表
```sql
CREATE TABLE BlackboardItems (
    Id TEXT PRIMARY KEY,
    TaskId TEXT NOT NULL,
    Key TEXT NOT NULL,
    Value TEXT,  -- JSON
    Type TEXT,
    CreatedBy TEXT,
    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
);
```
