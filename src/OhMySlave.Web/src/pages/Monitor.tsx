import { useState, useEffect, useCallback, useMemo, useRef } from 'react'
import {
  Box,
  Typography,
  Grid,
  Paper,
  Card,
  CardContent,
  Chip,
  LinearProgress,
  Alert,
  IconButton,
  Tooltip,
  List,
  ListItem,
  ListItemText,
  ListItemAvatar,
  Avatar,
  Badge as MuiBadge,
  Switch,
  FormControlLabel,
  Skeleton,
} from '@mui/material'
import RefreshIcon from '@mui/icons-material/Refresh'
import PlayCircleIcon from '@mui/icons-material/PlayCircle'
import PauseCircleIcon from '@mui/icons-material/PauseCircle'
import CheckCircleIcon from '@mui/icons-material/CheckCircle'
import ErrorIcon from '@mui/icons-material/Error'
import PendingIcon from '@mui/icons-material/Pending'
import AutoModeIcon from '@mui/icons-material/AutoMode'
import GroupsIcon from '@mui/icons-material/Groups'
import SmartToyIcon from '@mui/icons-material/SmartToy'
import { taskService } from '../services/tasks'
import { teamService } from '../services/teams'
import type { AgentTask, AgentTeam } from '../types'

const REFRESH_INTERVAL = 5000 // 5 秒刷新一次

const statusConfig: Record<string, { color: 'success' | 'info' | 'warning' | 'error' | 'default'; icon: React.ReactNode }> = {
  pending: { color: 'default', icon: <PendingIcon /> },
  processing: { color: 'info', icon: <PlayCircleIcon /> },
  completed: { color: 'success', icon: <CheckCircleIcon /> },
  failed: { color: 'error', icon: <ErrorIcon /> },
  cancelled: { color: 'warning', icon: <PauseCircleIcon /> },
}

export default function Monitor() {
  const [tasks, setTasks] = useState<AgentTask[]>([])
  const [teams, setTeams] = useState<AgentTeam[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [autoRefresh, setAutoRefresh] = useState(true)
  const [lastUpdated, setLastUpdated] = useState<Date>(new Date())

  const intervalRef = useRef<ReturnType<typeof setInterval> | null>(null)

  const loadData = useCallback(async () => {
    try {
      setError(null)
      const [tasksData, teamsData] = await Promise.all([
        taskService.getAll().catch(() => [] as AgentTask[]),
        teamService.getAll().catch(() => [] as AgentTeam[]),
      ])
      setTasks(tasksData)
      setTeams(teamsData)
      setLastUpdated(new Date())
    } catch (err) {
      const message = err instanceof Error ? err.message : '加载监控数据失败'
      setError(message)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadData()
  }, [loadData])

  // 自动刷新
  useEffect(() => {
    if (autoRefresh && !loading) {
      intervalRef.current = setInterval(() => {
        loadData()
      }, REFRESH_INTERVAL)
    }

    return () => {
      if (intervalRef.current) {
        clearInterval(intervalRef.current)
      }
    }
  }, [autoRefresh, loading, loadData])

  const handleRefresh = () => {
    setLoading(true)
    loadData()
  }

  // 实时任务（处理中和待处理）
  const liveTasks = useMemo(() => {
    return tasks
      .filter(t => t.status === 'processing' || t.status === 'pending')
      .sort((a, b) => {
        // 处理中的任务排在前面
        if (a.status === 'processing' && b.status !== 'processing') return -1
        if (a.status !== 'processing' && b.status === 'processing') return 1
        // 然后按创建时间排序
        return new Date(b.createdAt).getTime() - new Date(a.createdAt).getTime()
      })
  }, [tasks])

  // 最近完成的任务
  const recentTasks = useMemo(() => {
    return tasks
      .filter(t => t.status === 'completed' || t.status === 'failed')
      .sort((a, b) => new Date(b.completedAt || b.createdAt).getTime() - new Date(a.completedAt || a.createdAt).getTime())
      .slice(0, 10)
  }, [tasks])

  // 活跃团队
  const activeTeams = useMemo(() => {
    const teamTaskCount = new Map<string, number>()
    
    tasks.forEach(task => {
      if (task.status === 'processing') {
        teamTaskCount.set(task.teamId, (teamTaskCount.get(task.teamId) || 0) + 1)
      }
    })

    return teams
      .map(team => ({
        ...team,
        processingCount: teamTaskCount.get(team.id) || 0,
      }))
      .filter(team => team.processingCount > 0 || team.status === 'active')
      .sort((a, b) => b.processingCount - a.processingCount)
      .slice(0, 10)
  }, [tasks, teams])

  // 统计信息
  const stats = useMemo(() => {
    const processing = tasks.filter(t => t.status === 'processing').length
    const pending = tasks.filter(t => t.status === 'pending').length
    const completedToday = tasks.filter(t => {
      if (t.status !== 'completed' || !t.completedAt) return false
      const today = new Date()
      const completed = new Date(t.completedAt)
      return completed.toDateString() === today.toDateString()
    }).length
    const failedToday = tasks.filter(t => {
      if (t.status !== 'failed' || !t.completedAt) return false
      const today = new Date()
      const completed = new Date(t.completedAt)
      return completed.toDateString() === today.toDateString()
    }).length

    return { processing, pending, completedToday, failedToday }
  }, [tasks])

  const formatTime = (dateString?: string) => {
    if (!dateString) return '-'
    const date = new Date(dateString)
    const now = new Date()
    const diff = now.getTime() - date.getTime()
    
    if (diff < 60000) return '刚刚'
    if (diff < 3600000) return `${Math.floor(diff / 60000)}分钟前`
    if (diff < 86400000) return `${Math.floor(diff / 3600000)}小时前`
    return date.toLocaleString('zh-CN')
  }

  const formatDuration = (ms: number) => {
    if (ms < 1000) return `${ms}ms`
    if (ms < 60000) return `${(ms / 1000).toFixed(1)}s`
    return `${Math.floor(ms / 60000)}m ${Math.floor((ms % 60000) / 1000)}s`
  }

  const getTeamName = (teamId: string) => {
    return teams.find(t => t.id === teamId)?.name || '未知团队'
  }

  return (
    <Box>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Box>
          <Typography variant="h4" component="h1">
            实时监控
          </Typography>
          <Typography variant="body2" color="text.secondary">
            最后更新：{lastUpdated.toLocaleTimeString('zh-CN')}
          </Typography>
        </Box>
        <Box sx={{ display: 'flex', gap: 1, alignItems: 'center' }}>
          <FormControlLabel
            control={
              <Switch
                checked={autoRefresh}
                onChange={(e) => setAutoRefresh(e.target.checked)}
                color="primary"
                icon={<AutoModeIcon />}
                checkedIcon={<AutoModeIcon />}
              />
            }
            label="自动刷新"
          />
          <Tooltip title="刷新">
            <span>
              <IconButton onClick={handleRefresh} disabled={loading}>
                <RefreshIcon />
              </IconButton>
            </span>
          </Tooltip>
        </Box>
      </Box>

      {error && (
        <Alert severity="error" sx={{ mb: 3 }}>
          {error}
        </Alert>
      )}

      {/* 实时统计卡片 */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Card sx={{ bgcolor: 'info.lighter' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                <Avatar sx={{ bgcolor: 'info.main' }}>
                  <PlayCircleIcon />
                </Avatar>
                <Box>
                  <Typography color="text.secondary" variant="body2">
                    处理中
                  </Typography>
                  <Typography variant="h4">{stats.processing}</Typography>
                </Box>
              </Box>
              {loading && <LinearProgress sx={{ mt: 2 }} />}
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card sx={{ bgcolor: 'grey.100' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                <Avatar sx={{ bgcolor: 'grey.500' }}>
                  <PendingIcon />
                </Avatar>
                <Box>
                  <Typography color="text.secondary" variant="body2">
                    待处理
                  </Typography>
                  <Typography variant="h4">{stats.pending}</Typography>
                </Box>
              </Box>
              {loading && <LinearProgress sx={{ mt: 2 }} />}
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card sx={{ bgcolor: 'success.lighter' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                <Avatar sx={{ bgcolor: 'success.main' }}>
                  <CheckCircleIcon />
                </Avatar>
                <Box>
                  <Typography color="text.secondary" variant="body2">
                    今日完成
                  </Typography>
                  <Typography variant="h4">{stats.completedToday}</Typography>
                </Box>
              </Box>
              {loading && <LinearProgress sx={{ mt: 2 }} />}
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card sx={{ bgcolor: 'error.lighter' }}>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                <Avatar sx={{ bgcolor: 'error.main' }}>
                  <ErrorIcon />
                </Avatar>
                <Box>
                  <Typography color="text.secondary" variant="body2">
                    今日失败
                  </Typography>
                  <Typography variant="h4">{stats.failedToday}</Typography>
                </Box>
              </Box>
              {loading && <LinearProgress sx={{ mt: 2 }} />}
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      <Grid container spacing={3}>
        {/* 实时任务列表 */}
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3, height: 'calc(100vh - 350px)', minHeight: 400, overflow: 'auto' }}>
            <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
              <Typography variant="h6">
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                  <PlayCircleIcon color="info" />
                  实时任务
                </Box>
              </Typography>
              <MuiBadge badgeContent={liveTasks.length} color="info">
                <GroupsIcon />
              </MuiBadge>
            </Box>

            {loading ? (
              <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
                {[1, 2, 3].map((i) => (
                  <Skeleton key={i} variant="rectangular" height={80} />
                ))}
              </Box>
            ) : liveTasks.length > 0 ? (
              <List>
                {liveTasks.map((task) => {
                  const config = statusConfig[task.status] || statusConfig.pending
                  return (
                    <ListItem
                      key={task.id}
                      sx={{
                        mb: 1,
                        borderRadius: 1,
                        bgcolor: task.status === 'processing' ? 'info.lighter' : 'grey.50',
                        border: '1px solid',
                        borderColor: task.status === 'processing' ? 'info.light' : 'grey.200',
                      }}
                    >
                      <ListItemAvatar>
                        <Avatar sx={{ bgcolor: config.color + '.main' }}>
                          {config.icon}
                        </Avatar>
                      </ListItemAvatar>
                      <ListItemText
                        primary={
                          <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                            <Typography variant="body1" fontWeight="medium">
                              {task.title}
                            </Typography>
                            <Chip
                              label={task.status === 'processing' ? '处理中' : '待处理'}
                              size="small"
                              color={config.color}
                              variant="outlined"
                            />
                          </Box>
                        }
                        secondary={
                          <Box>
                            <Typography variant="body2" color="text.secondary">
                              {getTeamName(task.teamId)}
                            </Typography>
                            <Typography variant="caption" color="text.secondary">
                              创建于 {formatTime(task.createdAt)}
                              {task.status === 'processing' && task.startedAt && (
                                <span> · 已运行 {formatDuration(Date.now() - new Date(task.startedAt).getTime())}</span>
                              )}
                            </Typography>
                          </Box>
                        }
                      />
                    </ListItem>
                  )
                })}
              </List>
            ) : (
              <Box sx={{ textAlign: 'center', py: 8 }}>
                <PlayCircleIcon sx={{ fontSize: 48, color: 'text.disabled', mb: 2 }} />
                <Typography color="text.secondary">暂无实时任务</Typography>
              </Box>
            )}
          </Paper>
        </Grid>

        {/* 活跃团队 */}
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3, height: 'calc(100vh - 350px)', minHeight: 400, overflow: 'auto' }}>
            <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 2 }}>
              <Typography variant="h6">
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                  <GroupsIcon color="primary" />
                  活跃团队
                </Box>
              </Typography>
              <MuiBadge badgeContent={activeTeams.length} color="primary">
                <SmartToyIcon />
              </MuiBadge>
            </Box>

            {loading ? (
              <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
                {[1, 2, 3].map((i) => (
                  <Skeleton key={i} variant="rectangular" height={60} />
                ))}
              </Box>
            ) : activeTeams.length > 0 ? (
              <List>
                {activeTeams.map((team) => (
                  <ListItem
                    key={team.id}
                    sx={{
                      mb: 1,
                      borderRadius: 1,
                      bgcolor: team.processingCount > 0 ? 'primary.lighter' : 'grey.50',
                      border: '1px solid',
                      borderColor: team.processingCount > 0 ? 'primary.light' : 'grey.200',
                    }}
                  >
                    <ListItemAvatar>
                      <Avatar sx={{ bgcolor: team.processingCount > 0 ? 'primary.main' : 'grey.400' }}>
                        <GroupsIcon />
                      </Avatar>
                    </ListItemAvatar>
                    <ListItemText
                      primary={
                        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                          <Typography variant="body1" fontWeight="medium">
                            {team.name}
                          </Typography>
                          {team.processingCount > 0 ? (
                            <Chip
                              label={`${team.processingCount} 个任务`}
                              size="small"
                              color="primary"
                              variant="outlined"
                            />
                          ) : (
                            <Chip
                              label="空闲"
                              size="small"
                              color="default"
                              variant="outlined"
                            />
                          )}
                        </Box>
                      }
                      secondary={
                        <Typography variant="body2" color="text.secondary">
                          {team.description || '暂无描述'}
                        </Typography>
                      }
                    />
                  </ListItem>
                ))}
              </List>
            ) : (
              <Box sx={{ textAlign: 'center', py: 8 }}>
                <GroupsIcon sx={{ fontSize: 48, color: 'text.disabled', mb: 2 }} />
                <Typography color="text.secondary">暂无活跃团队</Typography>
              </Box>
            )}
          </Paper>
        </Grid>

        {/* 最近完成的任务 */}
        <Grid item xs={12}>
          <Paper sx={{ p: 3 }}>
            <Typography variant="h6" sx={{ mb: 2 }}>
              最近完成的任务
            </Typography>
            {loading ? (
              <Box sx={{ display: 'flex', flexDirection: 'column', gap: 1 }}>
                {[1, 2, 3, 4, 5].map((i) => (
                  <Skeleton key={i} variant="rectangular" height={50} />
                ))}
              </Box>
            ) : recentTasks.length > 0 ? (
              <List>
                {recentTasks.map((task) => {
                  const config = statusConfig[task.status] || statusConfig.pending
                  return (
                    <ListItem
                      key={task.id}
                      sx={{
                        py: 1,
                        borderBottom: '1px solid',
                        borderColor: 'grey.100',
                      }}
                    >
                      <ListItemAvatar>
                        <Avatar sx={{ bgcolor: config.color + '.light', color: config.color + '.main' }}>
                          {config.icon}
                        </Avatar>
                      </ListItemAvatar>
                      <ListItemText
                        primary={task.title}
                        secondary={
                          <Box sx={{ display: 'flex', gap: 2 }}>
                            <Typography variant="caption" color="text.secondary">
                              {getTeamName(task.teamId)}
                            </Typography>
                            <Typography variant="caption" color="text.secondary">
                              耗时：{formatDuration(task.cost)}
                            </Typography>
                            <Typography variant="caption" color="text.secondary">
                              {formatTime(task.completedAt || task.createdAt)}
                            </Typography>
                          </Box>
                        }
                      />
                      <Chip
                        label={task.status === 'completed' ? '已完成' : '失败'}
                        size="small"
                        color={config.color}
                      />
                    </ListItem>
                  )
                })}
              </List>
            ) : (
              <Box sx={{ textAlign: 'center', py: 4 }}>
                <Typography color="text.secondary">暂无完成的任务</Typography>
              </Box>
            )}
          </Paper>
        </Grid>
      </Grid>
    </Box>
  )
}
