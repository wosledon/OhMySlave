import React from 'react'
import ReactDOM from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom'
import { ThemeProvider } from '@mui/material/styles'
import CssBaseline from '@mui/material/CssBaseline'
import { zhCN } from '@mui/material/locale'
import App from './App'
import './index.css'
import { lightThemeOptions } from './theme/theme'
import { createTheme, Theme } from '@mui/material/styles'

// 创建初始主题（浅色模式）
const initialTheme = createTheme(
  {
    ...lightThemeOptions,
    components: {
      ...lightThemeOptions.components,
      MuiCssBaseline: {
        styleOverrides: `
          *::-webkit-scrollbar {
            width: 8px;
            height: 8px;
          }
          *::-webkit-scrollbar-track {
            background: transparent;
          }
          *::-webkit-scrollbar-thumb {
            background: #cbd5e1;
            border-radius: 4px;
          }
          *::-webkit-scrollbar-thumb:hover {
            background: #94a3b8;
          }
          html.dark *::-webkit-scrollbar-thumb {
            background: #475569;
          }
          html.dark *::-webkit-scrollbar-thumb:hover {
            background: #64748b;
          }
          @keyframes spin {
            from {
              transform: rotate(0deg);
            }
            to {
              transform: rotate(360deg);
            }
          }
        `,
      },
    },
  },
  zhCN,
)

// 主应用组件 - 管理主题状态
function ThemedApp() {
  const [mode, setMode] = React.useState<'light' | 'dark'>(() => {
    // 从 localStorage 读取保存的主题偏好
    const stored = localStorage.getItem('ohmyslave-theme-mode')
    if (stored === 'dark' || stored === 'light') {
      return stored
    }
    // 如果没有保存过，根据系统偏好设置
    if (typeof window !== 'undefined' && window.matchMedia('(prefers-color-scheme: dark)').matches) {
      return 'dark'
    }
    return 'light'
  })

  const [theme, setTheme] = React.useState<Theme>(() => {
    const options = mode === 'dark' 
      ? { ...darkThemeOptions } 
      : { ...lightThemeOptions }
    return createTheme(options, zhCN)
  })

  // 当 mode 变化时，更新 theme 并保存到 localStorage
  React.useEffect(() => {
    const options = mode === 'dark' 
      ? { ...darkThemeOptions } 
      : { ...lightThemeOptions }
    const newTheme = createTheme(options, zhCN)
    setTheme(newTheme)
    
    // 保存到 localStorage
    localStorage.setItem('ohmyslave-theme-mode', mode)
    
    // 更新 HTML 属性，用于 CSS 变量
    document.documentElement.setAttribute('data-theme', mode)
    document.documentElement.classList.toggle('dark', mode === 'dark')
    document.documentElement.style.colorScheme = mode
  }, [mode])

  const toggleColorMode = React.useCallback(() => {
    setMode((prevMode) => (prevMode === 'light' ? 'dark' : 'light'))
  }, [])

  return (
    <ThemeProvider theme={theme}>
      <CssBaseline />
      <BrowserRouter>
        <App toggleColorMode={toggleColorMode} mode={mode} />
      </BrowserRouter>
    </ThemeProvider>
  )
}

// 导入深色主题选项
import { darkThemeOptions } from './theme/theme'

ReactDOM.createRoot(document.getElementById('root')!).render(
  <React.StrictMode>
    <ThemedApp />
  </React.StrictMode>,
)
