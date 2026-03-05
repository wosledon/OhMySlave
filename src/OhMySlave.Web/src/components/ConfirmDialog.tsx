import React, { useState } from 'react'
import {
  Dialog,
  DialogTitle,
  DialogContent,
  DialogContentText,
  DialogActions,
  Button,
  Box,
  CircularProgress,
  IconButton,
  SvgIcon,
} from '@mui/material'
import { SxProps, Theme } from '@mui/material/styles'
import WarningIcon from '@mui/icons-material/Warning'
import InfoIcon from '@mui/icons-material/Info'
import DeleteIcon from '@mui/icons-material/Delete'
import CloseIcon from '@mui/icons-material/Close'

interface ConfirmDialogProps {
  /** 对话框是否打开 */
  open: boolean
  /** 关闭对话框的回调 */
  onClose: () => void
  /** 确认操作的回调 */
  onConfirm: () => Promise<void> | void
  /** 标题 */
  title?: string
  /** 描述内容 */
  description?: React.ReactNode
  /** 确认按钮文本 */
  confirmText?: string
  /** 取消按钮文本 */
  cancelText?: string
  /** 对话框类型，影响图标和颜色 */
  type?: 'info' | 'warning' | 'error' | 'delete'
  /** 是否显示加载状态 */
  loading?: boolean
  /** 确认按钮是否禁用 */
  disabled?: boolean
  /** 额外样式 */
  sx?: SxProps<Theme>
  /** 是否显示关闭按钮 */
  showCloseButton?: boolean
  /** 自定义图标 */
  icon?: React.ElementType
  /** 自定义确认按钮颜色 */
  confirmColor?: 'primary' | 'error' | 'warning' | 'info' | 'success'
  /** 是否阻止 ESC 键关闭 */
  disableEscapeKeyDown?: boolean
  /** 最大宽度 */
  maxWidth?: 'xs' | 'sm' | 'md' | 'lg' | 'xl' | false
}

/**
 * 确认对话框组件
 * 用于需要用户二次确认的操作场景
 */
export const ConfirmDialog: React.FC<ConfirmDialogProps> = ({
  open,
  onClose,
  onConfirm,
  title = '确认操作',
  description,
  confirmText = '确认',
  cancelText = '取消',
  type = 'info',
  loading = false,
  disabled = false,
  sx,
  showCloseButton = false,
  icon,
  confirmColor,
  disableEscapeKeyDown = false,
  maxWidth = 'sm',
}) => {
  const [isConfirming, setIsConfirming] = useState(false)

  const handleConfirm = async () => {
    if (loading || disabled) return

    setIsConfirming(true)
    try {
      await onConfirm()
    } finally {
      setIsConfirming(false)
    }
  }

  const handleClose = () => {
    if (loading || isConfirming) return
    onClose()
  }

  // 根据类型获取默认配置
  const getTypeConfig = () => {
    switch (type) {
      case 'delete':
        return {
          icon: icon || DeleteIcon,
          color: 'error' as const,
          confirmColor: confirmColor || 'error' as const,
        }
      case 'warning':
        return {
          icon: icon || WarningIcon,
          color: 'warning' as const,
          confirmColor: confirmColor || 'warning' as const,
        }
      case 'error':
        return {
          icon: icon || WarningIcon,
          color: 'error' as const,
          confirmColor: confirmColor || 'error' as const,
        }
      case 'info':
      default:
        return {
          icon: icon || InfoIcon,
          color: 'info' as const,
          confirmColor: confirmColor || 'primary' as const,
        }
    }
  }

  const config = getTypeConfig()
  const IconComponent = config.icon

  return (
    <Dialog
      open={open}
      onClose={handleClose}
      maxWidth={maxWidth}
      fullWidth
      disableEscapeKeyDown={disableEscapeKeyDown}
      PaperProps={{
        sx: {
          borderRadius: 3,
          ...sx,
        },
      }}
    >
      {/* 关闭按钮 */}
      {showCloseButton && (
        <IconButton
          onClick={handleClose}
          sx={{
            position: 'absolute',
            right: 16,
            top: 16,
            color: 'text.secondary',
          }}
          disabled={loading || isConfirming}
        >
          <CloseIcon />
        </IconButton>
      )}

      {/* 标题区域带图标 */}
      <DialogTitle
        sx={{
          display: 'flex',
          alignItems: 'center',
          gap: 2,
          pb: 1,
          pr: showCloseButton ? 6 : undefined,
        }}
      >
        <Box
          sx={{
            display: 'flex',
            alignItems: 'center',
            justifyContent: 'center',
            width: 40,
            height: 40,
            borderRadius: '50%',
            bgcolor: `${config.color}.lighter`,
            color: `${config.color}.main`,
          }}
        >
          <IconComponent sx={{ fontSize: 24 }} />
        </Box>
        {title}
      </DialogTitle>

      {/* 内容区域 */}
      <DialogContent sx={{ pt: 1 }}>
        <DialogContentText
          sx={{
            color: 'text.secondary',
            fontSize: '0.9375rem',
            lineHeight: 1.6,
          }}
        >
          {description || '您确定要执行此操作吗？'}
        </DialogContentText>
      </DialogContent>

      {/* 操作按钮 */}
      <DialogActions
        sx={{
          px: 3,
          pb: 3,
          gap: 1.5,
        }}
      >
        <Button
          onClick={handleClose}
          variant="outlined"
          disabled={loading || isConfirming}
          sx={{
            borderRadius: 2,
            px: 3,
          }}
        >
          {cancelText}
        </Button>
        <Button
          onClick={handleConfirm}
          variant="contained"
          color={config.confirmColor}
          disabled={disabled || loading || isConfirming}
          startIcon={isConfirming || loading ? <CircularProgress size={18} /> : null}
          sx={{
            borderRadius: 2,
            px: 3,
            minWidth: 100,
          }}
        >
          {isConfirming || loading ? '处理中...' : confirmText}
        </Button>
      </DialogActions>
    </Dialog>
  )
}

/**
 * 删除确认对话框
 * 专门用于删除操作的确认
 */
export const DeleteConfirmDialog: React.FC<{
  open: boolean
  onClose: () => void
  onConfirm: () => Promise<void> | void
  itemName?: string
  itemType?: string
  description?: string
  loading?: boolean
}> = ({
  open,
  onClose,
  onConfirm,
  itemName,
  itemType = '项目',
  description,
  loading = false,
}) => (
  <ConfirmDialog
    open={open}
    onClose={onClose}
    onConfirm={onConfirm}
    title="确认删除"
    type="delete"
    confirmText="删除"
    confirmColor="error"
    loading={loading}
    description={
      description || (
        <>
          您确定要删除 <strong>{itemName || itemType}</strong> 吗？
          <br />
          此操作不可恢复，删除后将无法找回。
        </>
      )
    }
  />
)

/**
 * 批量操作确认对话框
 */
export const BatchConfirmDialog: React.FC<{
  open: boolean
  onClose: () => void
  onConfirm: () => Promise<void> | void
  count: number
  actionName: string
  description?: string
  loading?: boolean
}> = ({
  open,
  onClose,
  onConfirm,
  count,
  actionName,
  description,
  loading = false,
}) => (
  <ConfirmDialog
    open={open}
    onClose={onClose}
    onConfirm={onConfirm}
    title={`确认${actionName}`}
    type="warning"
    confirmText={actionName}
    confirmColor="warning"
    loading={loading}
    description={
      description ||
      `您确定要对选中的 ${count} 个项目执行${actionName}操作吗？此操作可能会影响多个项目。`
    }
  />
)

export default ConfirmDialog
