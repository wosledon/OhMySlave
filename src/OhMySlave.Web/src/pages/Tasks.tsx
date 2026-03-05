import { useState, useEffect, useCallback, useMemo } from 'react'
import { motion } from 'framer-motion'
import {
  Box,
  Typography,
  Button,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  TextField,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  Snackbar,
  Alert,
  IconButton,
  Tooltip,
  Chip,
  Paper,
  Grid,
  CircularProgress,
  InputAdornment,
  Avatar,
  Card,
  CardContent,
  CardActions,
  LinearProgress,
  ToggleButtonGroup,
  ToggleButton,
  Menu,
  MenuItem as MuiMenuItem,
  Divider,
} from '@mui/material'
import {
  DataGrid,
  GridColDef,
  GridRenderCellParams,
  GridFilterModel,
} from '@mui/x-data-grid'
import AddIcon from '@mui/icons-material/Add'
import PlayArrowIcon from '@mui/icons-material/PlayArrow'
import StopIcon from '@mui/icons-material/Stop'
import RestartAltIcon from '@mui/icons-material/RestartAlt'
import DeleteIcon from '@mui/icons-material/Delete'
import RefreshIcon from '@mui/icons-material/Refresh'
import SearchIcon from '@mui/icons-material/Search'
import ViewListIcon from '@mui/icons-material/ViewList'
import ViewModuleIcon from '@mui/icons-material/ViewModule'
import MoreVertIcon from '@mui/icons-material/MoreVert'
import TaskIcon from '@mui/icons-material/Task'
import GroupsIcon from '@mui/icons-material/Groups'
import ScheduleIcon from '@mui/icons-material/Schedule'
import CheckCircleIcon from '@mui/icons-material/CheckCircle'
import ErrorIcon from '@mui/icons-material/Error'
import { taskService } from '../services/tasks'
import { teamService } from '../services/teams'
import type { AgentTask, AgentTeam } from '../types'
import { DeleteConfirmDialog, EmptyState, TaskStatusBadge, PriorityBadge } from '../components'

const statusOptions = [
  { value: 'pending', label: '待处理', color: 'default' as const },
  { value: 'processing', label: '处理中', color: 'info' as const },
  { value: 'completed', label: '已完成', color: 'success' as const },
  { value: 'failed', label: '失败', color: 'error' as const },
  { value: 'cancelled', label: '已取消', color: 'warning' as const },
]

const priorityOptions = [
  { value: 1, label: '低' },
  { value: 2, label: '中' },
  { value: 3, label: '高' },
  { value: 4, label: '紧急' },
]

interface TaskFormData {
  title: string
  description: string
  teamId: string
  priority: number
}

const initialFormData: TaskFormData = {
  title: '',
  description: '',
  teamId: '',
  priority: 2,
}

// 动画变体
const containerVariants = {
  hidden: { opacity: 0 },
  visible: {
    opacity: 1,
    transition: { staggerChildren: 0.05 },
  },
}

const itemVariants = {
  hidden: { opacity: 0, y: 20 },
  visible: {
    opacity: 1,
    y: 0,
    transition: { duration: 0.3 },
  },
}

export default function Tasks() {
  const [tasks, setTasks] = useState<AgentTask[]>([])
  const [teams, setTeams] = useState<AgentTeam[]>([])
  const [loading, setLoading] = useState(true)
  const [refreshing, setRefreshing] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [actionLoading, setActionLoading] = useState<string | null>(null)

  // 视图模式
  const [viewMode, setViewMode] = useState<'grid' | 'list'>('list')
  
  // 搜索和筛选
  const [searchQuery, setSearchQuery] = useState('')
  const [statusFilter, setStatusFilter] = useState<string>('all')
  const [priorityFilter, setPriorityFilter] = useState<string>('all')

  // Dialog states
  const [createDialogOpen, setCreateDialogOpen] = useState(false)
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false)
  const [selectedTask, setSelectedTask] = useState<AgentTask | null>(null)

  // Form state
  const [formData, setFormData] = useState<TaskFormData>(initialFormData)

  // Menu state
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null)
  const [menuTask, setMenuTask] = useState<AgentTask | null>(null)

  // Filter state
  const [filterModel, setFilterModel] = useState<GridFilterModel>({
    items: [],
  })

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

  const loadTasks = useCallback(async (isRefresh = false) => {
    try {
      if (isRefresh) {
        setRefreshing(true)
      } else {
        setLoading(true)
      }
      setError(null)
      const data = await taskService.getAll()
      setTasks(data)
    } catch (err) {
      const message = err instanceof Error ? err.message : '加载任务列表失败'
      setError(message)
      showSnackbar(message, 'error')
    } finally {
      setLoading(false)
      setRefreshing(false)
    }
  }, [showSnackbar])

  const loadTeams = useCallback(async () => {
    try {
      const data = await teamService.getAll()
      setTeams(data)
    } catch (err) {
      console.error('加载团队列表失败:', err)
    }
  }, [])

  useEffect(() => {
    loadTasks()
    loadTeams()
  }, [loadTasks, loadTeams])

  // 筛选后的任务列表
  const filteredTasks = useMemo(() => {
    return tasks.filter((task) => {
      const matchesSearch = searchQuery === '' ||
        task.title.toLowerCase().includes(searchQuery.toLowerCase()) ||
        (task.description && task.description.toLowerCase().includes(searchQuery.toLowerCase()))
      
      const matchesStatus = statusFilter === 'all' || task.status === statusFilter
      const matchesPriority = priorityFilter === 'all' || task.priority === Number(priorityFilter)
      
      return matchesSearch && matchesStatus && matchesPriority
    })
  }, [tasks, searchQuery, statusFilter, priorityFilter])

  // 统计信息
  const stats = useMemo(() => {
    const total = tasks.length
    const pending = tasks.filter(t => t.status === 'pending').length
    const processing = tasks.filter(t => t.status === 'processing').length
    const completed = tasks.filter(t => t.status === 'completed').length
    const failed = tasks.filter(t => t.status === 'failed').length
    const cancelled = tasks.filter(t => t.status === 'cancelled').length
    const totalCost = tasks.reduce((sum, t) => sum + (t.cost || 0), 0)
    const successRate = total > 0 ? (completed / (completed + failed || 1)) * 100 : 0

    return { total, pending, processing, completed, failed, cancelled, totalCost, successRate }
  }, [tasks])

  const handleCreateClick = () => {
    setFormData(initialFormData)
    setCreateDialogOpen(true)
  }

  const handleDeleteClick = (task: AgentTask) => {
    setSelectedTask(task)
    setDeleteDialogOpen(true)
  }

  const handleExecuteTask = async (task: AgentTask) => {
    setActionLoading(task.id)
    try {
      await taskService.execute(task.id)
      showSnackbar('任务执行成功', 'success')
      loadTasks()
    } catch (err) {
      const message = err instanceof Error ? err.message : '执行任务失败'
      showSnackbar(message, 'error')
    } finally {
      setActionLoading(null)
    }
  }

  const handleCancelTask = async (task: AgentTask) => {
    setActionLoading(task.id)
    try {
      await taskService.cancel(task.id)
      showSnackbar('任务已取消', 'info')
      loadTasks()
    } catch (err) {
      const message = err instanceof Error ? err.message : '取消任务失败'
      showSnackbar(message, 'error')
    } finally {
      setActionLoading(null)
    }
  }

  const handleRetryTask = async (task: AgentTask) => {
    setActionLoading(task.id)
    try {
      await taskService.retry(task.id)
      showSnackbar('任务重试成功', 'success')
      loadTasks()
    } catch (err) {
      const message = err instanceof Error ? err.message : '重试任务失败'
      showSnackbar(message, 'error')
    } finally {
      setActionLoading(null)
    }
  }

  const handleDeleteConfirm = async () => {
    if (!selectedTask) return
    try {
      await taskService.delete(selectedTask.id)
      showSnackbar('任务删除成功', 'success')
      setDeleteDialogOpen(false)
      loadTasks()
    } catch (err) {
      const message = err instanceof Error ? err.message : '删除任务失败'
      showSnackbar(message, 'error')
    }
  }

  const handleCreateSubmit = async () => {
    try {
      await taskService.create({
        ...formData,
        status: 'pending',
        cost: 0,
      })
      showSnackbar('任务创建成功', 'success')
      setCreateDialogOpen(false)
      loadTasks()
    } catch (err) {
      const message = err instanceof Error ? err.message : '创建任务失败'
      showSnackbar(message, 'error')
    }
  }

  const handleMenuOpen = (event: React.MouseEvent<HTMLElement>, task: AgentTask) => {
    setAnchorEl(event.currentTarget)
    setMenuTask(task)
  }

  const handleMenuClose = () => {
    setAnchorEl(null)
    setMenuTask(null)
  }

  // 表格列定义
  const columns: GridColDef[] = useMemo(() => [
    {
      field: 'title',
      headerName: '任务标题',
      flex: 1,
      minWidth: 200,
      renderCell: (params: GridRenderCellParams) => (
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
          <Avatar
            sx={{
              width: 40,
              height: 40,
              bgcolor: getStatusColor(params.row.status),
            }}
          >
            <TaskIcon fontSize="small" />
          </Avatar>
          <Box>
            <Typography variant="body2" fontWeight={600}>
              {params.value}
            </Typography>
            <Typography variant="caption" color="text.secondary">
              {teams.find(t => t.id === params.row.teamId)?.name || '-'}
            </Typography>
          </Box>
        </Box>
      ),
    },
    {
      field: 'status',
      headerName: '状态',
      width: 120,
      renderCell: (params: GridRenderCellParams) => (
        <TaskStatusBadge status={params.value as any} animated={params.value === 'processing'} />
      ),
    },
    {
      field: 'priority',
      headerName: '优先级',
      width: 100,
      renderCell: (params: GridRenderCellParams) => (
        <PriorityBadge priority={params.value as number} />
      ),
    },
    {
      field: 'cost',
      headerName: '成本',
      width: 100,
      renderCell: (params: GridRenderCellParams) => {
        const cost = params.value as number
        return (
          <Typography variant="body2" fontWeight={600}>
            ${cost?.toFixed(4) || '0.0000'}
          </Typography>
        )
      },
    },
    {
      field: 'createdAt',
      headerName: '创建时间',
      width: 160,
      renderCell: (params: GridRenderCellParams) => {
        const date = params.value ? new Date(params.value as string) : null
        return (
          <Typography variant="body2" color="text.secondary">
            {date?.toLocaleDateString('zh-CN') || '-'}
          </Typography>
        )
      },
    },
    {
      field: 'actions',
      headerName: '操作',
      width: 140,
      renderCell: (params: GridRenderCellParams) => {
        const task = params.row as AgentTask
        const isProcessing = actionLoading === task.id
        const isPending = task.status === 'pending'

        return (
          <IconButton size="small" onClick={(e) => handleMenuOpen(e, task)}>
            <MoreVertIcon fontSize="small" />
          </IconButton>
        )
      },
    },
  ], [teams, actionLoading])

  // 获取状态颜色
  const getStatusColor = (status: string) => {
    const colors: Record<string, string> = {
      pending: 'grey.300',
      processing: 'info.light',
      completed: 'success.light',
      failed: 'error.light',
      cancelled: 'grey.200',
    }
    return colors[status] || 'grey.300'
  }

  // 渲染任务卡片
  const renderTaskCard = (task: AgentTask, index: number) => (
    <motion.div
      key={task.id}
      variants={itemVariants}
      initial="hidden"
      animate="visible"
      transition={{ delay: index * 0.05 }}
    >
      <Card
        sx={{
          height: '100%',
          display: 'flex',
          flexDirection: 'column',
          borderRadius: 3,
          transition: 'all 0.3s cubic-bezier(0.4, 0, 0.2, 1)',
          '&:hover': {
            transform: 'translateY(-4px)',
            boxShadow: 6,
          },
        }}
      >
        <CardContent sx={{ flexGrow: 1 }}>
          <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'flex-start', mb: 2 }}>
            <Avatar
              sx={{
                width: 48,
                height: 48,
                bgcolor: getStatusColor(task.status),
              }}
            >
              <TaskIcon />
            </Avatar>
            <Box sx={{ display: 'flex', gap: 1 }}>
              <TaskStatusBadge status={task.status as any} animated={task.status === 'processing'} />
              <PriorityBadge priority={task.priority} />
            </Box>
          </Box>
          
          <Typography variant="h6" sx={{ fontWeight: 600, mb: 1 }}>
            {task.title}
          </Typography>
          
          <Typography
            variant="body2"
            color="text.secondary"
            sx={{
              mb: 2,
              display: '-webkit-box',
              WebkitLineClamp: 2,
              WebkitBoxOrient: 'vertical',
              overflow: 'hidden',
            }}
          >
            {task.description || '暂无描述'}
          </Typography>

          <Box sx={{ mb: 2 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.5, mb: 0.5 }}>
              <GroupsIcon fontSize="small" color="action" />
              <Typography variant="caption" color="text.secondary">
                {teams.find(t => t.id === task.teamId)?.name || '-'}
              </Typography>
            </Box>
            <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.5 }}>
              <ScheduleIcon fontSize="small" color="action" />
              <Typography variant="caption" color="text.secondary">
                {new Date(task.createdAt).toLocaleDateString('zh-CN')}
              </Typography>
            </Box>
          </Box>

          <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <Typography variant="caption" color="text.secondary">成本</Typography>
            <Typography variant="body2" fontWeight={600} color="success.main">
              ${(task.cost || 0).toFixed(4)}
            </Typography>
          </Box>
        </CardContent>

        <CardActions sx={{ p: 2, pt: 0 }}>
          {task.status === 'pending' && (
            <Button
              size="small"
              color="success"
              startIcon={actionLoading === task.id ? <CircularProgress size={16} /> : <PlayArrowIcon />}
              onClick={() => handleExecuteTask(task)}
              disabled={!!actionLoading}
              sx={{ flex: 1 }}
            >
              执行
            </Button>
          )}
          {task.status === 'processing' && (
            <Button
              size="small"
              color="warning"
              startIcon={actionLoading === task.id ? <CircularProgress size={16} /> : <StopIcon />}
              onClick={() => handleCancelTask(task)}
              disabled={!!actionLoading}
              sx={{ flex: 1 }}
            >
              取消
            </Button>
          )}
          {task.status === 'failed' && (
            <Button
              size="small"
              color="info"
              startIcon={actionLoading === task.id ? <CircularProgress size={16} /> : <RestartAltIcon />}
              onClick={() => handleRetryTask(task)}
              disabled={!!actionLoading}
              sx={{ flex: 1 }}
            >
              重试
            </Button>
          )}
          <IconButton
            size="small"
            onClick={(e) => handleMenuOpen(e, task)}
          >
            <MoreVertIcon />
          </IconButton>
        </CardActions>
      </Card>
    </motion.div>
  )

  // 渲染操作菜单
  const renderMenu = () => (
    <Menu
      anchorEl={anchorEl}
      open={Boolean(anchorEl)}
      onClose={handleMenuClose}
      PaperProps={{ sx: { borderRadius: 2, minWidth: 160, boxShadow: 4 } }}
    >
      {menuTask?.status === 'pending' && (
        <MuiMenuItem onClick={() => { handleExecuteTask(menuTask); handleMenuClose() }}>
          <PlayArrowIcon sx={{ mr: 1.5, fontSize: 20 }} color="success" />
          执行
        </MuiMenuItem>
      )}
      {menuTask?.status === 'processing' && (
        <MuiMenuItem onClick={() => { handleCancelTask(menuTask); handleMenuClose() }}>
          <StopIcon sx={{ mr: 1.5, fontSize: 20 }} color="warning" />
          取消
        </MuiMenuItem>
      )}
      {menuTask?.status === 'failed' && (
        <MuiMenuItem onClick={() => { handleRetryTask(menuTask); handleMenuClose() }}>
          <RestartAltIcon sx={{ mr: 1.5, fontSize: 20 }} color="info" />
          重试
        </MuiMenuItem>
      )}
      <Divider />
      <MuiMenuItem
        onClick={() => { handleDeleteClick(menuTask!); handleMenuClose() }}
        sx={{ color: 'error.main' }}
      >
        <DeleteIcon sx={{ mr: 1.5, fontSize: 20 }} />
        删除
      </MuiMenuItem>
    </Menu>
  )

  return (
    <motion.div initial="hidden" animate="visible" variants={containerVariants}>
      {/* 页面标题栏 */}
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3, flexWrap: 'wrap', gap: 2 }}>
        <Typography variant="h4" component="h1" sx={{ fontWeight: 700 }}>
          任务管理
        </Typography>
        <Box sx={{ display: 'flex', gap: 1 }}>
          <Tooltip title="刷新">
            <span>
              <IconButton onClick={() => loadTasks(true)} disabled={refreshing}>
                <RefreshIcon sx={{ animation: refreshing ? 'spin 1s linear infinite' : 'none' }} />
              </IconButton>
            </span>
          </Tooltip>
          <Button variant="contained" startIcon={<AddIcon />} onClick={handleCreateClick} sx={{ borderRadius: 2 }}>
            创建任务
          </Button>
        </Box>
      </Box>

      {/* 统计卡片 */}
      <Grid container spacing={2} sx={{ mb: 3 }}>
        <Grid item xs={6} sm={4} md={2}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'primary.lighter' }}>
            <Typography variant="h4" sx={{ fontWeight: 700, color: 'primary.main' }}>{stats.total}</Typography>
            <Typography variant="body2" color="text.secondary">总任务数</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={4} md={2}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'grey.100' }}>
            <Typography variant="h4" sx={{ fontWeight: 700, color: 'text.secondary' }}>{stats.pending}</Typography>
            <Typography variant="body2" color="text.secondary">待处理</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={4} md={2}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'info.lighter' }}>
            <Typography variant="h4" sx={{ fontWeight: 700, color: 'info.main' }}>{stats.processing}</Typography>
            <Typography variant="body2" color="text.secondary">处理中</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={4} md={2}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'success.lighter' }}>
            <Typography variant="h4" sx={{ fontWeight: 700, color: 'success.main' }}>{stats.completed}</Typography>
            <Typography variant="body2" color="text.secondary">已完成</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={4} md={2}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'error.lighter' }}>
            <Typography variant="h4" sx={{ fontWeight: 700, color: 'error.main' }}>{stats.failed}</Typography>
            <Typography variant="body2" color="text.secondary">失败</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={4} md={2}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'warning.lighter' }}>
            <Typography variant="h6" sx={{ fontWeight: 700, color: 'warning.main' }}>
              {stats.successRate.toFixed(0)}%
            </Typography>
            <Typography variant="body2" color="text.secondary">成功率</Typography>
          </Paper>
        </Grid>
      </Grid>

      {/* 筛选和视图控制栏 */}
      <Paper sx={{ p: 2, mb: 3, borderRadius: 3, display: 'flex', gap: 2, flexWrap: 'wrap', alignItems: 'center' }}>
        <TextField
          placeholder="搜索任务..."
          value={searchQuery}
          onChange={(e) => setSearchQuery(e.target.value)}
          size="small"
          sx={{ minWidth: 240, flex: 1 }}
          InputProps={{
            startAdornment: (
              <InputAdornment position="start">
                <SearchIcon fontSize="small" color="action" />
              </InputAdornment>
            ),
          }}
        />

        <FormControl size="small" sx={{ minWidth: 120 }}>
          <InputLabel>状态</InputLabel>
          <Select value={statusFilter} label="状态" onChange={(e) => setStatusFilter(e.target.value)}>
            <MenuItem value="all">全部</MenuItem>
            {statusOptions.map((option) => (
              <MenuItem key={option.value} value={option.value}>{option.label}</MenuItem>
            ))}
          </Select>
        </FormControl>

        <FormControl size="small" sx={{ minWidth: 100 }}>
          <InputLabel>优先级</InputLabel>
          <Select value={priorityFilter} label="优先级" onChange={(e) => setPriorityFilter(e.target.value)}>
            <MenuItem value="all">全部</MenuItem>
            {priorityOptions.map((option) => (
              <MenuItem key={option.value} value={option.value}>{option.label}</MenuItem>
            ))}
          </Select>
        </FormControl>

        <Box sx={{ flexGrow: 1 }} />

        <ToggleButtonGroup
          value={viewMode}
          exclusive
          onChange={(_, value) => value && setViewMode(value)}
          size="small"
          sx={{ bgcolor: 'action.hover', borderRadius: 2 }}
        >
          <ToggleButton value="list" sx={{ px: 2 }}>
            <ViewListIcon fontSize="small" sx={{ mr: 0.5 }} /> 列表
          </ToggleButton>
          <ToggleButton value="grid" sx={{ px: 2 }}>
            <ViewModuleIcon fontSize="small" sx={{ mr: 0.5 }} /> 网格
          </ToggleButton>
        </ToggleButtonGroup>
      </Paper>

      {/* 内容区域 */}
      {error ? (
        <Alert severity="error" sx={{ mb: 3, borderRadius: 2 }}>{error}</Alert>
      ) : viewMode === 'list' ? (
        <Paper sx={{ borderRadius: 3, overflow: 'hidden' }}>
          <Box sx={{ height: 'auto', minHeight: 400, width: '100%' }}>
            <DataGrid
              rows={filteredTasks}
              columns={columns}
              loading={loading || refreshing}
              getRowId={(row) => row.id}
              rowCount={filteredTasks.length}
              paginationMode="client"
              initialState={{
                pagination: { paginationModel: { pageSize: 10 } },
                sorting: { sortModel: [{ field: 'createdAt', sort: 'desc' }] },
              }}
              pageSizeOptions={[10, 25, 50]}
              filterModel={filterModel}
              onFilterModelChange={(model) => setFilterModel(model)}
              disableRowSelectionOnClick
              localeText={{
                noRowsLabel: filteredTasks.length === 0 && searchQuery ? '未找到匹配的任务' : '暂无任务数据',
              }}
              sx={{
                border: 'none',
                '& .MuiDataGrid-columnHeaders': { bgcolor: 'grey.50', borderBottom: 1, borderColor: 'divider' },
                '& .MuiDataGrid-cell': { borderBottom: 1, borderColor: 'divider' },
                '& .MuiDataGrid-main': { minHeight: 300 },
              }}
            />
          </Box>
        </Paper>
      ) : (
        <motion.div variants={containerVariants} initial="hidden" animate="visible">
          {filteredTasks.length > 0 ? (
            <Grid container spacing={3}>
              {filteredTasks.map((task, index) => renderTaskCard(task, index))}
            </Grid>
          ) : (
            <Box sx={{ py: 8 }}>
              <EmptyState
                title={searchQuery ? '未找到任务' : '暂无任务'}
                description={searchQuery ? '尝试其他搜索条件或清除筛选' : '创建您的第一个任务吧！'}
                primaryAction={!searchQuery ? { label: '创建任务', onClick: handleCreateClick } : undefined}
                secondaryAction={searchQuery ? { label: '清除搜索', onClick: () => setSearchQuery('') } : undefined}
              />
            </Box>
          )}
        </motion.div>
      )}

      {/* 操作菜单 */}
      {renderMenu()}

      {/* 创建对话框 */}
      <Dialog open={createDialogOpen} onClose={() => setCreateDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>创建新任务</DialogTitle>
        <DialogContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
            <TextField
              autoFocus
              fullWidth
              label="任务标题"
              value={formData.title}
              onChange={(e) => setFormData(prev => ({ ...prev, title: e.target.value }))}
              required
              error={!formData.title.trim()}
              helperText={!formData.title.trim() ? '任务标题不能为空' : ''}
            />
            <TextField
              fullWidth
              label="任务描述"
              value={formData.description}
              onChange={(e) => setFormData(prev => ({ ...prev, description: e.target.value }))}
              multiline
              rows={4}
            />
            <FormControl fullWidth required>
              <InputLabel>所属团队</InputLabel>
              <Select
                value={formData.teamId}
                label="所属团队"
                onChange={(e) => setFormData(prev => ({ ...prev, teamId: e.target.value }))}
              >
                {teams.map((team) => (
                  <MenuItem key={team.id} value={team.id}>{team.name}</MenuItem>
                ))}
              </Select>
            </FormControl>
            <FormControl fullWidth>
              <InputLabel>优先级</InputLabel>
              <Select
                value={formData.priority}
                label="优先级"
                onChange={(e) => setFormData(prev => ({ ...prev, priority: Number(e.target.value) }))}
              >
                {priorityOptions.map((option) => (
                  <MenuItem key={option.value} value={option.value}>{option.label}</MenuItem>
                ))}
              </Select>
            </FormControl>
          </Box>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 3 }}>
          <Button onClick={() => setCreateDialogOpen(false)}>取消</Button>
          <Button
            onClick={handleCreateSubmit}
            variant="contained"
            disabled={!formData.title.trim() || !formData.teamId}
            sx={{ borderRadius: 2, px: 3 }}
          >
            创建
          </Button>
        </DialogActions>
      </Dialog>

      {/* 删除确认对话框 */}
      <DeleteConfirmDialog
        open={deleteDialogOpen}
        onClose={() => setDeleteDialogOpen(false)}
        onConfirm={handleDeleteConfirm}
        itemName={selectedTask?.title}
        itemType="任务"
      />

      {/* Snackbar 通知 */}
      <Snackbar
        open={snackbar.open}
        autoHideDuration={4000}
        onClose={handleCloseSnackbar}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
      >
        <Alert onClose={handleCloseSnackbar} severity={snackbar.severity} sx={{ width: '100%', borderRadius: 2 }}>
          {snackbar.message}
        </Alert>
      </Snackbar>
    </motion.div>
  )
}
