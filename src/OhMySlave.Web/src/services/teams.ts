import api from './api'
import type { AgentTeam, Agent } from '../types'

export interface CreateTeamParams {
  name: string
  description?: string
  workflowType?: 'Sequential' | 'Parallel' | 'GroupChat'
  workflowConfig?: string
  agents?: Partial<Agent>[]
}

export interface UpdateTeamParams {
  name: string
  description?: string
  workflowType?: 'Sequential' | 'Parallel' | 'GroupChat'
  workflowConfig?: string
  status?: string
}

export const teamService = {
  /**
   * 获取所有团队
   */
  getAll: async () => {
    const response = await api.get<AgentTeam[]>('/teams')
    return response.data
  },

  /**
   * 获取活跃团队
   */
  getActive: async () => {
    const response = await api.get<AgentTeam[]>('/teams/active')
    return response.data
  },

  /**
   * 获取单个团队（包含 Agents）
   */
  getById: async (id: string) => {
    const response = await api.get<AgentTeam>(`/teams/${id}`)
    return response.data
  },

  /**
   * 创建团队
   */
  create: async (team: CreateTeamParams) => {
    const response = await api.post<AgentTeam>('/teams', team)
    return response.data
  },

  /**
   * 更新团队
   */
  update: async (id: string, team: UpdateTeamParams) => {
    const response = await api.put<void>(`/teams/${id}`, team)
    return response.data
  },

  /**
   * 删除团队
   */
  delete: async (id: string) => {
    const response = await api.delete<void>(`/teams/${id}`)
    return response.data
  },

  /**
   * 克隆团队
   */
  clone: async (id: string, newName: string) => {
    const response = await api.post<AgentTeam>(`/teams/${id}/clone`, { newName })
    return response.data
  },

  /**
   * 获取团队下的所有 Agent
   */
  getAgents: async (teamId: string) => {
    const response = await api.get<Agent[]>(`/teams/${teamId}/agents`)
    return response.data
  },

  /**
   * 为团队添加 Agent
   */
  addAgent: async (teamId: string, agent: Partial<Agent>) => {
    const response = await api.post<Agent>(`/teams/${teamId}/agents`, agent)
    return response.data
  },
}
