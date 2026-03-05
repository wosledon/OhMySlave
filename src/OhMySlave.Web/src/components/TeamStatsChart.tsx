import React, { useMemo, useState } from 'react'
import {
  Box,
  Paper,
  Typography,
  useTheme,
  alpha,
  Tabs,
  Tab,
  Grid,
} from '@mui/material'
import {
  PieChart,
  Pie,
  Cell,
  ResponsiveContainer,
  Legend,
  Tooltip,
  BarChart,
  Bar,
  XAxis,
  YAxis,
  CartesianGrid,
  LineChart,
  Line,
  Area,
  AreaChart,
} from 'recharts'

interface TeamStats {
  totalTasks: number
  completedTasks: number
  failedTasks: number
  pendingTasks: number
  processingTasks: number
  totalCost: number
  avgDuration: number
}

interface AgentActivity {
  agentId: string
  agentName: string
  tasksCompleted: number
  avgDuration: number
  successRate: number
}

interface TaskTrend {
  date: string
  completed: number
  failed: number
  pending: number
}

interface TeamStatsChartProps {
  stats?: TeamStats
  agentActivities?: AgentActivity[]
  taskTrend?: TaskTrend[]
  height?: number
}

// 颜色配置
const COLORS = {
  success: '#22c55e',
  error: '#ef4444',
  warning: '#f59e0b',
  info: '#0ea5e9',
  primary: '#1976d2',
  secondary: '#f44336',
  tertiary: '#26a69a',
  grey: '#94a3b8',
} as const

export default function TeamStatsChart({
  stats,
  agentActivities = [],
  taskTrend = [],
  height = 300,
}: TeamStatsChartProps) {
  const theme = useTheme()
  const [activeTab, setActiveTab] = React.useState(0)

  // 任务完成率数据
  const completionData = useMemo(() => {
    if (!stats) return []
    return [
      { name: '已完成', value: stats.completedTasks, color: COLORS.success },
      { name: '失败', value: stats.failedTasks, color: COLORS.error },
      { name: '待处理', value: stats.pendingTasks, color: COLORS.grey },
      { name: '处理中', value: stats.processingTasks, color: COLORS.info },
    ].filter(item => item.value > 0)
  }, [stats])

  // Agent 活跃度数据
  const agentActivityData = useMemo(() => {
    return agentActivities
      .map(agent => ({
        name: agent.agentName,
        完成任务: agent.tasksCompleted,
        成功率: agent.successRate,
        平均耗时: Math.round(agent.avgDuration / 1000),
      }))
      .sort((a, b) => b.完成任务 - a.完成任务)
      .slice(0, 10)
  }, [agentActivities])

  // 任务趋势数据
  const trendData = useMemo(() => {
    return taskTrend
      .map(item => ({
        ...item,
        date: new Date(item.date).toLocaleDateString('zh-CN', { month: 'short', day: 'numeric' }),
      }))
      .slice(-14)
  }, [taskTrend])

  // 自定义 Tooltip
  const CustomTooltip = ({ active, payload, label }: any) => {
    if (active && payload && payload.length) {
      return (
        <Box
          sx={{
            bgcolor: 'background.paper',
            p: 1.5,
            borderRadius: 2,
            border: `1px solid ${alpha(theme.palette.divider, 0.5)}`,
            boxShadow: 3,
          }}
        >
          <Typography variant="body2" fontWeight={600} sx={{ mb: 0.5 }}>
            {label}
          </Typography>
          {payload.map((entry: any, index: number) => (
            <Typography
              key={index}
              variant="body2"
              sx={{ color: entry.color, fontSize: '0.8125rem' }}
            >
              {entry.name}: {entry.value}
            </Typography>
          ))}
        </Box>
      )
    }
    return null
  }

  return (
    <Paper
      sx={{
        borderRadius: 3,
        overflow: 'hidden',
        border: `1px solid ${alpha(theme.palette.divider, 0.5)}`,
      }}
    >
      {/* 标题栏 */}
      <Box
        sx={{
          p: 2,
          borderBottom: 1,
          borderColor: 'divider',
          bgcolor: 'background.default',
        }}
      >
        <Typography variant="h6" fontWeight={600}>
          团队统计图表
        </Typography>
      </Box>

      {/* 标签页 */}
      <Box sx={{ borderBottom: 1, borderColor: 'divider' }}>
        <Tabs
          value={activeTab}
          onChange={(_, newValue) => setActiveTab(newValue)}
          variant="scrollable"
          scrollButtons="auto"
          sx={{ minHeight: 48 }}
        >
          <Tab label="任务完成率" />
          <Tab label="Agent 活跃度" />
          <Tab label="任务趋势" />
        </Tabs>
      </Box>

      {/* 图表内容 */}
      <Box sx={{ p: 3 }}>
        {activeTab === 0 && (
          <Grid container spacing={3}>
            {/* 饼图 */}
            <Grid item xs={12} md={6}>
              <Box sx={{ height: height - 50 }}>
                {completionData.length > 0 ? (
                  <ResponsiveContainer width="100%" height="100%">
                    <PieChart>
                      <Pie
                        data={completionData}
                        cx="50%"
                        cy="50%"
                        innerRadius={60}
                        outerRadius={80}
                        paddingAngle={2}
                        dataKey="value"
                        label={({ name, percent }) => `${name} ${((percent || 0) * 100).toFixed(0)}%`}
                        labelLine={false}
                      >
                        {completionData.map((entry, index) => (
                          <Cell key={`cell-${index}`} fill={entry.color} />
                        ))}
                      </Pie>
                      <Tooltip content={<CustomTooltip />} />
                    </PieChart>
                  </ResponsiveContainer>
                ) : (
                  <Box
                    sx={{
                      height: '100%',
                      display: 'flex',
                      alignItems: 'center',
                      justifyContent: 'center',
                    }}
                  >
                    <Typography color="text.secondary">暂无数据</Typography>
                  </Box>
                )}
              </Box>
            </Grid>

            {/* 统计摘要 */}
            <Grid item xs={12} md={6}>
              <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
                {stats && (
                  <>
                    <Paper
                      sx={{
                        p: 2,
                        borderRadius: 2,
                        bgcolor: alpha(COLORS.success, 0.1),
                        border: `1px solid ${alpha(COLORS.success, 0.3)}`,
                      }}
                    >
                      <Typography variant="body2" color="text.secondary">
                        总任务数
                      </Typography>
                      <Typography variant="h4" fontWeight={700} color="success.main">
                        {stats.totalTasks}
                      </Typography>
                    </Paper>
                    <Paper
                      sx={{
                        p: 2,
                        borderRadius: 2,
                        bgcolor: alpha(COLORS.info, 0.1),
                        border: `1px solid ${alpha(COLORS.info, 0.3)}`,
                      }}
                    >
                      <Typography variant="body2" color="text.secondary">
                        成功率
                      </Typography>
                      <Typography variant="h4" fontWeight={700} color="info.main">
                        {stats.totalTasks > 0
                          ? ((stats.completedTasks / stats.totalTasks) * 100).toFixed(1)
                          : 0}%
                      </Typography>
                    </Paper>
                    <Paper
                      sx={{
                        p: 2,
                        borderRadius: 2,
                        bgcolor: alpha(COLORS.warning, 0.1),
                        border: `1px solid ${alpha(COLORS.warning, 0.3)}`,
                      }}
                    >
                      <Typography variant="body2" color="text.secondary">
                        平均耗时
                      </Typography>
                      <Typography variant="h4" fontWeight={700} color="warning.main">
                        {Math.round(stats.avgDuration / 1000)}s
                      </Typography>
                    </Paper>
                    <Paper
                      sx={{
                        p: 2,
                        borderRadius: 2,
                        bgcolor: alpha(COLORS.primary, 0.1),
                        border: `1px solid ${alpha(COLORS.primary, 0.3)}`,
                      }}
                    >
                      <Typography variant="body2" color="text.secondary">
                        总成本
                      </Typography>
                      <Typography variant="h4" fontWeight={700} color="primary.main">
                        ${stats.totalCost.toFixed(2)}
                      </Typography>
                    </Paper>
                  </>
                )}
              </Box>
            </Grid>
          </Grid>
        )}

        {activeTab === 1 && (
          <Box sx={{ height: height }}>
            {agentActivityData.length > 0 ? (
              <ResponsiveContainer width="100%" height="100%">
                <BarChart
                  data={agentActivityData}
                  margin={{ top: 20, right: 30, left: 20, bottom: 60 }}
                >
                  <CartesianGrid
                    strokeDasharray="3 3"
                    stroke={alpha(theme.palette.divider, 0.5)}
                  />
                  <XAxis
                    dataKey="name"
                    angle={-45}
                    textAnchor="end"
                    height={80}
                    tick={{ fontSize: 12 }}
                  />
                  <YAxis tick={{ fontSize: 12 }} />
                  <Tooltip content={<CustomTooltip />} />
                  <Legend />
                  <Bar
                    dataKey="完成任务"
                    fill={COLORS.primary}
                    radius={[4, 4, 0, 0]}
                  />
                  <Bar
                    dataKey="成功率"
                    fill={COLORS.success}
                    radius={[4, 4, 0, 0]}
                  />
                </BarChart>
              </ResponsiveContainer>
            ) : (
              <Box
                sx={{
                  height: '100%',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                }}
              >
                <Typography color="text.secondary">暂无 Agent 数据</Typography>
              </Box>
            )}
          </Box>
        )}

        {activeTab === 2 && (
          <Box sx={{ height: height }}>
            {trendData.length > 0 ? (
              <ResponsiveContainer width="100%" height="100%">
                <AreaChart
                  data={trendData}
                  margin={{ top: 20, right: 30, left: 20, bottom: 40 }}
                >
                  <defs>
                    <linearGradient id="colorCompleted" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="5%" stopColor={COLORS.success} stopOpacity={0.3} />
                      <stop offset="95%" stopColor={COLORS.success} stopOpacity={0} />
                    </linearGradient>
                    <linearGradient id="colorFailed" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="5%" stopColor={COLORS.error} stopOpacity={0.3} />
                      <stop offset="95%" stopColor={COLORS.error} stopOpacity={0} />
                    </linearGradient>
                    <linearGradient id="colorPending" x1="0" y1="0" x2="0" y2="1">
                      <stop offset="5%" stopColor={COLORS.warning} stopOpacity={0.3} />
                      <stop offset="95%" stopColor={COLORS.warning} stopOpacity={0} />
                    </linearGradient>
                  </defs>
                  <CartesianGrid
                    strokeDasharray="3 3"
                    stroke={alpha(theme.palette.divider, 0.5)}
                  />
                  <XAxis
                    dataKey="date"
                    tick={{ fontSize: 12 }}
                  />
                  <YAxis tick={{ fontSize: 12 }} />
                  <Tooltip content={<CustomTooltip />} />
                  <Legend />
                  <Area
                    type="monotone"
                    dataKey="completed"
                    name="已完成"
                    stroke={COLORS.success}
                    fillOpacity={1}
                    fill="url(#colorCompleted)"
                  />
                  <Area
                    type="monotone"
                    dataKey="failed"
                    name="失败"
                    stroke={COLORS.error}
                    fillOpacity={1}
                    fill="url(#colorFailed)"
                  />
                  <Area
                    type="monotone"
                    dataKey="pending"
                    name="待处理"
                    stroke={COLORS.warning}
                    fillOpacity={1}
                    fill="url(#colorPending)"
                  />
                </AreaChart>
              </ResponsiveContainer>
            ) : (
              <Box
                sx={{
                  height: '100%',
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'center',
                }}
              >
                <Typography color="text.secondary">暂无趋势数据</Typography>
              </Box>
            )}
          </Box>
        )}
      </Box>
    </Paper>
  )
}
