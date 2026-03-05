import api from './api'
import type { LlmProvider } from '../types'

export interface TestConnectionResult {
  success: boolean
  message: string
}

export const llmProviderService = {
  getAll: async () => {
    const response = await api.get<LlmProvider[]>('/llm-providers')
    return response.data || []
  },

  getEnabled: async () => {
    const response = await api.get<LlmProvider[]>('/llm-providers/enabled')
    return response.data || []
  },

  getById: async (id: string) => {
    const response = await api.get<LlmProvider>(`/llm-providers/${id}`)
    return response.data
  },

  create: async (provider: Partial<LlmProvider>) => {
    const response = await api.post<LlmProvider>('/llm-providers', provider)
    return response.data
  },

  update: async (id: string, provider: Partial<LlmProvider>) => {
    const response = await api.put<void>(`/llm-providers/${id}`, provider)
    return response.data
  },

  delete: async (id: string) => {
    await api.delete<void>(`/llm-providers/${id}`)
  },

  testConnection: async (id: string) => {
    const response = await api.post<TestConnectionResult>(`/llm-providers/${id}/test`)
    return response.data
  },

  getAvailableModels: async (id: string) => {
    const response = await api.get<string[]>(`/llm-providers/${id}/models`)
    return response.data || []
  },
}
