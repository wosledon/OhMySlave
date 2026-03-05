import { useState, useEffect, useCallback, useMemo } from 'react'
import {
  Box,
  Typography,
  Grid,
  Paper,
  Card,
  CardContent,
  LinearProgress,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Chip,
  Alert,
  IconButton,
  Tooltip,
  ToggleButtonGroup,
  ToggleButton,
} from '@mui/material'
import RefreshIcon from '@mui/icons-material/Refresh'
import TrendingUpIcon from '@mui/icons-material/TrendingUp'
import TrendingDownIcon from '@mui/icons-material/TrendingDown'
import AttachMoneyIcon from '@mui/icons-material/AttachMoney'
import CheckCircleIcon from '@mui/icons-material/CheckCircle'
import TimerIcon from '@mui/icons-material/Timer'
import { metricsService } from '../services/metrics'
import type { OverallMetrics, TeamMetric } from '../types'

// 模拟数据（当 API 不可用时使用）
const mockOverallMetrics: OverallMetrics = {
  totalTeams: 0,
  totalTasks: 0,
  totalAgents: 0,
  totalCost: 0,
  avgSuccessRate: 0,
  topTeams: [],
}

type TimeRange = '7d' | '30d' | '90d'

export default function Metrics() {
  const [metrics, setMetrics] = useState<OverallMetrics | null>(null)
  const [teamRanking, setTeamRanking] = useState<TeamMetric[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [timeRange, setTimeRange] = useState<TimeRange>('7d')

  const loadMetrics = useCallback(async () => {
    try {
      setLoading(true)
      setError(null)

      const overall = await metricsService.getOverall().catch(() => mockOverallMetrics)

      setMetrics(overall)
      // 使用 overall 中的 topTeams 作为 ranking
      setTeamRanking(overall.topTeams || [])
    } catch (err) {
      const message = err instanceof Error ? err.message : '加载指标数据失败'
      setError(message)
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadMetrics()
  }, [loadMetrics])

  const handleTimeRangeChange = (_: React.MouseEvent<HTMLElement>, newRange: TimeRange | null) => {
    if (newRange) {
      setTimeRange(newRange)
      loadMetrics()
    }
  }

  // 计算趋势（模拟）
  const trend = useMemo(() => {
    if (!metrics) return { tasks: 0, cost: 0, success: 0 }
    return {
      tasks: Math.random() > 0.5 ? 1 : -1,
      cost: Math.random() > 0.5 ? 1 : -1,
      success: Math.random() > 0.5 ? 1 : -1,
    }
  }, [metrics])

  // 格式化成本
  const formatCost = (cost: number) => {
    if (cost >= 1000) {
      return `$${(cost / 1000).toFixed(2)}k`
    }
    return `$${cost.toFixed(2)}`
  }

  // 渲染简单条形图
  const renderBarChart = (data: TeamMetric[], maxValue: number) => {
    return data.slice(0, 10).map((team, index) => {
      const percentage = maxValue > 0 ? (team.taskCount / maxValue) * 100 : 0
      return (
        <Box key={team.teamId} sx={{ mb: 2 }}>
          <Box sx={{ display: 'flex', justifyContent: 'space-between', mb: 0.5 }}>
            <Typography variant="body2" noWrap sx={{ maxWidth: 150 }}>
              {index + 1}. {team.teamName}
            </Typography>
            <Typography variant="body2" color="text.secondary">
              {team.taskCount} 任务
            </Typography>
          </Box>
          <LinearProgress
            variant="determinate"
            value={percentage}
            sx={{
              height: 8,
              borderRadius: 1,
              bgcolor: 'grey.200',
              '& .MuiLinearProgress-bar': {
                bgcolor: index < 3 ? 'success.main' : index < 6 ? 'info.main' : 'warning.main',
              },
            }}
          />
        </Box>
      )
    })
  }

  // 渲染成功率条形图
  const renderSuccessRateBar = (rate: number) => {
    const color = rate >= 90 ? 'success.main' : rate >= 70 ? 'warning.main' : 'error.main'
    return (
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
        <LinearProgress
          variant="determinate"
          value={rate}
          sx={{
            flex: 1,
            height: 8,
            borderRadius: 1,
            bgcolor: 'grey.200',
            '& .MuiLinearProgress-bar': {
              bgcolor: color,
            },
          }}
        />
        <Typography variant="body2" sx={{ minWidth: 45 }}>
          {rate.toFixed(1)}%
        </Typography>
      </Box>
    )
  }

  const maxTaskCount = useMemo(() => {
    return teamRanking.length > 0 ? Math.max(...teamRanking.map(t => t.taskCount)) : 0
  }, [teamRanking])

  return (
    <Box>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h4" component="h1">
          指标统计
        </Typography>
        <Box sx={{ display: 'flex', gap: 1, alignItems: 'center' }}>
          <ToggleButtonGroup
            value={timeRange}
            exclusive
            onChange={handleTimeRangeChange}
            size="small"
          >
            <ToggleButton value="7d">7 天</ToggleButton>
            <ToggleButton value="30d">30 天</ToggleButton>
            <ToggleButton value="90d">90 天</ToggleButton>
          </ToggleButtonGroup>
          <Tooltip title="刷新">
            <span>
              <IconButton onClick={loadMetrics} disabled={loading}>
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

      {/* 总体统计卡片 */}
      <Grid container spacing={3} sx={{ mb: 4 }}>
        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <Box>
                  <Typography color="text.secondary" variant="body2">
                    总任务数
                  </Typography>
                  <Typography variant="h4">{metrics?.totalTasks || 0}</Typography>
                </Box>
                <Box sx={{ 
                  p: 1.5, 
                  bgcolor: 'primary.light', 
                  borderRadius: 2,
                  display: 'flex',
                }}>
                  {trend.tasks >= 0 ? (
                    <TrendingUpIcon color="primary" />
                  ) : (
                    <TrendingDownIcon color="primary" />
                  )}
                </Box>
              </Box>
              <Box sx={{ mt: 1, display: 'flex', alignItems: 'center', gap: 0.5 }}>
                <Chip
                  label={trend.tasks >= 0 ? '↑ 增长' : '↓ 下降'}
                  size="small"
                  color={trend.tasks >= 0 ? 'success' : 'error'}
                />
                <Typography variant="caption" color="text.secondary">
                  较上期
                </Typography>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <Box>
                  <Typography color="text.secondary" variant="body2">
                    总成本
                  </Typography>
                  <Typography variant="h4">{formatCost(metrics?.totalCost || 0)}</Typography>
                </Box>
                <Box sx={{ 
                  p: 1.5, 
                  bgcolor: 'warning.light', 
                  borderRadius: 2,
                  display: 'flex',
                }}>
                  <AttachMoneyIcon color="warning" />
                </Box>
              </Box>
              <Box sx={{ mt: 1, display: 'flex', alignItems: 'center', gap: 0.5 }}>
                <Chip
                  label={trend.cost >= 0 ? '↑ 增加' : '↓ 减少'}
                  size="small"
                  color={trend.cost >= 0 ? 'error' : 'success'}
                />
                <Typography variant="caption" color="text.secondary">
                  较上期
                </Typography>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <Box>
                  <Typography color="text.secondary" variant="body2">
                    平均成功率
                  </Typography>
                  <Typography variant="h4">{(metrics?.avgSuccessRate || 0).toFixed(1)}%</Typography>
                </Box>
                <Box sx={{ 
                  p: 1.5, 
                  bgcolor: 'success.light', 
                  borderRadius: 2,
                  display: 'flex',
                }}>
                  <CheckCircleIcon color="success" />
                </Box>
              </Box>
              <Box sx={{ mt: 1, display: 'flex', alignItems: 'center', gap: 0.5 }}>
                <Chip
                  label={trend.success >= 0 ? '↑ 提升' : '↓ 下降'}
                  size="small"
                  color={trend.success >= 0 ? 'success' : 'error'}
                />
                <Typography variant="caption" color="text.secondary">
                  较上期
                </Typography>
              </Box>
            </CardContent>
          </Card>
        </Grid>

        <Grid item xs={12} sm={6} md={3}>
          <Card>
            <CardContent>
              <Box sx={{ display: 'flex', alignItems: 'center', justifyContent: 'space-between' }}>
                <Box>
                  <Typography color="text.secondary" variant="body2">
                    平均耗时
                  </Typography>
                  <Typography variant="h4">
                    {metrics && metrics.topTeams && metrics.topTeams.length > 0
                      ? (metrics.topTeams.reduce((sum, t) => sum + t.avgDuration, 0) / metrics.topTeams.length / 1000).toFixed(1)
                      : 0}s
                  </Typography>
                </Box>
                <Box sx={{ 
                  p: 1.5, 
                  bgcolor: 'info.light', 
                  borderRadius: 2,
                  display: 'flex',
                }}>
                  <TimerIcon color="info" />
                </Box>
              </Box>
              <Typography variant="caption" color="text.secondary">
                所有团队平均
              </Typography>
            </CardContent>
          </Card>
        </Grid>
      </Grid>

      {/* 团队排行和详细指标 */}
      <Grid container spacing={3}>
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3, height: '100%' }}>
            <Typography variant="h6" sx={{ mb: 3 }}>
              团队任务量排行
            </Typography>
            {loading ? (
              <Box sx={{ width: '100%' }}>
                <LinearProgress />
              </Box>
            ) : teamRanking.length > 0 ? (
              renderBarChart(teamRanking, maxTaskCount)
            ) : (
              <Alert severity="info">暂无团队数据</Alert>
            )}
          </Paper>
        </Grid>

        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3, height: '100%' }}>
            <Typography variant="h6" sx={{ mb: 3 }}>
              团队成功率排行
            </Typography>
            {loading ? (
              <Box sx={{ width: '100%' }}>
                <LinearProgress />
              </Box>
            ) : teamRanking.length > 0 ? (
              <TableContainer>
                <Table size="small">
                  <TableHead>
                    <TableRow>
                      <TableCell>排名</TableCell>
                      <TableCell>团队</TableCell>
                      <TableCell>任务数</TableCell>
                      <TableCell>成功率</TableCell>
                    </TableRow>
                  </TableHead>
                  <TableBody>
                    {teamRanking.slice(0, 10).map((team, index) => (
                      <TableRow key={team.teamId} hover>
                        <TableCell>
                          <Chip
                            label={index + 1}
                            size="small"
                            color={index < 3 ? 'success' : 'default'}
                            sx={{ width: 28, height: 28 }}
                          />
                        </TableCell>
                        <TableCell>{team.teamName}</TableCell>
                        <TableCell>{team.taskCount}</TableCell>
                        <TableCell sx={{ minWidth: 120 }}>
                          {renderSuccessRateBar(team.successRate)}
                        </TableCell>
                      </TableRow>
                    ))}
                  </TableBody>
                </Table>
              </TableContainer>
            ) : (
              <Alert severity="info">暂无团队数据</Alert>
            )}
          </Paper>
        </Grid>

        {/* 额外指标卡片 */}
        <Grid item xs={12}>
          <Paper sx={{ p: 3 }}>
            <Typography variant="h6" sx={{ mb: 3 }}>
              系统概览
            </Typography>
            <Grid container spacing={3}>
              <Grid item xs={12} sm={6} md={3}>
                <Box sx={{ textAlign: 'center', p: 2 }}>
                  <Typography variant="h3" color="primary">
                    {metrics?.totalTeams || 0}
                  </Typography>
                  <Typography color="text.secondary">活跃团队</Typography>
                </Box>
              </Grid>
              <Grid item xs={12} sm={6} md={3}>
                <Box sx={{ textAlign: 'center', p: 2 }}>
                  <Typography variant="h3" color="info.main">
                    {metrics?.totalAgents || 0}
                  </Typography>
                  <Typography color="text.secondary">Agent 总数</Typography>
                </Box>
              </Grid>
              <Grid item xs={12} sm={6} md={3}>
                <Box sx={{ textAlign: 'center', p: 2 }}>
                  <Typography variant="h3" color="success.main">
                    {teamRanking.filter(t => t.successRate >= 90).length}
                  </Typography>
                  <Typography color="text.secondary">优秀团队 (≥90%)</Typography>
                </Box>
              </Grid>
              <Grid item xs={12} sm={6} md={3}>
                <Box sx={{ textAlign: 'center', p: 2 }}>
                  <Typography variant="h3" color="error.main">
                    {teamRanking.filter(t => t.successRate < 70).length}
                  </Typography>
                  <Typography color="text.secondary">需改进团队 (&lt;70%)</Typography>
                </Box>
              </Grid>
            </Grid>
          </Paper>
        </Grid>
      </Grid>
    </Box>
  )
}
