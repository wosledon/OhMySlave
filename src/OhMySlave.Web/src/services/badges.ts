import api from './api'
import type { Badge } from '../types'

export const badgeService = {
  /**
   * 获取用户的所有徽章
   */
  getByUser: async (userId: string) => {
    const response = await api.get<Badge[]>(`/badges/user/${userId}`)
    return response.data
  },

  /**
   * 获取所有可用的徽章类型
   */
  getTypes: async () => {
    const response = await api.get<any[]>('/badges/types')
    return response.data
  },

  /**
   * 授予用户徽章
   */
  award: async (userId: string, badgeType: string, description?: string) => {
    const response = await api.post<Badge>('/badges/award', {
      userId,
      badgeType,
      description,
    })
    return response.data
  },

  /**
   * 检查用户成就并授予徽章
   */
  checkAchievements: async (userId: string) => {
    const response = await api.post(`/badges/user/${userId}/check`)
    return response.data
  },
}
