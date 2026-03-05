import { useEffect, useState, useMemo, useCallback } from 'react'
import { Link as RouterLink, useNavigate } from 'react-router-dom'
import { motion, type Variants } from 'framer-motion'
import {
  Grid,
  Typography,
  Box,
  Card,
  CardContent,
  Avatar,
  List,
  ListItem,
  ListItemAvatar,
  ListItemText,
  Chip,
  LinearProgress,
  Alert,
  Button,
  Link,
  IconButton,
  Tooltip,
  Switch,
  FormControlLabel,
  Paper,
  Skeleton,
} from '@mui/material'
import GroupsIcon from '@mui/icons-material/Groups'
import TaskIcon from '@mui/icons-material/Task'
import CheckCircleIcon from '@mui/icons-material/CheckCircle'
import ErrorIcon from '@mui/icons-material/Error'
import SmartToyIcon from '@mui/icons-material/SmartToy'
import TrendingUpIcon from '@mui/icons-material/TrendingUp'
import TrendingDownIcon from '@mui/icons-material/TrendingDown'
import ArrowForwardIcon from '@mui/icons-material/ArrowForward'
import RefreshIcon from '@mui/icons-material/Refresh'
import AutoRefreshIcon from '@mui/icons-material/Autorenew'
import { teamService } from '../services/teams'
import { taskService } from '../services/tasks'
import { agentService } from '../services/agentService'
import type { AgentTask, AgentTeam, Agent } from '../types'
import { StatCardSkeleton, ListSkeleton, EmptyState, TeamStatsChart } from '../components'

// 动画变体
const containerVariants: Variants = {
  hidden: { opacity: 0 },
  visible: {
    opacity: 1,
    transition: {
      staggerChildren: 0.1,
    },
  },
}

const itemVariants: Variants = {
  hidden: { opacity: 0, y: 20 },
  visible: {
    opacity: 1,
    y: 0,
    transition: {
      duration: 0.4,
      ease: 'easeOut',
    },
  },
}

// 统计卡片配置
const statCardConfig = [
  {
    id: 'teams',
    title: 'Agent Teams',
    icon: <GroupsIcon />,
    avatarColor: 'primary.main',
    avatarBgColor: 'primary.lighter',
    trendLabel: '个活跃',
  },
  {
    id: 'tasks',
    title: '总任务数',
    icon: <TaskIcon />,
    avatarColor: 'info.main',
    avatarBgColor: 'info.lighter',
    trendLabel: '个处理中',
  },
  {
    id: 'success',
    title: '成功率',
    icon: <CheckCircleIcon />,
    avatarColor: 'success.main',
    avatarBgColor: 'success.lighter',
    trendLabel: '表现良好',
    isPercentage: true,
  },
  {
    id: 'agents',
    title: 'Agents',
    icon: <SmartToyIcon />,
    avatarColor: 'warning.main',
    avatarBgColor: 'warning.lighter',
    trendLabel: '个活跃',
  },
]

export default function Dashboard() {
  const navigate = useNavigate()
  const [loading, setLoading] = useState(true)
  const [refreshing, setRefreshing] = useState(false)
  const [autoRefresh, setAutoRefresh] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [data, setData] = useState<{
    teams: AgentTeam[]
    tasks: AgentTask[]
    agents: Agent[]
  }>({ teams: [], tasks: [], agents: [] })

  const [lastRefreshed, setLastRefreshed] = useState<Date>(new Date())

  // 加载数据
  const loadData = useCallback(async (isRefresh = false) => {
    try {
      if (isRefresh) {
        setRefreshing(true)
      } else {
        setLoading(true)
      }
      setError(null)
      
      const [teams, tasks, agents] = await Promise.all([
        teamService.getAll().catch(() => []),
        taskService.getAll().catch(() => []),
        agentService.getAll().catch(() => []),
      ])
      
      setData({ teams, tasks, agents })
      setLastRefreshed(new Date())
    } catch (err) {
      const message = err instanceof Error ? err.message : '加载数据失败'
      setError(message)
    } finally {
      setLoading(false)
      setRefreshing(false)
    }
  }, [])

  // 初始加载
  useEffect(() => {
    loadData()
  }, [loadData])

  // 自动刷新
  useEffect(() => {
    if (!autoRefresh) return
    
    const interval = setInterval(() => {
      loadData(true)
    }, 30000) // 30 秒刷新一次
    
    return () => clearInterval(interval)
  }, [autoRefresh, loadData])

  // 统计数据
  const stats = useMemo(() => {
    const { teams, tasks, agents } = data

    const pendingTasks = tasks.filter(t => t.status === 'pending').length
    const processingTasks = tasks.filter(t => t.status === 'processing').length
    const completedTasks = tasks.filter(t => t.status === 'completed').length
    const failedTasks = tasks.filter(t => t.status === 'failed').length

    const activeTeams = teams.filter(t => t.status === 'active').length
    const activeAgents = agents.filter(a => a.isActive).length

    const totalCost = tasks.reduce((sum, t) => sum + (t.cost || 0), 0)

    const successRate = tasks.length > 0
      ? (completedTasks / tasks.filter(t =>
          t.status === 'completed' || t.status === 'failed'
        ).length || 1) * 100
      : 0

    // 计算趋势（与之前相比）
    const taskTrend = tasks.length > 0 ? 'up' : 'stable'
    const successTrend = successRate >= 80 ? 'up' : successRate >= 50 ? 'stable' : 'down'

    return {
      totalTeams: teams.length,
      activeTeams,
      totalTasks: tasks.length,
      pendingTasks,
      processingTasks,
      completedTasks,
      failedTasks,
      totalAgents: agents.length,
      activeAgents,
      totalCost,
      successRate,
      taskTrend,
      successTrend,
    }
  }, [data])

  // 最近任务
  const recentTasks = useMemo(() => {
    return data.tasks
      .sort((a, b) => new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime())
      .slice(0, 5)
  }, [data.tasks])

  // 活跃团队
  const activeTeamsList = useMemo(() => {
    return data.teams
      .filter(t => t.status === 'active')
      .slice(0, 5)
  }, [data.teams])

  // 获取状态 Chip
  const getStatusChip = (status: string) => {
    const config: Record<string, { label: string; color: 'success' | 'info' | 'warning' | 'error' | 'default' }> = {
      pending: { label: '待处理', color: 'default' },
      processing: { label: '处理中', color: 'info' },
      completed: { label: '已完成', color: 'success' },
      failed: { label: '失败', color: 'error' },
      cancelled: { label: '已取消', color: 'warning' },
    }
    const { label, color } = config[status] || { label: status, color: 'default' as const }
    return (
      <Chip
        label={label}
        size="small"
        color={color}
        variant="outlined"
        sx={{
          fontWeight: 500,
          borderRadius: 1,
        }}
      />
    )
  }

  // 刷新处理
  const handleRefresh = () => {
    loadData(true)
  }

  // 如果正在加载，显示骨架屏
  if (loading) {
    return (
      <Box>
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
          <Skeleton variant="text" width={120} height={48} />
          <Skeleton variant="rectangular" width={180} height={40} />
        </Box>
        <Grid container spacing={3} sx={{ mb: 4 }}>
          {statCardConfig.map((config) => (
            <Grid item xs={12} sm={6} md={3} key={config.id}>
              <StatCardSkeleton />
            </Grid>
          ))}
        </Grid>
        <Grid container spacing={3}>
          <Grid item xs={12} md={6}>
            <Paper sx={{ p: 3, borderRadius: 3 }}>
              <Skeleton variant="text" width={150} height={32} sx={{ mb: 2 }} />
              <ListSkeleton count={4} />
            </Paper>
          </Grid>
          <Grid item xs={12} md={6}>
            <Paper sx={{ p: 3, borderRadius: 3 }}>
              <Skeleton variant="text" width={120} height={32} sx={{ mb: 2 }} />
              <ListSkeleton count={4} />
            </Paper>
          </Grid>
        </Grid>
      </Box>
    )
  }

  return (
    <motion.div
      initial="hidden"
      animate="visible"
      variants={containerVariants}
    >
      {/* 页面标题栏 */}
      <Box
        sx={{
          display: 'flex',
          justifyContent: 'space-between',
          alignItems: 'center',
          mb: 4,
          flexWrap: 'wrap',
          gap: 2,
        }}
      >
        <Box>
          <Typography variant="h4" component="h1" sx={{ fontWeight: 700, mb: 0.5 }}>
            仪表盘
          </Typography>
          <Typography variant="body2" color="text.secondary">
            最后更新：{lastRefreshed.toLocaleTimeString('zh-CN')}
          </Typography>
        </Box>
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
          <FormControlLabel
            control={
              <Switch
                checked={autoRefresh}
                onChange={(e) => setAutoRefresh(e.target.checked)}
                size="small"
                icon={<AutoRefreshIcon />}
                checkedIcon={<AutoRefreshIcon />}
              />
            }
            label="自动刷新"
            sx={{ mr: 0 }}
          />
          <Tooltip title="刷新数据">
            <span>
              <IconButton onClick={handleRefresh} disabled={refreshing}>
                <RefreshIcon sx={{ animation: refreshing ? 'spin 1s linear infinite' : 'none' }} />
              </IconButton>
            </span>
          </Tooltip>
          <Button
            component={RouterLink}
            to="/metrics"
            variant="outlined"
            endIcon={<ArrowForwardIcon />}
            sx={{ borderRadius: 2 }}
          >
            查看详细报告
          </Button>
        </Box>
      </Box>

      {/* 错误提示 */}
      {error && (
        <motion.div variants={itemVariants}>
          <Alert severity="error" sx={{ mb: 3, borderRadius: 2 }} onClose={() => setError(null)}>
            {error}
          </Alert>
        </motion.div>
      )}

      {/* 统计卡片 */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        {statCardConfig.map((config, index) => {
          const statKey = config.id === 'teams' ? 'totalTeams' :
                         config.id === 'tasks' ? 'totalTasks' :
                         config.id === 'success' ? 'successRate' : 'totalAgents' as keyof typeof stats
          const value = stats[statKey]
          const activeKey = config.id === 'teams' ? 'activeTeams' :
                           config.id === 'tasks' ? 'processingTasks' :
                           config.id === 'agents' ? 'activeAgents' : null
          const activeValue = activeKey ? stats[activeKey as keyof typeof stats] : null
          const trend = config.id === 'tasks' ? stats.taskTrend :
                       config.id === 'success' ? stats.successTrend : 'stable'

          return (
            <Grid item xs={12} sm={6} md={3} key={config.id}>
              <motion.div variants={itemVariants}>
                <Card
                  sx={{
                    borderRadius: 3,
                    height: '100%',
                    transition: 'all 0.3s cubic-bezier(0.4, 0, 0.2, 1)',
                    '&:hover': {
                      transform: 'translateY(-4px)',
                      boxShadow: 6,
                    },
                  }}
                >
                  <CardContent>
                    <Box sx={{ display: 'flex', alignItems: 'flex-start', justifyContent: 'space-between' }}>
                      <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                        <Avatar
                          sx={{
                            bgcolor: config.avatarBgColor,
                            color: config.avatarColor,
                            width: 56,
                            height: 56,
                          }}
                        >
                          {config.icon}
                        </Avatar>
                        <Box>
                          <Typography color="text.secondary" variant="body2" sx={{ mb: 0.5 }}>
                            {config.title}
                          </Typography>
                          <Typography variant="h4" sx={{ fontWeight: 700 }}>
                            {config.isPercentage ? `${Number(value).toFixed(1)}%` : value}
                          </Typography>
                        </Box>
                      </Box>
                      {trend && (
                        <Box
                          sx={{
                            display: 'flex',
                            alignItems: 'center',
                            gap: 0.5,
                            color: trend === 'up' ? 'success.main' : trend === 'down' ? 'error.main' : 'text.disabled',
                          }}
                        >
                          {trend === 'up' ? (
                            <TrendingUpIcon fontSize="small" />
                          ) : trend === 'down' ? (
                            <TrendingDownIcon fontSize="small" />
                          ) : null}
                        </Box>
                      )}
                    </Box>
                    {activeValue !== null && (
                      <Box sx={{ mt: 2, display: 'flex', alignItems: 'center', gap: 1 }}>
                        <Chip
                          label={`${activeValue} ${config.trendLabel}`}
                          size="small"
                          sx={{
                            bgcolor: 'action.hover',
                            fontWeight: 500,
                            borderRadius: 1,
                          }}
                        />
                      </Box>
                    )}
                    {config.id === 'success' && (
                      <Box sx={{ mt: 2, display: 'flex', alignItems: 'center', gap: 0.5 }}>
                        <TrendingUpIcon fontSize="small" color="success" />
                        <Typography variant="caption" color="success.main" sx={{ fontWeight: 600 }}>
                          {stats.successTrend === 'up' ? '表现优秀' : stats.successTrend === 'stable' ? '保持稳定' : '需要关注'}
                        </Typography>
                      </Box>
                    )}
                  </CardContent>
                </Card>
              </motion.div>
            </Grid>
          )
        })}
      </Grid>

      {/* 内容网格 */}
      <Grid container spacing={3}>
        {/* 任务状态分布 */}
        <Grid item xs={12} md={6}>
          <motion.div variants={itemVariants}>
            <Paper sx={{ p: 3, borderRadius: 3, height: '100%' }}>
              <Typography variant="h6" sx={{ mb: 3, fontWeight: 600 }}>
                任务状态分布
              </Typography>

              <Box sx={{ mb: 3 }}>
                {[
                  { label: '待处理', value: stats.pendingTasks, color: 'grey.400' },
                  { label: '处理中', value: stats.processingTasks, color: 'info.main' },
                  { label: '已完成', value: stats.completedTasks, color: 'success.main' },
                  { label: '失败', value: stats.failedTasks, color: 'error.main' },
                ].map((item) => (
                  <Box key={item.label} sx={{ mb: 2 }}>
                    <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 0.5 }}>
                      <Typography variant="body2" color="text.secondary">
                        {item.label}
                      </Typography>
                      <Typography variant="body2" fontWeight={600}>
                        {item.value}
                      </Typography>
                    </Box>
                    <LinearProgress
                      variant="determinate"
                      value={stats.totalTasks > 0 ? (item.value / stats.totalTasks) * 100 : 0}
                      sx={{
                        height: 8,
                        borderRadius: 4,
                        bgcolor: 'grey.100',
                        '& .MuiLinearProgress-bar': {
                          borderRadius: 4,
                          bgcolor: item.color,
                        },
                      }}
                    />
                  </Box>
                ))}
              </Box>

              <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap' }}>
                <Chip
                  label={`待处理：${stats.pendingTasks}`}
                  size="small"
                  color="default"
                  variant="outlined"
                />
                <Chip
                  label={`处理中：${stats.processingTasks}`}
                  size="small"
                  color="info"
                  variant="outlined"
                />
                <Chip
                  label={`已完成：${stats.completedTasks}`}
                  size="small"
                  color="success"
                  variant="outlined"
                />
                <Chip
                  label={`失败：${stats.failedTasks}`}
                  size="small"
                  color="error"
                  variant="outlined"
                />
              </Box>
            </Paper>
          </motion.div>
        </Grid>

        {/* 最近任务 */}
        <Grid item xs={12} md={6}>
          <motion.div variants={itemVariants}>
            <Paper sx={{ p: 3, borderRadius: 3, height: '100%' }}>
              <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
                <Typography variant="h6" sx={{ fontWeight: 600 }}>
                  最近任务
                </Typography>
                <Link
                  component={RouterLink}
                  to="/tasks"
                  variant="body2"
                  sx={{ fontWeight: 500 }}
                >
                  查看全部
                </Link>
              </Box>

              {recentTasks.length > 0 ? (
                <List sx={{ p: 0 }}>
                  {recentTasks.map((task, index) => (
                    <ListItem
                      key={task.id}
                      sx={{
                        px: 0,
                        py: 1.5,
                        borderBottom: index < recentTasks.length - 1 ? 1 : 0,
                        borderColor: 'divider',
                        '&:last-child': { borderBottom: 'none' },
                      }}
                    >
                      <ListItemText
                        primary={task.title}
                        secondary={
                          <Box sx={{ display: 'flex', gap: 1, mt: 0.5, alignItems: 'center' }}>
                            {getStatusChip(task.status)}
                            <Typography variant="caption" color="text.secondary">
                              {new Date(task.createdAt).toLocaleDateString('zh-CN')}
                            </Typography>
                          </Box>
                        }
                      />
                    </ListItem>
                  ))}
                </List>
              ) : (
                <Box sx={{ py: 6, textAlign: 'center' }}>
                  <EmptyState
                    title="暂无任务"
                    description="创建您的第一个任务开始使用吧！"
                    primaryAction={{
                      label: '创建任务',
                      onClick: () => navigate('/tasks'),
                    }}
                  />
                </Box>
              )}
            </Paper>
          </motion.div>
        </Grid>

        {/* 活跃团队 */}
        <Grid item xs={12} md={6}>
          <motion.div variants={itemVariants}>
            <Paper sx={{ p: 3, borderRadius: 3, height: '100%' }}>
              <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
                <Typography variant="h6" sx={{ fontWeight: 600 }}>
                  活跃团队
                </Typography>
                <Link
                  component={RouterLink}
                  to="/teams"
                  variant="body2"
                  sx={{ fontWeight: 500 }}
                >
                  查看全部
                </Link>
              </Box>

              {activeTeamsList.length > 0 ? (
                <List sx={{ p: 0 }}>
                  {activeTeamsList.map((team, index) => (
                    <ListItem
                      key={team.id}
                      sx={{
                        px: 0,
                        py: 1.5,
                        borderBottom: index < activeTeamsList.length - 1 ? 1 : 0,
                        borderColor: 'divider',
                        '&:last-child': { borderBottom: 'none' },
                      }}
                    >
                      <ListItemAvatar>
                        <Avatar
                          sx={{
                            bgcolor: 'primary.light',
                            color: 'primary.main',
                          }}
                        >
                          <GroupsIcon />
                        </Avatar>
                      </ListItemAvatar>
                      <ListItemText
                        primary={team.name}
                        secondary={team.description || '暂无描述'}
                      />
                      <Chip
                        label={team.workflowType === 'sequential' ? '顺序' : team.workflowType === 'parallel' ? '并行' : '自定义'}
                        size="small"
                        variant="outlined"
                        sx={{ borderRadius: 1 }}
                      />
                    </ListItem>
                  ))}
                </List>
              ) : (
                <Box sx={{ py: 6, textAlign: 'center' }}>
                  <EmptyState
                    title="暂无活跃团队"
                    description="创建您的第一个团队开始协作吧！"
                    primaryAction={{
                      label: '创建团队',
                      onClick: () => navigate('/teams'),
                    }}
                  />
                </Box>
              )}
            </Paper>
          </motion.div>
        </Grid>

        {/* 快速操作 */}
        <Grid item xs={12} md={6}>
          <motion.div variants={itemVariants}>
            <Paper sx={{ p: 3, borderRadius: 3, height: '100%' }}>
              <Typography variant="h6" sx={{ mb: 3, fontWeight: 600 }}>
                快速操作
              </Typography>
              <Grid container spacing={2}>
                {[
                  { label: '创建团队', icon: <GroupsIcon />, path: '/teams' },
                  { label: '创建任务', icon: <TaskIcon />, path: '/tasks' },
                  { label: '管理 Agent', icon: <SmartToyIcon />, path: '/agents' },
                  { label: 'LLM 配置', icon: <ErrorIcon />, path: '/llm-providers' },
                ].map((action) => (
                  <Grid item xs={6} key={action.label}>
                    <Button
                      component={RouterLink}
                      to={action.path}
                      variant="outlined"
                      fullWidth
                      startIcon={action.icon}
                      sx={{
                        py: 1.5,
                        borderRadius: 2,
                        justifyContent: 'flex-start',
                      }}
                    >
                      {action.label}
                    </Button>
                  </Grid>
                ))}
              </Grid>
            </Paper>
          </motion.div>
        </Grid>

        {/* 统计图表 */}
        <Grid item xs={12}>
          <motion.div variants={itemVariants}>
            <TeamStatsChart
              stats={{
                totalTasks: stats.totalTasks,
                completedTasks: stats.completedTasks,
                failedTasks: stats.failedTasks,
                pendingTasks: stats.pendingTasks,
                processingTasks: stats.processingTasks,
                totalCost: stats.totalCost,
                avgDuration: 0,
              }}
              height={350}
            />
          </motion.div>
        </Grid>
      </Grid>
    </motion.div>
  )
}
