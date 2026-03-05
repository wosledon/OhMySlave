import api from './api'
import type { TeamTemplate } from '../types'

export const templateService = {
  getAll: async () => {
    const response = await api.get<TeamTemplate[]>('/templates')
    return response.data || []
  },

  getById: async (id: string) => {
    const response = await api.get<TeamTemplate>(`/templates/${id}`)
    return response.data
  },

  createTeam: async (templateId: string, teamName: string, ownerId?: string) => {
    const response = await api.post('/teams/from-template', {
      templateId,
      teamName,
      ownerId,
    })
    return response.data
  },

  getBuiltIn: async () => {
    const response = await api.get<TeamTemplate[]>('/templates/builtin')
    return response.data || []
  },

  getByCategory: async (category: string) => {
    const response = await api.get<TeamTemplate[]>(`/templates/category/${category}`)
    return response.data || []
  },
}
