import api from './api'

// 生成的 Agent 配置类型
export interface GeneratedAgent {
  name: string
  role: string
  systemPrompt: string
  recommendedModel: string
  temperature: number
  tools?: string[]
}

// 生成的 Team 配置类型
export interface GeneratedTeam {
  name: string
  description: string
  workflowType: 'sequential' | 'parallel' | 'conditional'
  agents: GeneratedAgent[]
  workflowConfig?: string
}

// AI 生成请求类型
export interface AIGenerateRequest {
  prompt: string
  type: 'agent' | 'team'
  providerId?: string  // LLM 提供商 ID
  model?: string
  context?: string
  options?: {
    temperature?: number
    model?: string
    maxTokens?: number
  }
}

// AI 生成响应类型
export interface AIGenerateResponse<T> {
  success: boolean
  data: T
  message?: string
  metadata?: {
    model: string
    tokens: number
    duration: number
  }
}

class AIService {
  /**
   * AI 生成 Agent 配置
   * @param prompt 用户描述
   * @param options 可选配置
   */
  async generateAgent(
    prompt: string,
    options?: { 
      providerId?: string  // LLM 提供商 ID
      model?: string
      temperature?: number
      maxTokens?: number
    }
  ): Promise<GeneratedAgent> {
    const response = await api.post<AIGenerateResponse<GeneratedAgent>>(
      '/aigenerate/agents',
      {
        prompt,
        providerId: options?.providerId,
        model: options?.model,
        context: undefined,
      }
    )

    if (!response.data.success) {
      throw new Error(response.data.message || '生成 Agent 失败')
    }

    return response.data.data
  }

  /**
   * AI 生成 Team 配置
   * @param prompt 用户描述
   * @param options 可选配置
   */
  async generateTeam(
    prompt: string,
    options?: { 
      providerId?: string  // LLM 提供商 ID
      model?: string
      temperature?: number
      maxTokens?: number
    }
  ): Promise<GeneratedTeam> {
    const response = await api.post<AIGenerateResponse<GeneratedTeam>>(
      '/aigenerate/teams',
      {
        prompt,
        providerId: options?.providerId,
        model: options?.model,
        context: undefined,
      }
    )

    if (!response.data.success) {
      throw new Error(response.data.message || '生成 Team 失败')
    }

    return response.data.data
  }

  /**
   * 通用 AI 生成方法
   * @param request 生成请求
   */
  async generate<T = GeneratedAgent | GeneratedTeam>(
    request: AIGenerateRequest
  ): Promise<T> {
    const endpoint = request.type === 'agent' ? '/agents/generate' : '/teams/generate'
    
    const response = await api.post<AIGenerateResponse<T>>(endpoint, request)

    if (!response.data.success) {
      throw new Error(response.data.message || '生成失败')
    }

    return response.data.data
  }

  /**
   * 优化 Agent 配置
   * @param agentConfig 当前 Agent 配置
   */
  async optimizeAgent(agentConfig: Partial<GeneratedAgent>): Promise<GeneratedAgent> {
    const response = await api.post<AIGenerateResponse<GeneratedAgent>>(
      '/aigenerate/agents/optimize',
      { config: agentConfig }
    )

    if (!response.data.success) {
      throw new Error(response.data.message || '优化 Agent 失败')
    }

    return response.data.data
  }

  /**
   * 优化 Team 配置
   * @param teamConfig 当前 Team 配置
   */
  async optimizeTeam(teamConfig: Partial<GeneratedTeam>): Promise<GeneratedTeam> {
    const response = await api.post<AIGenerateResponse<GeneratedTeam>>(
      '/aigenerate/teams/optimize',
      { config: teamConfig }
    )

    if (!response.data.success) {
      throw new Error(response.data.message || '优化 Team 失败')
    }

    return response.data.data
  }

  /**
   * 验证配置
   * @param config 要验证的配置
   * @param type 配置类型
   */
  async validateConfig(
    config: GeneratedAgent | GeneratedTeam,
    type: 'agent' | 'team'
  ): Promise<{ valid: boolean; warnings: string[]; suggestions: string[] }> {
    const endpoint = type === 'agent' ? '/aigenerate/agents/validate' : '/aigenerate/teams/validate'

    const response = await api.post<{
      valid: boolean
      warnings: string[]
      suggestions: string[]
    }>(endpoint, { config })

    return response.data
  }
}

export const aiService = new AIService()
export default aiService
