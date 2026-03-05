import api from './api'
import type { AgentTask } from '../types'

export const taskService = {
  getAll: async (teamId?: string, userId?: string) => {
    const params = new URLSearchParams()
    if (teamId) params.append('teamId', teamId)
    if (userId) params.append('userId', userId)
    const response = await api.get<AgentTask[]>(`/tasks?${params.toString()}`)
    return response.data
  },

  getById: async (id: string) => {
    const response = await api.get<AgentTask>(`/tasks/${id}`)
    return response.data
  },

  create: async (task: Partial<AgentTask>) => {
    const response = await api.post<AgentTask>('/tasks', task)
    return response.data
  },

  execute: async (id: string) => {
    const response = await api.post<void>(`/tasks/${id}/execute`)
    return response.data
  },

  cancel: async (id: string) => {
    const response = await api.post<void>(`/tasks/${id}/cancel`)
    return response.data
  },

  retry: async (id: string) => {
    const response = await api.post<AgentTask>(`/tasks/${id}/retry`)
    return response.data
  },

  delete: async (id: string) => {
    await api.delete<void>(`/tasks/${id}`)
  },

  getStatistics: async () => {
    const response = await api.get<any>('/tasks/stats')
    return response.data
  },
}
