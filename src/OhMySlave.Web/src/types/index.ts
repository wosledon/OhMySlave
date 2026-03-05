export interface LlmProvider {
  id: string
  name: string
  providerType: string
  apiKey?: string
  baseUrl?: string
  defaultModel?: string
  isEnabled: boolean
  priority: number
  createdAt: string
  updatedAt: string
}

export interface AgentTeam {
  id: string
  name: string
  description?: string
  ownerId?: string
  templateId?: string
  workflowType: string
  workflowConfig?: string
  status: string
  createdAt: string
  updatedAt: string
  agents?: Agent[]
}

export interface Agent {
  id: string
  teamId: string
  name: string
  role: string
  systemPrompt?: string
  llmProviderId: string
  modelName: string
  temperature: number
  maxTokens?: number
  tools?: string[]
  orderIndex: number
  isActive: boolean
}

export interface AgentTask {
  id: string
  teamId: string
  userId?: string
  title: string
  description?: string
  status: string
  priority: number
  result?: string
  error?: string
  startedAt?: string
  completedAt?: string
  cost: number
  metadata?: string
  createdAt: string
}

export interface Badge {
  id: string
  userId: string
  badgeType: string
  awardedAt: string
  description?: string
}

export interface Metric {
  id: string
  teamId?: string
  metricType: string
  value: number
  recordedAt: string
  metadata?: string
}

export interface TeamStats {
  totalTasks: number
  avgDuration: number
  totalCost: number
  successRate: number
  pending: number
  processing: number
  completed: number
  failed: number
}

export interface OverallMetrics {
  totalTeams: number
  totalTasks: number
  totalAgents: number
  totalCost: number
  avgSuccessRate: number
  topTeams: TeamMetric[]
}

export interface TeamMetric {
  teamId: string
  teamName: string
  taskCount: number
  avgDuration: number
  successRate: number
}

export interface TeamTemplate {
  id: string
  name: string
  description?: string
  category?: string
  icon?: string
  isBuiltIn: boolean
  teamConfig: string
  createdAt?: string
}
