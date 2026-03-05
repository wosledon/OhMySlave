import api from './api'
import type { Agent } from '../types'

export const agentService = {
  /**
   * 获取所有 Agent（支持筛选）
   */
  getAll: async (params?: { teamId?: string; isActive?: boolean; role?: string }) => {
    const queryParams = new URLSearchParams()
    if (params?.teamId) queryParams.append('teamId', params.teamId)
    if (params?.isActive !== undefined) queryParams.append('isActive', params.isActive.toString())
    if (params?.role) queryParams.append('role', params.role)
    
    const response = await api.get<Agent[]>(`/agents?${queryParams.toString()}`)
    return response.data
  },

  /**
   * 获取单个 Agent
   */
  getById: async (id: string) => {
    const response = await api.get<Agent>(`/agents/${id}`)
    return response.data
  },

  /**
   * 创建 Agent
   */
  create: async (agent: Partial<Agent>) => {
    const response = await api.post<Agent>('/agents', agent)
    return response.data
  },

  /**
   * 更新 Agent
   */
  update: async (id: string, agent: Partial<Agent>) => {
    const response = await api.put<void>(`/agents/${id}`, agent)
    return response.data
  },

  /**
   * 删除 Agent
   */
  delete: async (id: string) => {
    const response = await api.delete<void>(`/agents/${id}`)
    return response.data
  },

  /**
   * 启用 Agent
   */
  enable: async (id: string) => {
    const response = await api.patch<void>(`/agents/${id}/enable`)
    return response.data
  },

  /**
   * 禁用 Agent
   */
  disable: async (id: string) => {
    const response = await api.patch<void>(`/agents/${id}/disable`)
    return response.data
  },

  /**
   * 切换 Agent 状态
   */
  toggleStatus: async (id: string, currentStatus: boolean) => {
    if (currentStatus) {
      return await this.disable(id)
    } else {
      return await this.enable(id)
    }
  },
}
