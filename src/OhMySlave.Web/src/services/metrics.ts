import api from './api'
import type { OverallMetrics, TeamStats } from '../types'

export const metricsService = {
  /**
   * 获取整体指标
   */
  getOverall: async (startDate?: string, endDate?: string) => {
    const params = new URLSearchParams()
    if (startDate) params.append('startDate', startDate)
    if (endDate) params.append('endDate', endDate)
    const response = await api.get<OverallMetrics>(`/metrics/overall?${params.toString()}`)
    return response.data
  },

  /**
   * 获取团队指标
   */
  getTeamMetrics: async (teamId: string, startDate?: string, endDate?: string) => {
    const params = new URLSearchParams()
    if (startDate) params.append('startDate', startDate)
    if (endDate) params.append('endDate', endDate)
    const response = await api.get<any>(`/metrics/team/${teamId}?${params.toString()}`)
    return response.data
  },

  /**
   * 获取团队统计
   */
  getTeamStats: async (teamId: string, startDate?: string, endDate?: string) => {
    const params = new URLSearchParams()
    if (startDate) params.append('startDate', startDate)
    if (endDate) params.append('endDate', endDate)
    const response = await api.get<TeamStats>(`/metrics/team/${teamId}/stats?${params.toString()}`)
    return response.data
  },
}
