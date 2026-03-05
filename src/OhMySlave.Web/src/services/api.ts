import axios, { AxiosError, AxiosResponse } from 'axios'

const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:5000/api'

// 创建默认的 API 实例（30秒超时，用于普通请求）
const defaultApi = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 30000, // 30 秒超时
})

// 创建长超时的 API 实例（5分钟超时，用于 AI 生成等长时间运行的操作）
const longTimeoutApi = axios.create({
  baseURL: API_BASE_URL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 300000, // 5 分钟超时
})

// 添加请求拦截器到两个实例
;[defaultApi, longTimeoutApi].forEach((apiInstance) => {
  apiInstance.interceptors.request.use(
    (config) => {
      const token = localStorage.getItem('auth_token')
      if (token) {
        config.headers.Authorization = `Bearer ${token}`
      }
      return config
    },
    (error) => {
      return Promise.reject(error)
    }
  )
})

// 添加响应拦截器到两个实例
;[defaultApi, longTimeoutApi].forEach((apiInstance) => {
  apiInstance.interceptors.response.use(
    (response: AxiosResponse) => {
      return response
    },
    (error: AxiosError) => {
      if (error.response) {
        const status = error.response.status

        switch (status) {
          case 401:
            localStorage.removeItem('auth_token')
            window.location.href = '/login'
            break
          case 403:
            console.error('禁止访问')
            break
          case 404:
            console.error('资源未找到')
            break
          case 500:
            console.error('服务器错误')
            break
          default:
            console.error('请求失败:', error.response.data)
        }
      } else if (error.request) {
        console.error('网络错误：无法连接到服务器')
      } else {
        console.error('请求错误:', error.message)
      }

      return Promise.reject(error)
    }
  )
})

// 默认导出 - 使用长超时 API 作为默认导出（向后兼容）
export default longTimeoutApi

// 命名导出
export { defaultApi, longTimeoutApi }
