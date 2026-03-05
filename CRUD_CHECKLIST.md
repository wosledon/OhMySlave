# OhMySlave - CRUD 业务逻辑检查清单

## 📋 检查状态

**检查时间**: 2024 年  
**状态**: 🔍 检查中

---

## 1. Teams CRUD

### 后端 API (`TeamsController.cs`)

| 操作 | 端点 | 状态 | 问题 |
|------|------|------|------|
| GetAll | GET /api/teams | ⚠️ | 缺少分页和筛选 |
| GetActive | GET /api/teams/active | ✅ | 正常 |
| GetById | GET /api/teams/{id} | ⚠️ | 缺少团队不存在处理 |
| Create | POST /api/teams | ⚠️ | 验证不完整 |
| Update | PUT /api/teams/{id} | ❌ | **缺少实现** |
| Delete | DELETE /api/teams/{id} | ❌ | **缺少实现** |
| Clone | POST /api/teams/{id}/clone | ❌ | **缺少实现** |

### 前端服务 (`teams.ts`)

| 方法 | API 调用 | 状态 | 问题 |
|------|---------|------|------|
| getAll | GET /teams | ✅ | 正常 |
| getActive | GET /teams/active | ✅ | 正常 |
| getById | GET /teams/{id} | ✅ | 正常 |
| create | POST /teams | ⚠️ | 缺少错误处理 |
| update | PUT /teams/{id} | ❌ | 后端未实现 |
| delete | DELETE /teams/{id} | ❌ | 后端未实现 |
| clone | POST /teams/{id}/clone | ❌ | 后端未实现 |
| getAgents | GET /teams/{id}/agents | ✅ | 正常 |
| addAgent | POST /teams/{id}/agents | ✅ | 正常 |

---

## 2. Agents CRUD

### 后端 API (`AgentsController.cs`)

| 操作 | 端点 | 状态 | 问题 |
|------|------|------|------|
| GetAll | GET /api/agents | ❌ | **缺少实现** |
| GetById | GET /api/agents/{id} | ✅ | 正常 |
| Create | POST /api/agents | ❌ | **缺少实现** |
| Update | PUT /api/agents/{id} | ❌ | **缺少实现** |
| Delete | DELETE /api/agents/{id} | ❌ | **缺少实现** |
| Enable | PATCH /api/agents/{id}/enable | ✅ | 正常 |
| Disable | PATCH /api/agents/{id}/disable | ✅ | 正常 |

### 前端服务 (`agentService.ts`)

| 方法 | API 调用 | 状态 | 问题 |
|------|---------|------|------|
| getAll | GET /agents | ❌ | 后端未实现 |
| getById | GET /agents/{id} | ✅ | 正常 |
| create | POST /agents | ❌ | 后端未实现 |
| update | PUT /agents/{id} | ❌ | 后端未实现 |
| delete | DELETE /agents/{id} | ❌ | 后端未实现 |
| toggleStatus | PATCH /agents/{id}/toggle | ⚠️ | 方法名不匹配 |

---

## 3. Tasks CRUD

### 后端 API (`TasksController.cs`)

| 操作 | 端点 | 状态 | 问题 |
|------|------|------|------|
| GetAll | GET /api/tasks | ⚠️ | 缺少 teamId 筛选 |
| GetById | GET /api/tasks/{id} | ✅ | 正常 |
| Create | POST /api/tasks | ⚠️ | 验证不完整 |
| Execute | POST /api/tasks/{id}/execute | ✅ | 正常 |
| Cancel | POST /api/tasks/{id}/cancel | ✅ | 正常 |
| Retry | POST /api/tasks/{id}/retry | ✅ | 正常 |
| Delete | DELETE /api/tasks/{id} | ❌ | **缺少实现** |

### 前端服务 (`tasks.ts`)

| 方法 | API 调用 | 状态 | 问题 |
|------|---------|------|------|
| getAll | GET /tasks | ⚠️ | 缺少参数传递 |
| getById | GET /tasks/{id} | ✅ | 正常 |
| create | POST /tasks | ⚠️ | 缺少错误处理 |
| execute | POST /tasks/{id}/execute | ✅ | 正常 |
| cancel | POST /tasks/{id}/cancel | ✅ | 正常 |
| retry | POST /tasks/{id}/retry | ✅ | 正常 |
| delete | DELETE /tasks/{id} | ❌ | 后端未实现 |

---

## 4. LLM Providers CRUD

### 后端 API (`LlmProvidersController.cs`)

| 操作 | 端点 | 状态 | 问题 |
|------|------|------|------|
| GetAll | GET /api/llm-providers | ✅ | 正常 |
| GetEnabled | GET /api/llm-providers/enabled | ✅ | 正常 |
| GetById | GET /api/llm-providers/{id} | ✅ | 正常 |
| Create | POST /api/llm-providers | ⚠️ | 验证不完整 |
| Update | PUT /api/llm-providers/{id} | ⚠️ | API Key 处理问题 |
| Delete | DELETE /api/llm-providers/{id} | ✅ | 正常 |
| TestConnection | POST /api/llm-providers/{id}/test | ✅ | 正常 |
| GetModels | GET /api/llm-providers/{id}/models | ✅ | 正常 |

### 前端服务 (`llmProviders.ts`)

| 方法 | API 调用 | 状态 | 问题 |
|------|---------|------|------|
| getAll | GET /llm-providers | ✅ | 正常 |
| getEnabled | GET /llm-providers/enabled | ✅ | 正常 |
| getById | GET /llm-providers/{id} | ✅ | 正常 |
| create | POST /llm-providers | ⚠️ | 缺少错误处理 |
| update | PUT /llm-providers/{id} | ⚠️ | API Key 处理 |
| delete | DELETE /llm-providers/{id} | ✅ | 正常 |
| testConnection | POST /llm-providers/{id}/test | ✅ | 正常 |
| getAvailableModels | GET /llm-providers/{id}/models | ✅ | 正常 |

---

## 🔴 关键问题汇总

### 缺失的 CRUD 操作（10 个）

1. ❌ Teams Update
2. ❌ Teams Delete
3. ❌ Teams Clone
4. ❌ Agents GetAll
5. ❌ Agents Create
6. ❌ Agents Update
7. ❌ Agents Delete
8. ❌ Tasks Delete
9. ❌ Agents 前端 getAll 调用
10. ❌ Agents 前端 create/update/delete 调用

### 验证问题（5 个）

1. ⚠️ Teams Create 验证不完整
2. ⚠️ Tasks Create 验证不完整
3. ⚠️ LLM Providers Create 验证不完整
4. ⚠️ LLM Providers Update API Key 处理
5. ⚠️ Tasks GetAll 缺少筛选

### 错误处理问题（3 个）

1. ⚠️ Teams create 缺少错误处理
2. ⚠️ Tasks create 缺少错误处理
3. ⚠️ LLM Providers update 缺少错误处理

---

## ✅ 修复优先级

### P0 - 立即修复（影响核心功能）
1. Teams Update/Delete
2. Agents CRUD
3. Tasks Delete
4. LLM Providers Update

### P1 - 高优先级（影响用户体验）
1. 验证完善
2. 错误处理
3. 筛选和分页

### P2 - 中优先级（锦上添花）
1. 克隆团队
2. 批量操作
3. 高级筛选

---

**下一步**: 按照优先级逐个修复上述问题
