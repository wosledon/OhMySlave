import React from 'react'
import { Box, Typography, Button, Paper, SvgIcon } from '@mui/material'
import { SxProps, Theme } from '@mui/material/styles'

interface EmptyStateProps {
  /** 标题 */
  title?: string
  /** 描述文本 */
  description?: string
  /** 图标（支持自定义 SVG 图标） */
  icon?: React.ElementType
  /** 主要操作按钮配置 */
  primaryAction?: {
    label: string
    onClick: () => void
    icon?: React.ElementType
  }
  /** 次要操作按钮配置 */
  secondaryAction?: {
    label: string
    onClick: () => void
    icon?: React.ElementType
  }
  /** 自定义插图（SVG 或图片 URL） */
  illustration?: React.ReactNode
  /** 额外样式 */
  sx?: SxProps<Theme>
}

/**
 * 空状态组件
 * 用于在列表/表格为空时显示友好的提示信息
 */
export const EmptyState: React.FC<EmptyStateProps> = ({
  title = '暂无数据',
  description = '这里还没有任何内容，点击下面的按钮开始创建吧！',
  icon,
  primaryAction,
  secondaryAction,
  illustration,
  sx,
}) => {
  // 默认的空状态图标
  const DefaultIcon = () => (
    <SvgIcon
      sx={{
        width: 120,
        height: 120,
        color: 'text.disabled',
        mb: 3,
      }}
      viewBox="0 0 24 24"
    >
      <path
        fill="currentColor"
        d="M12 2C6.48 2 2 6.48 2 12s4.48 10 10 10 10-4.48 10-10S17.52 2 12 2zm0 18c-4.41 0-8-3.59-8-8s3.59-8 8-8 8 3.59 8 8-3.59 8-8 8zm-1-13h2v6h-2zm0 8h2v2h-2z"
      />
      <circle cx="12" cy="12" r="2" fill="currentColor" opacity="0.3" />
      <path
        fill="currentColor"
        d="M12 4a8 8 0 100 16 8 8 0 000-16zm0 14a6 6 0 110-12 6 6 0 010 12z"
        opacity="0.2"
      />
    </SvgIcon>
  )

  // 根据 icon 属性选择要显示的图标
  const renderIcon = () => {
    if (icon) {
      const IconComponent = icon
      return <IconComponent />
    }
    return <DefaultIcon />
  }

  return (
    <Paper
      elevation={0}
      sx={{
        display: 'flex',
        flexDirection: 'column',
        alignItems: 'center',
        justifyContent: 'center',
        p: 6,
        textAlign: 'center',
        borderRadius: 3,
        bgcolor: 'background.paper',
        border: 1,
        borderColor: 'divider',
        ...sx,
      }}
    >
      {/* 自定义插图或默认图标 */}
      {illustration || renderIcon()}

      {/* 标题 */}
      <Typography
        variant="h5"
        component="h3"
        sx={{
          fontWeight: 600,
          mb: 1,
          color: 'text.primary',
        }}
      >
        {title}
      </Typography>

      {/* 描述 */}
      {description && (
        <Typography
          variant="body1"
          sx={{
            color: 'text.secondary',
            mb: 3,
            maxWidth: 400,
          }}
        >
          {description}
        </Typography>
      )}

      {/* 操作按钮 */}
      {(primaryAction || secondaryAction) && (
        <Box sx={{ display: 'flex', gap: 2, flexWrap: 'wrap', justifyContent: 'center' }}>
          {primaryAction && (
            <Button
              variant="contained"
              onClick={primaryAction.onClick}
              startIcon={primaryAction.icon && <primaryAction.icon />}
              size="large"
              sx={{
                borderRadius: 2,
                px: 3,
                py: 1.5,
              }}
            >
              {primaryAction.label}
            </Button>
          )}
          {secondaryAction && (
            <Button
              variant="outlined"
              onClick={secondaryAction.onClick}
              startIcon={secondaryAction.icon && <secondaryAction.icon />}
              size="large"
              sx={{
                borderRadius: 2,
                px: 3,
                py: 1.5,
              }}
            >
              {secondaryAction.label}
            </Button>
          )}
        </Box>
      )}
    </Paper>
  )
}

export default EmptyState
