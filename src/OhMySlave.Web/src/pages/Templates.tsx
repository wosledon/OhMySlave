import { useState, useEffect, useCallback, useMemo } from 'react'
import {
  Box,
  Typography,
  Button,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  Snackbar,
  Alert,
  IconButton,
  Tooltip,
  Chip,
  InputAdornment,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Paper,
  Avatar,
  Skeleton,
  List,
  ListItem,
  ListItemAvatar,
  ListItemText,
  ListItemSecondaryAction,
  Divider,
} from '@mui/material'
import AddIcon from '@mui/icons-material/Add'
import SearchIcon from '@mui/icons-material/Search'
import RefreshIcon from '@mui/icons-material/Refresh'
import VisibilityIcon from '@mui/icons-material/Visibility'
import BuildIcon from '@mui/icons-material/Build'
import AutoStoriesIcon from '@mui/icons-material/AutoStories'
import BusinessIcon from '@mui/icons-material/Business'
import CodeIcon from '@mui/icons-material/Code'
import DescriptionIcon from '@mui/icons-material/Description'
import PsychologyIcon from '@mui/icons-material/Psychology'
import ScienceIcon from '@mui/icons-material/Science'
import AccountTreeIcon from '@mui/icons-material/AccountTree'
import { templateService } from '../services/templates'
import type { TeamTemplate } from '../types'
import { EmptyState } from '../components'

const CATEGORY_OPTIONS = [
  { value: 'all', label: '全部' },
  { value: 'development', label: '开发' },
  { value: 'writing', label: '写作' },
  { value: 'analysis', label: '分析' },
  { value: 'general', label: '通用' },
]

const CATEGORY_COLORS: Record<string, string> = {
  development: 'primary',
  writing: 'secondary',
  analysis: 'info',
  general: 'success',
}

const ICON_MAP: Record<string, JSX.Element> = {
  development: <CodeIcon />,
  writing: <AutoStoriesIcon />,
  analysis: <ScienceIcon />,
  general: <BusinessIcon />,
  default: <AccountTreeIcon />,
}

const getCategoryIcon = (category?: string) => {
  if (!category) return ICON_MAP.default
  return ICON_MAP[category] || ICON_MAP.default
}

const getCategoryLabel = (category?: string) => {
  if (!category) return '通用'
  const option = CATEGORY_OPTIONS.find(o => o.value === category)
  return option?.label || category
}

const getCategoryColor = (category?: string) => {
  if (!category) return 'primary'
  return CATEGORY_COLORS[category] || 'primary'
}

export default function Templates() {
  const [templates, setTemplates] = useState<TeamTemplate[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  // Dialog states
  const [createDialogOpen, setCreateDialogOpen] = useState(false)
  const [viewDialogOpen, setViewDialogOpen] = useState(false)
  const [selectedTemplate, setSelectedTemplate] = useState<TeamTemplate | null>(null)

  // Form state
  const [teamName, setTeamName] = useState('')

  // Filter state
  const [searchQuery, setSearchQuery] = useState('')
  const [categoryFilter, setCategoryFilter] = useState('all')

  // Snackbar state
  const [snackbar, setSnackbar] = useState<{
    open: boolean
    message: string
    severity: 'success' | 'error' | 'info' | 'warning'
  }>({ open: false, message: '', severity: 'success' })

  const showSnackbar = useCallback((message: string, severity: 'success' | 'error' | 'info' | 'warning' = 'success') => {
    setSnackbar({ open: true, message, severity })
  }, [])

  const handleCloseSnackbar = () => {
    setSnackbar(prev => ({ ...prev, open: false }))
  }

  const loadTemplates = useCallback(async () => {
    try {
      setLoading(true)
      setError(null)
      const data = await templateService.getAll()
      setTemplates(data)
    } catch (err) {
      const message = err instanceof Error ? err.message : '加载模板列表失败'
      setError(message)
      showSnackbar(message, 'error')
    } finally {
      setLoading(false)
    }
  }, [showSnackbar])

  useEffect(() => {
    loadTemplates()
  }, [loadTemplates])

  const filteredTemplates = useMemo(() => {
    return templates.filter(template => {
      const matchesSearch = searchQuery === '' ||
        template.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
        (template.description && template.description.toLowerCase().includes(searchQuery.toLowerCase()))

      const matchesCategory = categoryFilter === 'all' ||
        template.category === categoryFilter

      return matchesSearch && matchesCategory
    })
  }, [templates, searchQuery, categoryFilter])

  const handleCreateClick = (template: TeamTemplate) => {
    setSelectedTemplate(template)
    setTeamName('')
    setCreateDialogOpen(true)
  }

  const handleViewClick = (template: TeamTemplate) => {
    setSelectedTemplate(template)
    setViewDialogOpen(true)
  }

  const handleCreateSubmit = async () => {
    if (!selectedTemplate || !teamName.trim()) return

    try {
      await templateService.createTeam(selectedTemplate.id, teamName.trim())
      showSnackbar(`团队 "${teamName}" 创建成功`, 'success')
      setCreateDialogOpen(false)
      setSelectedTemplate(null)
      setTeamName('')
    } catch (err) {
      const message = err instanceof Error ? err.message : '创建团队失败'
      showSnackbar(message, 'error')
    }
  }

  const handleClearFilters = () => {
    setSearchQuery('')
    setCategoryFilter('all')
  }

  // 渲染创建对话框
  const renderCreateDialog = () => (
    <Dialog open={createDialogOpen} onClose={() => setCreateDialogOpen(false)} maxWidth="sm" fullWidth>
      <DialogTitle>使用模板创建团队</DialogTitle>
      <DialogContent>
        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
          {selectedTemplate && (
            <Paper
              variant="outlined"
              sx={{
                p: 2,
                borderRadius: 2,
                bgcolor: 'action.hover',
                display: 'flex',
                alignItems: 'center',
                gap: 2,
              }}
            >
              <Avatar
                sx={{
                  width: 48,
                  height: 48,
                  bgcolor: `${getCategoryColor(selectedTemplate.category)}.light`,
                  color: `${getCategoryColor(selectedTemplate.category)}.main`,
                  borderRadius: 2,
                }}
              >
                {getCategoryIcon(selectedTemplate.category)}
              </Avatar>
              <Box>
                <Typography variant="subtitle1" fontWeight={600}>
                  {selectedTemplate.name}
                </Typography>
                <Typography variant="body2" color="text.secondary">
                  {getCategoryLabel(selectedTemplate.category)}
                </Typography>
              </Box>
            </Paper>
          )}
          <TextField
            autoFocus
            fullWidth
            label="团队名称"
            value={teamName}
            onChange={(e) => setTeamName(e.target.value)}
            placeholder="请输入团队名称"
            required
            helperText="基于此模板创建的新团队名称"
          />
        </Box>
      </DialogContent>
      <DialogActions sx={{ px: 3, pb: 3 }}>
        <Button onClick={() => setCreateDialogOpen(false)} sx={{ borderRadius: 2 }}>取消</Button>
        <Button
          onClick={handleCreateSubmit}
          variant="contained"
          disabled={!teamName.trim()}
          sx={{ borderRadius: 2, px: 3 }}
        >
          创建团队
        </Button>
      </DialogActions>
    </Dialog>
  )

  // 渲染查看对话框
  const renderViewDialog = () => (
    <Dialog open={viewDialogOpen} onClose={() => setViewDialogOpen(false)} maxWidth="md" fullWidth>
      <DialogTitle>模板详情</DialogTitle>
      <DialogContent>
        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2.5, pt: 1 }}>
          {selectedTemplate && (
            <>
              <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
                <Avatar
                  sx={{
                    width: 56,
                    height: 56,
                    bgcolor: `${getCategoryColor(selectedTemplate.category)}.light`,
                    color: `${getCategoryColor(selectedTemplate.category)}.main`,
                    borderRadius: 3,
                  }}
                >
                  {getCategoryIcon(selectedTemplate.category)}
                </Avatar>
                <Box>
                  <Typography variant="h6" fontWeight={600}>{selectedTemplate.name}</Typography>
                  <Chip
                    label={getCategoryLabel(selectedTemplate.category)}
                    size="small"
                    color={getCategoryColor(selectedTemplate.category) as any}
                    variant="outlined"
                    sx={{ mt: 0.5, borderRadius: 1 }}
                  />
                </Box>
              </Box>

              <Box>
                <Typography variant="subtitle2" color="text.secondary" gutterBottom>描述</Typography>
                <Typography>{selectedTemplate.description || '暂无描述'}</Typography>
              </Box>

              <Box>
                <Typography variant="subtitle2" color="text.secondary" gutterBottom>类型</Typography>
                <Chip
                  label={selectedTemplate.isBuiltIn ? '内置模板' : '自定义模板'}
                  size="small"
                  color={selectedTemplate.isBuiltIn ? 'success' : 'default'}
                  variant="outlined"
                  sx={{ borderRadius: 1 }}
                />
              </Box>

              <Box>
                <Typography variant="subtitle2" color="text.secondary" gutterBottom>团队配置</Typography>
                <Typography
                  component="pre"
                  sx={{
                    bgcolor: 'grey.100',
                    p: 2,
                    borderRadius: 2,
                    fontSize: '0.8125rem',
                    overflow: 'auto',
                    maxHeight: 300,
                    whiteSpace: 'pre-wrap',
                    wordBreak: 'break-all',
                    border: 1,
                    borderColor: 'divider',
                  }}
                >
                  {selectedTemplate.teamConfig || '暂无配置'}
                </Typography>
              </Box>

              {selectedTemplate.createdAt && (
                <Box>
                  <Typography variant="subtitle2" color="text.secondary" gutterBottom>创建时间</Typography>
                  <Typography color="text.secondary">
                    {new Date(selectedTemplate.createdAt).toLocaleString('zh-CN')}
                  </Typography>
                </Box>
              )}
            </>
          )}
        </Box>
      </DialogContent>
      <DialogActions sx={{ px: 3, pb: 3 }}>
        <Button onClick={() => setViewDialogOpen(false)} sx={{ borderRadius: 2 }}>关闭</Button>
        {selectedTemplate && (
          <Button
            onClick={() => {
              setViewDialogOpen(false)
              handleCreateClick(selectedTemplate)
            }}
            variant="contained"
            startIcon={<AddIcon />}
            sx={{ borderRadius: 2, px: 3 }}
          >
            使用此模板创建团队
          </Button>
        )}
      </DialogActions>
    </Dialog>
  )

  // 渲染列表项骨架屏
  const renderListItemSkeleton = (index: number) => (
    <ListItem key={index} sx={{ py: 2, px: 3 }}>
      <ListItemAvatar>
        <Skeleton variant="circular" width={40} height={40} />
      </ListItemAvatar>
      <ListItemText
        primary={<Skeleton variant="text" width="40%" height={28} sx={{ mb: 1 }} />}
        secondary={
          <>
            <Skeleton variant="rectangular" width={80} height={24} sx={{ mb: 1 }} />
            <Skeleton variant="text" width="80%" height={20} />
          </>
        }
      />
      <ListItemSecondaryAction>
        <Skeleton variant="rectangular" width={140} height={36} />
      </ListItemSecondaryAction>
    </ListItem>
  )

  return (
    <Box sx={{ width: '100%', minHeight: 400 }}>
      {/* 页面标题栏 */}
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3, flexWrap: 'wrap', gap: 2 }}>
        <Typography variant="h4" component="h1" sx={{ fontWeight: 700 }}>
          模板库
        </Typography>
        <Box sx={{ display: 'flex', gap: 1 }}>
          <Tooltip title="刷新">
            <span>
              <IconButton onClick={loadTemplates} disabled={loading}>
                <RefreshIcon sx={{ animation: loading ? 'spin 1s linear infinite' : 'none' }} />
              </IconButton>
            </span>
          </Tooltip>
        </Box>
      </Box>

      {/* 筛选栏 */}
      <Paper sx={{ p: 2, mb: 3, borderRadius: 2, display: 'flex', gap: 2, flexWrap: 'wrap', alignItems: 'center' }}>
        <TextField
          placeholder="搜索模板..."
          value={searchQuery}
          onChange={(e) => setSearchQuery(e.target.value)}
          size="small"
          sx={{ minWidth: 200, flexGrow: 1 }}
          InputProps={{
            startAdornment: (
              <InputAdornment position="start">
                <SearchIcon color="action" />
              </InputAdornment>
            ),
          }}
        />
        <FormControl size="small" sx={{ minWidth: 120 }}>
          <InputLabel>分类</InputLabel>
          <Select
            value={categoryFilter}
            label="分类"
            onChange={(e) => setCategoryFilter(e.target.value)}
          >
            {CATEGORY_OPTIONS.map((option) => (
              <MenuItem key={option.value} value={option.value}>
                {option.label}
              </MenuItem>
            ))}
          </Select>
        </FormControl>
        {(searchQuery || categoryFilter !== 'all') && (
          <Button
            size="small"
            onClick={handleClearFilters}
            startIcon={<RefreshIcon />}
            sx={{ borderRadius: 1 }}
          >
            清除筛选
          </Button>
        )}
      </Paper>

      {/* 模板列表 */}
      <Paper sx={{ borderRadius: 2, overflow: 'hidden' }}>
        {loading ? (
          <List sx={{ width: '100%' }}>
            {Array.from({ length: 5 }).map((_, index) => renderListItemSkeleton(index))}
          </List>
        ) : error ? (
          <Box sx={{ py: 6, px: 3 }}>
            <Alert severity="error" sx={{ borderRadius: 1 }}>{error}</Alert>
          </Box>
        ) : filteredTemplates.length === 0 ? (
          <Box sx={{ py: 6, px: 3 }}>
            <EmptyState
              title={searchQuery || categoryFilter !== 'all' ? '未找到模板' : '暂无模板'}
              description={searchQuery || categoryFilter !== 'all' ? '尝试其他搜索条件或清除筛选' : '模板库为空'}
              secondaryAction={
                searchQuery || categoryFilter !== 'all'
                  ? {
                      label: '清除筛选',
                      onClick: handleClearFilters,
                    }
                  : undefined
              }
            />
          </Box>
        ) : (
          <List sx={{ width: '100%' }}>
            {filteredTemplates.map((template, index) => (
              <ListItem
                key={template.id}
                sx={{
                  py: 2,
                  px: 3,
                  borderBottom: '1px solid',
                  borderColor: 'divider',
                  '&:hover': {
                    backgroundColor: 'action.hover',
                  },
                  ...(index === filteredTemplates.length - 1 && {
                    borderBottom: 'none',
                  }),
                }}
              >
                <ListItemAvatar>
                  <Avatar
                    sx={{
                      width: 48,
                      height: 48,
                      bgcolor: `${getCategoryColor(template.category)}.light`,
                      color: `${getCategoryColor(template.category)}.main`,
                      borderRadius: 2,
                    }}
                  >
                    {getCategoryIcon(template.category)}
                  </Avatar>
                </ListItemAvatar>
                <ListItemText
                  primary={
                    <Box sx={{ display: 'flex', alignItems: 'center', gap: 1, flexWrap: 'wrap' }}>
                      <Typography
                        variant="subtitle1"
                        fontWeight={600}
                        sx={{ lineHeight: 1.4 }}
                      >
                        {template.name}
                      </Typography>
                      {template.isBuiltIn && (
                        <Chip
                          label="内置"
                          size="small"
                          color="success"
                          variant="filled"
                          sx={{ height: 20, fontSize: '0.75rem' }}
                        />
                      )}
                    </Box>
                  }
                  secondary={
                    <>
                      <Box sx={{ display: 'flex', alignItems: 'center', gap: 1, mt: 0.5, flexWrap: 'wrap' }}>
                        <Chip
                          label={getCategoryLabel(template.category)}
                          size="small"
                          color={getCategoryColor(template.category) as any}
                          variant="outlined"
                          sx={{ height: 24, borderRadius: 1, fontWeight: 500 }}
                        />
                      </Box>
                      <Typography
                        variant="body2"
                        color="text.secondary"
                        sx={{
                          mt: 1,
                          display: '-webkit-box',
                          WebkitLineClamp: 2,
                          WebkitBoxOrient: 'vertical',
                          overflow: 'hidden',
                          lineHeight: 1.5,
                        }}
                      >
                        {template.description || '暂无描述'}
                      </Typography>
                    </>
                  }
                  sx={{ mr: 2 }}
                />
                <ListItemSecondaryAction>
                  <Box sx={{ display: 'flex', gap: 1 }}>
                    <Button
                      size="small"
                      variant="outlined"
                      startIcon={<VisibilityIcon />}
                      onClick={() => handleViewClick(template)}
                      sx={{ borderRadius: 1, minWidth: 70 }}
                    >
                      查看
                    </Button>
                    <Button
                      size="small"
                      variant="contained"
                      startIcon={<AddIcon />}
                      onClick={() => handleCreateClick(template)}
                      sx={{ borderRadius: 1, minWidth: 70 }}
                    >
                      使用
                    </Button>
                  </Box>
                </ListItemSecondaryAction>
              </ListItem>
            ))}
          </List>
        )}
      </Paper>

      {renderCreateDialog()}
      {renderViewDialog()}

      {/* Snackbar 通知 */}
      <Snackbar
        open={snackbar.open}
        autoHideDuration={4000}
        onClose={handleCloseSnackbar}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
      >
        <Alert onClose={handleCloseSnackbar} severity={snackbar.severity} sx={{ width: '100%', borderRadius: 1 }}>
          {snackbar.message}
        </Alert>
      </Snackbar>

      {/* 全局样式 */}
      <style>{`
        @keyframes spin {
          from {
            transform: rotate(0deg);
          }
          to {
            transform: rotate(360deg);
          }
        }
      `}</style>
    </Box>
  )
}
