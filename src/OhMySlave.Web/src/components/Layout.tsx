import { useState, useMemo } from 'react'
import { Outlet, useNavigate, useLocation, Link as RouterLink } from 'react-router-dom'
import { motion, AnimatePresence, type Variants } from 'framer-motion'
import {
  Box,
  Drawer,
  AppBar,
  Toolbar,
  Typography,
  IconButton,
  List,
  ListItem,
  ListItemButton,
  ListItemIcon,
  ListItemText,
  CssBaseline,
  Tooltip,
  Chip,
  Divider,
  Switch,
  FormControlLabel,
  Breadcrumbs,
  Link,
  Avatar,
  Badge,
  useMediaQuery,
  useTheme,
} from '@mui/material'
import MenuIcon from '@mui/icons-material/Menu'
import Dashboard from '@mui/icons-material/Dashboard'
import Groups from '@mui/icons-material/Groups'
import SmartToy from '@mui/icons-material/SmartToy'
import Task from '@mui/icons-material/Task'
import Cloud from '@mui/icons-material/Cloud'
import EmojiEvents from '@mui/icons-material/EmojiEvents'
import Insights from '@mui/icons-material/Insights'
import Monitor from '@mui/icons-material/Monitor'
import Settings from '@mui/icons-material/Settings'
import AutoStories from '@mui/icons-material/AutoStories'
import Brightness4Icon from '@mui/icons-material/Brightness4'
import Brightness7Icon from '@mui/icons-material/Brightness7'
import NotificationsIcon from '@mui/icons-material/Notifications'
import HomeIcon from '@mui/icons-material/Home'
import ChevronRightIcon from '@mui/icons-material/ChevronRight'
import LightModeIcon from '@mui/icons-material/LightMode'
import DarkModeIcon from '@mui/icons-material/DarkMode'

const drawerWidth = 260

// 菜单项配置
const menuItems = [
  { text: '仪表盘', icon: <Dashboard />, path: '/', category: 'main' },
  { text: 'Agent Teams', icon: <Groups />, path: '/teams', category: 'main' },
  { text: '模板库', icon: <AutoStories />, path: '/templates', category: 'main' },
  { text: 'Agent 管理', icon: <SmartToy />, path: '/agents', category: 'management' },
  { text: '任务管理', icon: <Task />, path: '/tasks', category: 'management' },
  { text: 'LLM 提供商', icon: <Cloud />, path: '/llm-providers', category: 'settings' },
  { text: '徽章中心', icon: <EmojiEvents />, path: '/badges', category: 'settings' },
  { text: '指标统计', icon: <Insights />, path: '/metrics', category: 'settings' },
  { text: '实时监控', icon: <Monitor />, path: '/monitor', category: 'settings' },
  { text: '设置', icon: <Settings />, path: '/settings', category: 'settings' },
]

// 页面标题映射
const pageTitleMap: Record<string, string> = {
  '/': '仪表盘',
  '/teams': 'Agent Teams',
  '/templates': '模板库',
  '/agents': 'Agent 管理',
  '/tasks': '任务管理',
  '/llm-providers': 'LLM 提供商',
  '/badges': '徽章中心',
  '/metrics': '指标统计',
  '/monitor': '实时监控',
  '/settings': '设置',
}

// 动画变体
const pageVariants: Variants = {
  initial: {
    opacity: 0,
    y: 20,
  },
  animate: {
    opacity: 1,
    y: 0,
    transition: {
      duration: 0.3,
      ease: 'easeOut',
    },
  },
  exit: {
    opacity: 0,
    y: -20,
    transition: {
      duration: 0.2,
    },
  },
}

interface LayoutProps {
  toggleColorMode: () => void
  mode: 'light' | 'dark'
}

export default function Layout({ toggleColorMode, mode }: LayoutProps) {
  const theme = useTheme()
  const navigate = useNavigate()
  const location = useLocation()
  const isMobile = useMediaQuery(theme.breakpoints.down('sm'))

  const [mobileOpen, setMobileOpen] = useState(false)

  // 获取当前路径的面包屑
  const breadcrumbs = useMemo(() => {
    const paths = location.pathname.split('/').filter(Boolean)
    const crumbs: { path: string; label: string; icon?: React.ReactNode }[] = [{ path: '/', label: '首页', icon: <HomeIcon fontSize="small" /> }]

    let currentPath = ''
    paths.forEach((path) => {
      currentPath += `/${path}`
      const label = pageTitleMap[currentPath] || path
      crumbs.push({ path: currentPath, label })
    })

    return crumbs
  }, [location.pathname])

  // 当前页面标题
  const currentPageTitle = pageTitleMap[location.pathname] || 'OhMySlave'

  const handleDrawerToggle = () => {
    setMobileOpen(!mobileOpen)
  }

  // 按类别分组菜单项
  const groupedMenuItems = useMemo(() => {
    const groups: Record<string, typeof menuItems> = {
      main: [],
      management: [],
      settings: [],
    }
    
    menuItems.forEach((item) => {
      if (groups[item.category]) {
        groups[item.category].push(item)
      }
    })
    
    return groups
  }, [])

  const drawer = (
    <Box>
      {/* Logo 区域 */}
      <Toolbar
        sx={{
          display: 'flex',
          alignItems: 'center',
          justifyContent: 'center',
          px: 2,
          py: 2,
        }}
      >
        <Avatar
          sx={{
            width: 40,
            height: 40,
            bgcolor: 'primary.main',
            mr: 2,
            boxShadow: 2,
          }}
        >
          <SmartToy fontSize="small" />
        </Avatar>
        <Typography
          variant="h6"
          sx={{
            fontWeight: 700,
            background: 'linear-gradient(135deg, #1976d2 0%, #42a5f5 100%)',
            backgroundClip: 'text',
            WebkitBackgroundClip: 'text',
            WebkitTextFillColor: 'transparent',
          }}
        >
          OhMySlave
        </Typography>
      </Toolbar>

      <Divider />

      {/* 菜单列表 */}
      <List sx={{ px: 1, py: 2 }}>
        {Object.entries(groupedMenuItems).map(([category, items]) => (
          <Box key={category}>
            {category !== 'main' && (
              <Typography
                variant="caption"
                sx={{
                  px: 2,
                  py: 1,
                  color: 'text.disabled',
                  fontWeight: 600,
                  letterSpacing: '0.5px',
                  textTransform: 'uppercase',
                  fontSize: '0.6875rem',
                }}
              >
                {category === 'management' ? '管理' : category === 'settings' ? '设置' : ''}
              </Typography>
            )}
            {items.map((item) => {
              const isActive = location.pathname === item.path
              return (
                <ListItem key={item.text} disablePadding sx={{ mb: 0.5 }}>
                  <ListItemButton
                    component={RouterLink}
                    to={item.path}
                    onClick={() => setMobileOpen(false)}
                    selected={isActive}
                    sx={{
                      borderRadius: 2,
                      mx: 1,
                      py: 1.5,
                      minHeight: 48,
                      transition: 'all 0.2s cubic-bezier(0.4, 0, 0.2, 1)',
                      '&.Mui-selected': {
                        bgcolor: 'primary.lighter',
                        color: 'primary.main',
                        '&:hover': {
                          bgcolor: 'primary.light',
                        },
                        '& .MuiListItemIcon-root': {
                          color: 'primary.main',
                        },
                      },
                      '&:hover': {
                        bgcolor: 'action.hover',
                      },
                    }}
                  >
                    <ListItemIcon
                      sx={{
                        minWidth: 40,
                        color: isActive ? 'primary.main' : 'text.secondary',
                        transition: 'color 0.2s',
                      }}
                    >
                      {item.icon}
                    </ListItemIcon>
                    <ListItemText
                      primary={item.text}
                      primaryTypographyProps={{
                        fontWeight: isActive ? 600 : 500,
                        fontSize: '0.9375rem',
                      }}
                    />
                    {isActive && (
                      <ChevronRightIcon
                        sx={{
                          fontSize: 16,
                          color: 'primary.main',
                        }}
                      />
                    )}
                  </ListItemButton>
                </ListItem>
              )
            })}
          </Box>
        ))}
      </List>

      {/* 底部深色模式切换 */}
      <Box
        sx={{
          position: 'absolute',
          bottom: 0,
          left: 0,
          right: 0,
          p: 2,
          borderTop: 1,
          borderColor: 'divider',
          bgcolor: 'background.default',
        }}
      >
        <FormControlLabel
          control={
            <Switch
              checked={mode === 'dark'}
              onChange={toggleColorMode}
              size="small"
              color="default"
              sx={{
                '& .MuiSwitch-switchBase.Mui-checked': {
                  color: 'primary.main',
                },
                '& .MuiSwitch-switchBase.Mui-checked + .MuiSwitch-track': {
                  bgcolor: 'primary.main',
                },
              }}
            />
          }
          label={
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
              {mode === 'dark' ? <Brightness4Icon fontSize="small" /> : <Brightness7Icon fontSize="small" />}
              <Typography variant="body2" color="text.secondary">
                {mode === 'dark' ? '深色模式' : '浅色模式'}
              </Typography>
            </Box>
          }
          sx={{
            mx: 0,
            width: '100%',
            justifyContent: 'space-between',
          }}
        />
      </Box>
    </Box>
  )

  return (
    <Box sx={{ display: 'flex', minHeight: '100vh', bgcolor: 'background.default' }}>
      <CssBaseline />
      
      {/* 顶部应用栏 */}
      <AppBar
        position="fixed"
        elevation={0}
        sx={{
          width: { sm: `calc(100% - ${drawerWidth}px)` },
          ml: { sm: `${drawerWidth}px` },
          bgcolor: 'background.paper',
          color: 'text.primary',
          borderBottom: 1,
          borderColor: 'divider',
        }}
      >
        <Toolbar>
          {/* 移动端菜单按钮 */}
          <IconButton
            color="inherit"
            edge="start"
            onClick={handleDrawerToggle}
            sx={{ mr: 2, display: { sm: 'none' } }}
          >
            <MenuIcon />
          </IconButton>

          {/* 面包屑导航 */}
          <Box sx={{ flexGrow: 1, display: 'flex', alignItems: 'center' }}>
            <Breadcrumbs
              separator={<ChevronRightIcon fontSize="small" sx={{ color: 'text.disabled' }} />}
              aria-label="breadcrumb"
            >
              {breadcrumbs.map((crumb, index) => (
                <Link
                  key={crumb.path}
                  component={RouterLink}
                  to={crumb.path}
                  underline="hover"
                  color={index === breadcrumbs.length - 1 ? 'text.primary' : 'text.secondary'}
                  sx={{
                    display: 'flex',
                    alignItems: 'center',
                    gap: 0.5,
                    fontWeight: index === breadcrumbs.length - 1 ? 600 : 400,
                    fontSize: '0.875rem',
                  }}
                >
                  {crumb.icon && <Box sx={{ mr: 0.5 }}>{crumb.icon}</Box>}
                  {crumb.label}
                </Link>
              ))}
            </Breadcrumbs>
          </Box>

          {/* 右侧操作区 */}
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
            {/* 通知按钮 */}
            <Tooltip title="通知">
              <IconButton size="large" color="inherit">
                <Badge badgeContent={3} color="error">
                  <NotificationsIcon />
                </Badge>
              </IconButton>
            </Tooltip>

            {/* 深色模式切换（桌面端） */}
            <Tooltip title={mode === 'dark' ? '切换到浅色模式' : '切换到深色模式'}>
              <IconButton
                onClick={toggleColorMode}
                size="large"
                color="inherit"
                sx={{
                  ml: 1,
                  transition: 'all 0.3s ease',
                  '&:hover': {
                    transform: 'rotate(15deg)',
                  },
                }}
              >
                {mode === 'dark' ? (
                  <LightModeIcon sx={{ color: '#fbbf24', transition: 'color 0.3s ease' }} />
                ) : (
                  <DarkModeIcon sx={{ color: '#1e3a8a', transition: 'color 0.3s ease' }} />
                )}
              </IconButton>
            </Tooltip>

            {/* 用户头像 */}
            <Tooltip title="用户设置">
              <Avatar
                sx={{
                  width: 36,
                  height: 36,
                  bgcolor: 'primary.main',
                  cursor: 'pointer',
                  ml: 1,
                }}
              >
                U
              </Avatar>
            </Tooltip>
          </Box>
        </Toolbar>
      </AppBar>

      {/* 侧边导航栏 */}
      <Box
        component="nav"
        sx={{ width: { sm: drawerWidth }, flexShrink: { sm: 0 } }}
      >
        {/* 移动端临时抽屉 */}
        <AnimatePresence>
          {mobileOpen && (
            <Drawer
              variant="temporary"
              open={mobileOpen}
              onClose={handleDrawerToggle}
              ModalProps={{ keepMounted: true }}
              sx={{
                display: { xs: 'block', sm: 'none' },
                '& .MuiDrawer-paper': {
                  boxSizing: 'border-box',
                  width: drawerWidth,
                  borderRight: 'none',
                  boxShadow: 4,
                },
              }}
            >
              {drawer}
            </Drawer>
          )}
        </AnimatePresence>

        {/* 桌面端永久抽屉 */}
        <Drawer
          variant="permanent"
          sx={{
            display: { xs: 'none', sm: 'block' },
            '& .MuiDrawer-paper': {
              boxSizing: 'border-box',
              width: drawerWidth,
              borderRight: 'none',
              boxShadow: 1,
            },
          }}
          open
        >
          {drawer}
        </Drawer>
      </Box>

      {/* 主内容区 */}
      <Box
        component="main"
        sx={{
          flexGrow: 1,
          p: { xs: 2, sm: 3 },
          width: { sm: `calc(100% - ${drawerWidth}px)` },
          mt: 8,
          minHeight: 'calc(100vh - 64px)',
        }}
      >
        <motion.div
          initial="initial"
          animate="animate"
          exit="exit"
          variants={pageVariants}
          key={location.pathname}
        >
          <Outlet />
        </motion.div>
      </Box>
    </Box>
  )
}
