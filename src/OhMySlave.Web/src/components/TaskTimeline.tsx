import { useMemo } from 'react'
import {
  Box,
  Paper,
  Typography,
  useTheme,
  alpha,
  Chip,
  Avatar,
  Stepper,
  Step,
  StepContent,
  StepLabel,
  StepConnector,
  stepConnectorClasses,
  StepIconProps,
} from '@mui/material'
import {
  CheckCircle as CheckCircleIcon,
  Pending as PendingIcon,
  PlayArrow as PlayArrowIcon,
  Error as ErrorIcon,
  SmartToy as SmartToyIcon,
} from '@mui/icons-material'
import { formatDistanceToNow } from 'date-fns'
import { zhCN } from 'date-fns/locale'

interface TaskEvent {
  id: string
  taskId: string
  taskTitle: string
  agentName?: string
  agentRole?: string
  status: 'pending' | 'processing' | 'completed' | 'failed'
  timestamp: string
  duration?: number
  description?: string
}

interface TaskTimelineProps {
  events: TaskEvent[]
  maxItems?: number
  title?: string
}

// 状态配置
const statusConfig: Record<string, {
  color: string
  icon: React.ReactNode
  label: string
}> = {
  pending: {
    color: 'grey.400',
    icon: <PendingIcon fontSize="small" />,
    label: '待处理',
  },
  processing: {
    color: 'info.main',
    icon: <PlayArrowIcon fontSize="small" />,
    label: '处理中',
  },
  completed: {
    color: 'success.main',
    icon: <CheckCircleIcon fontSize="small" />,
    label: '已完成',
  },
  failed: {
    color: 'error.main',
    icon: <ErrorIcon fontSize="small" />,
    label: '失败',
  },
}

// 自定义 Step Icon
const StatusStepIcon = ({ status, active, completed }: { status: string; active?: boolean; completed?: boolean }) => {
  const theme = useTheme()
  const config = statusConfig[status] || statusConfig.pending
  
  return (
    <Avatar
      sx={{
        width: 24,
        height: 24,
        bgcolor: config.color,
        boxShadow: `0 0 0 4px ${alpha(config.color, 0.2)}`,
      }}
    >
      {config.icon}
    </Avatar>
  )
}

export default function TaskTimeline({
  events,
  maxItems = 10,
  title = '任务执行时间线',
}: TaskTimelineProps) {
  const theme = useTheme()

  // 按时间排序并限制数量
  const sortedEvents = useMemo(() => {
    return [...events]
      .sort((a, b) => new Date(b.timestamp).getTime() - new Date(a.timestamp).getTime())
      .slice(0, maxItems)
  }, [events, maxItems])

  // 格式化持续时间
  const formatDuration = (ms?: number) => {
    if (!ms) return ''
    const seconds = Math.floor(ms / 1000)
    const minutes = Math.floor(seconds / 60)
    const hours = Math.floor(minutes / 60)

    if (hours > 0) {
      return `${hours}小时 ${minutes % 60}分钟`
    }
    if (minutes > 0) {
      return `${minutes}分钟 ${seconds % 60}秒`
    }
    return `${seconds}秒`
  }

  // 获取相对时间
  const getRelativeTime = (timestamp: string) => {
    try {
      return formatDistanceToNow(new Date(timestamp), {
        addSuffix: true,
        locale: zhCN,
      })
    } catch {
      return timestamp
    }
  }

  // 自定义 Step Connector
  const ColorlibConnector = () => (
    <StepConnector
      sx={{
        [`&.${stepConnectorClasses.alternativeLabel}`]: {
          top: 10,
        },
        [`&.${stepConnectorClasses.active}`]: {
          [`& .${stepConnectorClasses.line}`]: {
            borderColor: theme.palette.primary.main,
          },
        },
        [`&.${stepConnectorClasses.completed}`]: {
          [`& .${stepConnectorClasses.line}`]: {
            borderColor: theme.palette.success.main,
          },
        },
        [`& .${stepConnectorClasses.line}`]: {
          borderColor: alpha(theme.palette.divider, 0.5),
          borderWidth: 2,
          borderTopRadius: 1,
        },
      }}
    />
  )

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
          {title}
        </Typography>
        <Typography variant="body2" color="text.secondary">
          最近 {sortedEvents.length} 个任务事件
        </Typography>
      </Box>

      {/* 时间线内容 */}
      <Box sx={{ p: 2, maxHeight: 500, overflow: 'auto' }}>
        {sortedEvents.length > 0 ? (
          <Stepper
            orientation="vertical"
            connector={<ColorlibConnector />}
            activeStep={-1}
          >
            {sortedEvents.map((event) => {
              const config = statusConfig[event.status] || statusConfig.pending

              return (
                <Step key={event.id}>
                  <StepLabel
                    StepIconComponent={(props: StepIconProps) => (
                      <StatusStepIcon status={event.status} />
                    )}
                    slotProps={{
                      label: {
                        variant: 'subtitle2',
                        fontWeight: 600,
                      } as any,
                    }}
                  >
                    <StepContent>
                      <Paper
                        elevation={0}
                        sx={{
                          p: 2,
                          borderRadius: 2,
                          bgcolor: alpha(theme.palette.background.paper, 0.5),
                          border: `1px solid ${alpha(theme.palette.divider, 0.3)}`,
                          mt: 1,
                        }}
                      >
                        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', mb: 1 }}>
                          <Typography variant="subtitle2" fontWeight={600}>
                            {event.taskTitle}
                          </Typography>
                          <Chip
                            label={config.label}
                            size="small"
                            sx={{
                              bgcolor: alpha(config.color, 0.15),
                              color: config.color,
                              fontWeight: 600,
                              height: 20,
                              fontSize: '0.65rem',
                            }}
                          />
                        </Box>

                        {(event.agentName || event.agentRole) && (
                          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1, mb: 1 }}>
                            <Avatar
                              sx={{
                                width: 24,
                                height: 24,
                                bgcolor: alpha(theme.palette.primary.main, 0.2),
                                color: theme.palette.primary.main,
                              }}
                            >
                              <SmartToyIcon fontSize="small" />
                            </Avatar>
                            <Typography variant="body2" color="text.secondary">
                              {event.agentName}
                              {event.agentRole && ` · ${event.agentRole}`}
                            </Typography>
                          </Box>
                        )}

                        {event.description && (
                          <Typography
                            variant="body2"
                            color="text.secondary"
                            sx={{ mb: 1, fontSize: '0.8125rem' }}
                          >
                            {event.description}
                          </Typography>
                        )}

                        <Box sx={{ display: 'flex', gap: 2, alignItems: 'center' }}>
                          <Typography variant="caption" color="text.secondary">
                            {getRelativeTime(event.timestamp)}
                          </Typography>
                          {event.duration && (
                            <Typography variant="caption" color="text.secondary">
                              耗时：{formatDuration(event.duration)}
                            </Typography>
                          )}
                        </Box>
                      </Paper>
                    </StepContent>
                  </StepLabel>
                </Step>
              )
            })}
          </Stepper>
        ) : (
          <Box sx={{ py: 6, textAlign: 'center' }}>
            <Typography variant="body2" color="text.secondary">
              暂无任务事件
            </Typography>
          </Box>
        )}
      </Box>
    </Paper>
  )
}
