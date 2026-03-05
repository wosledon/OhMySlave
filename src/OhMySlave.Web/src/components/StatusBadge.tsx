import React from 'react'
import { Box, Chip, Tooltip, SvgIcon } from '@mui/material'
import { SxProps, Theme, alpha } from '@mui/material/styles'
import CheckCircleIcon from '@mui/icons-material/CheckCircle'
import ErrorIcon from '@mui/icons-material/Error'
import WarningIcon from '@mui/icons-material/Warning'
import InfoIcon from '@mui/icons-material/Info'
import PauseCircleIcon from '@mui/icons-material/PauseCircle'
import BlockIcon from '@mui/icons-material/Block'
import HourglassEmptyIcon from '@mui/icons-material/HourglassEmpty'

/**
 * 状态类型定义
 */
export type StatusType =
  | 'success'
  | 'error'
  | 'warning'
  | 'info'
  | 'default'
  | 'active'
  | 'inactive'
  | 'pending'
  | 'processing'
  | 'completed'
  | 'failed'
  | 'cancelled'
  | 'archived'
  | 'online'
  | 'offline'
  | 'busy'
  | 'idle'

interface StatusBadgeProps {
  /** 状态类型 */
  status: StatusType
  /** 显示文本，留空则使用默认文本 */
  label?: string
  /** 尺寸 */
  size?: 'small' | 'medium'
  /** 变体 */
  variant?: 'filled' | 'outlined' | 'dot'
  /** 是否显示动画 */
  animated?: boolean
  /** 是否显示图标 */
  showIcon?: boolean
  /** 自定义颜色 */
  color?: string
  /** 额外样式 */
  sx?: SxProps<Theme>
  /** 提示文本 */
  tooltip?: string
  /** 点击回调 */
  onClick?: () => void
}

/**
 * 状态徽章组件
 * 用于显示各种状态的视觉指示器
 */
export const StatusBadge: React.FC<StatusBadgeProps> = ({
  status,
  label,
  size = 'medium',
  variant = 'filled',
  animated = false,
  showIcon = false,
  color,
  sx,
  tooltip,
  onClick,
}) => {
  // 状态配置映射
  const statusConfig: Record<
    StatusType,
    {
      label: string
      color: string
      icon?: React.ElementType
    }
  > = {
    success: { label: '成功', color: 'success.main', icon: CheckCircleIcon },
    error: { label: '错误', color: 'error.main', icon: ErrorIcon },
    warning: { label: '警告', color: 'warning.main', icon: WarningIcon },
    info: { label: '信息', color: 'info.main', icon: InfoIcon },
    default: { label: '默认', color: '#9ca3af', icon: undefined }, // grey-500 替代
    active: { label: '活跃', color: 'success.main', icon: CheckCircleIcon },
    inactive: { label: '停用', color: '#9ca3af', icon: BlockIcon }, // grey-400 替代
    pending: { label: '待处理', color: 'warning.main', icon: HourglassEmptyIcon },
    processing: { label: '处理中', color: 'info.main', icon: undefined },
    completed: { label: '已完成', color: 'success.main', icon: CheckCircleIcon },
    failed: { label: '失败', color: 'error.main', icon: ErrorIcon },
    cancelled: { label: '已取消', color: '#9ca3af', icon: BlockIcon }, // grey-500 替代
    archived: { label: '已归档', color: '#9ca3af', icon: undefined }, // grey-400 替代
    online: { label: '在线', color: 'success.main', icon: undefined },
    offline: { label: '离线', color: '#9ca3af', icon: undefined }, // grey-400 替代
    busy: { label: '忙碌', color: 'warning.main', icon: undefined },
    idle: { label: '空闲', color: 'info.main', icon: PauseCircleIcon },
  }

  const config = statusConfig[status] || statusConfig.default
  const displayLabel = label || config.label
  const displayColor = color || config.color
  const IconComponent = showIcon ? config.icon : undefined

  // 渲染点状变体
  if (variant === 'dot') {
    return (
      <Tooltip title={tooltip || displayLabel} disableHoverListener={!tooltip && !label}>
        <Box
          sx={{
            display: 'inline-flex',
            alignItems: 'center',
            gap: 0.5,
            cursor: onClick ? 'pointer' : 'default',
            ...sx,
          }}
          onClick={onClick}
        >
          <Box
            sx={{
              width: size === 'small' ? 6 : 8,
              height: size === 'small' ? 6 : 8,
              borderRadius: '50%',
              bgcolor: displayColor,
              ...(animated && {
                animation: 'pulse 2s ease-in-out infinite',
                '@keyframes pulse': {
                  '0%, 100%': {
                    opacity: 1,
                    transform: 'scale(1)',
                  },
                  '50%': {
                    opacity: 0.5,
                    transform: 'scale(1.2)',
                  },
                },
              }),
            }}
          />
          {label && (
            <Box
              component="span"
              sx={{
                fontSize: size === 'small' ? '0.75rem' : '0.875rem',
                color: 'text.secondary',
              }}
            >
              {displayLabel}
            </Box>
          )}
        </Box>
      </Tooltip>
    )
  }

  // 渲染 Chip 变体
  const chipContent = (
    <>
      {IconComponent && (
        <SvgIcon
          component={IconComponent}
          sx={{
            fontSize: size === 'small' ? 14 : 16,
            mr: size === 'small' ? 0.5 : 1,
          }}
        />
      )}
      {displayLabel}
      {animated && variant === 'filled' && (
        <Box
          sx={{
            width: 6,
            height: 6,
            borderRadius: '50%',
            bgcolor: 'currentColor',
            opacity: 0.6,
            ml: 1,
            animation: 'pulse 2s ease-in-out infinite',
            '@keyframes pulse': {
              '0%, 100%': {
                opacity: 0.6,
              },
              '50%': {
                opacity: 1,
              },
            },
          }}
        />
      )}
    </>
  )

  if (variant === 'outlined') {
    return (
      <Tooltip title={tooltip || displayLabel} disableHoverListener={!tooltip && !label}>
        <Chip
          label={chipContent}
          size={size}
          variant="outlined"
          onClick={onClick}
          sx={{
            color: displayColor,
            borderColor: alpha(displayColor, 0.5),
            fontWeight: 500,
            cursor: onClick ? 'pointer' : 'default',
            '& .MuiChip-label': {
              display: 'flex',
              alignItems: 'center',
              px: 1,
            },
            ...sx,
          }}
        />
      </Tooltip>
    )
  }

  // filled 变体（默认）
  return (
    <Tooltip title={tooltip || displayLabel} disableHoverListener={!tooltip && !label}>
      <Chip
        label={chipContent}
        size={size}
        variant="filled"
        onClick={onClick}
        sx={{
          bgcolor: alpha(displayColor, 0.12),
          color: displayColor,
          fontWeight: 600,
          cursor: onClick ? 'pointer' : 'default',
          '& .MuiChip-label': {
            display: 'flex',
            alignItems: 'center',
            px: 1.5,
          },
          '&:hover': {
            bgcolor: alpha(displayColor, 0.2),
          },
          ...sx,
        }}
      />
    </Tooltip>
  )
}

/**
 * 团队状态徽章
 */
export const TeamStatusBadge: React.FC<{
  status: 'active' | 'inactive' | 'archived'
  label?: string
  size?: 'small' | 'medium'
}> = ({ status, label, size = 'small' }) => {
  const statusLabels: Record<string, string> = {
    active: '活跃',
    inactive: '停用',
    archived: '归档',
  }

  return (
    <StatusBadge
      status={status}
      label={label || statusLabels[status]}
      size={size}
      variant="filled"
      showIcon={false}
    />
  )
}

/**
 * 任务状态徽章
 */
export const TaskStatusBadge: React.FC<{
  status: 'pending' | 'processing' | 'completed' | 'failed' | 'cancelled'
  label?: string
  size?: 'small' | 'medium'
  animated?: boolean
}> = ({ status, label, size = 'small', animated = true }) => {
  const statusLabels: Record<string, string> = {
    pending: '待处理',
    processing: '处理中',
    completed: '已完成',
    failed: '失败',
    cancelled: '已取消',
  }

  return (
    <StatusBadge
      status={status}
      label={label || statusLabels[status]}
      size={size}
      variant="outlined"
      animated={animated && status === 'processing'}
      showIcon={false}
    />
  )
}

/**
 * Agent 状态徽章
 */
export const AgentStatusBadge: React.FC<{
  isActive: boolean
  isBusy?: boolean
  label?: string
  size?: 'small' | 'medium'
}> = ({ isActive, isBusy = false, label, size = 'small' }) => {
  let status: StatusType = 'offline'
  let displayLabel = '离线'

  if (isActive) {
    if (isBusy) {
      status = 'busy'
      displayLabel = '忙碌'
    } else {
      status = 'active'
      displayLabel = '空闲'
    }
  }

  return (
    <StatusBadge
      status={status}
      label={label || displayLabel}
      size={size}
      variant="dot"
      animated={isActive && !isBusy}
    />
  )
}

/**
 * 优先级徽章
 */
export const PriorityBadge: React.FC<{
  priority: number
  label?: string
  size?: 'small' | 'medium'
}> = ({ priority, label, size = 'small' }) => {
  const priorityConfig: Record<number, { label: string; color: string }> = {
    1: { label: '低', color: 'grey.500' },
    2: { label: '中', color: 'info.main' },
    3: { label: '高', color: 'warning.main' },
    4: { label: '紧急', color: 'error.main' },
  }

  const config = priorityConfig[priority] || priorityConfig[2]

  return (
    <StatusBadge
      status="default"
      label={label || config.label}
      size={size}
      variant="outlined"
      color={config.color}
    />
  )
}

export default StatusBadge
