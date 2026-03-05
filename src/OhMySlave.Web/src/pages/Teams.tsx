import { useState, useEffect, useCallback, useMemo } from 'react'
import { useNavigate } from 'react-router-dom'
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
  Grid,
  Paper,
  Card,
  CardContent,
  CardActions,
  Avatar,
  Chip,
  InputAdornment,
  ToggleButtonGroup,
  ToggleButton,
  Menu,
  MenuItem as MuiMenuItem,
  Divider,
  Skeleton,
  Tabs,
  Tab,
} from '@mui/material'
import {
  DataGrid,
  GridColDef,
  GridRenderCellParams,
} from '@mui/x-data-grid'
import AddIcon from '@mui/icons-material/Add'
import EditIcon from '@mui/icons-material/Edit'
import DeleteIcon from '@mui/icons-material/Delete'
import VisibilityIcon from '@mui/icons-material/Visibility'
import RefreshIcon from '@mui/icons-material/Refresh'
import SearchIcon from '@mui/icons-material/Search'
import ViewListIcon from '@mui/icons-material/ViewList'
import ViewModuleIcon from '@mui/icons-material/ViewModule'
import MoreVertIcon from '@mui/icons-material/MoreVert'
import ContentCopyIcon from '@mui/icons-material/ContentCopy'
import PlayArrowIcon from '@mui/icons-material/PlayArrow'
import GroupsIcon from '@mui/icons-material/Groups'
import TaskIcon from '@mui/icons-material/Task'
import SmartToyIcon from '@mui/icons-material/SmartToy'
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome'
import InsightsIcon from '@mui/icons-material/Insights'
import TimelineIcon from '@mui/icons-material/Timeline'
import { teamService } from '../services/teams'
import { llmProviderService } from '../services/llmProviders'
import type { AgentTeam, Agent, AgentTask, LlmProvider } from '../types'
import { GeneratedTeam } from '../services/ai'
import {
  DeleteConfirmDialog,
  EmptyState,
  StatusBadge,
  TeamStatusBadge,
  TeamWorkflow,
  TaskTimeline,
  TeamStatsChart,
  AIGenerator,
} from '../components'

const workflowTypeOptions = [
  { value: 'sequential', label: '顺序执行' },
  { value: 'parallel', label: '并行执行' },
  { value: 'conditional', label: '条件执行' },
  { value: 'custom', label: '自定义' },
]

const statusOptions = [
  { value: 'active', label: '活跃' },
  { value: 'inactive', label: '停用' },
  { value: 'archived', label: '归档' },
]

interface TeamFormData {
  name: string
  description: string
  workflowType: string
  workflowConfig: string
  status: string
}

const initialFormData: TeamFormData = {
  name: '',
  description: '',
  workflowType: 'sequential',
  workflowConfig: '',
  status: 'active',
}

// 动画变体
const containerVariants = {
  hidden: { opacity: 0 },
  visible: {
    opacity: 1,
    transition: {
      staggerChildren: 0.05,
    },
  },
}

const itemVariants = {
  hidden: { opacity: 0, y: 20 },
  visible: {
    opacity: 1,
    y: 0,
    transition: {
      duration: 0.3,
    },
  },
}

export default function Teams() {
  const navigate = useNavigate()
  const [teams, setTeams] = useState<AgentTeam[]>([])
  const [loading, setLoading] = useState(true)
  const [refreshing, setRefreshing] = useState(false)
  const [error, setError] = useState<string | null>(null)

  // 视图模式
  const [viewMode, setViewMode] = useState<'grid' | 'list'>('list')
  
  // 搜索和筛选
  const [searchQuery, setSearchQuery] = useState('')
  const [statusFilter, setStatusFilter] = useState<string>('all')
  const [workflowFilter, setWorkflowFilter] = useState<string>('all')

  // Dialog states
  const [createDialogOpen, setCreateDialogOpen] = useState(false)
  const [editDialogOpen, setEditDialogOpen] = useState(false)
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false)
  const [viewDialogOpen, setViewDialogOpen] = useState(false)

  // Form state
  const [formData, setFormData] = useState<TeamFormData>(initialFormData)
  const [selectedTeam, setSelectedTeam] = useState<AgentTeam | null>(null)

  // Menu state
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null)
  const [menuTeam, setMenuTeam] = useState<AgentTeam | null>(null)

  // AI 生成对话框
  const [aiGeneratorOpen, setAiGeneratorOpen] = useState(false)
  
  // 存储生成的团队配置
  const [generatedTeamConfig, setGeneratedTeamConfig] = useState<GeneratedTeam | null>(null)
  
  // LLM Provider 选择
  const [llmProviders, setLlmProviders] = useState<LlmProvider[]>([])
  const [selectedProviderId, setSelectedProviderId] = useState<string>('')

  // 可视化视图状态
  const [activeView, setActiveView] = useState<'list' | 'workflow' | 'timeline' | 'stats'>('list')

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

  // 模拟 Agent 数据用于工作流可视化
  const mockAgents: Agent[] = useMemo(() => {
    return teams.flatMap(team => team.agents || []).map((agent, index) => ({
      ...agent,
      id: agent.id || `agent-${index}`,
    }))
  }, [teams])

  // 加载 LLM Provider 列表
  useEffect(() => {
    const loadLlmProviders = async () => {
      try {
        const providers = await llmProviderService.getEnabled()
        setLlmProviders(providers)
        if (providers.length > 0) {
          setSelectedProviderId(providers[0].id)
        }
      } catch (err) {
        console.error('加载 LLM 提供商失败:', err)
      }
    }
    loadLlmProviders()
  }, [])

  // 加载团队列表
  const loadTeams = useCallback(async (isRefresh = false) => {
    try {
      if (isRefresh) {
        setRefreshing(true)
      } else {
        setLoading(true)
      }
      setError(null)
      const data = await teamService.getAll()
      setTeams(data)
    } catch (err) {
      const message = err instanceof Error ? err.message : '加载团队列表失败'
      setError(message)
      showSnackbar(message, 'error')
    } finally {
      setLoading(false)
      setRefreshing(false)
    }
  }, [showSnackbar])

  useEffect(() => {
    loadTeams()
  }, [loadTeams])

  // 筛选和搜索后的团队列表
  const filteredTeams = useMemo(() => {
    return teams.filter((team) => {
      const matchesSearch = searchQuery === '' ||
        team.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
        (team.description && team.description.toLowerCase().includes(searchQuery.toLowerCase()))
      
      const matchesStatus = statusFilter === 'all' || team.status === statusFilter
      const matchesWorkflow = workflowFilter === 'all' || team.workflowType === workflowFilter
      
      return matchesSearch && matchesStatus && matchesWorkflow
    })
  }, [teams, searchQuery, statusFilter, workflowFilter])

  // 统计信息
  const stats = useMemo(() => ({
    total: teams.length,
    active: teams.filter(t => t.status === 'active').length,
    inactive: teams.filter(t => t.status === 'inactive').length,
    archived: teams.filter(t => t.status === 'archived').length,
  }), [teams])

  const handleCreateClick = () => {
    setFormData(initialFormData)
    setCreateDialogOpen(true)
  }

  const handleEditClick = (team: AgentTeam) => {
    setSelectedTeam(team)
    setFormData({
      name: team.name,
      description: team.description || '',
      workflowType: team.workflowType,
      workflowConfig: team.workflowConfig || '',
      status: team.status,
    })
    setEditDialogOpen(true)
  }

  const handleDeleteClick = (team: AgentTeam) => {
    setSelectedTeam(team)
    setDeleteDialogOpen(true)
  }

  const handleViewClick = (team: AgentTeam) => {
    setSelectedTeam(team)
    setViewDialogOpen(true)
  }

  const handleCloneClick = (team: AgentTeam) => {
    setFormData({
      name: `${team.name} (副本)`,
      description: team.description || '',
      workflowType: team.workflowType,
      workflowConfig: team.workflowConfig || '',
      status: 'inactive',
    })
    setCreateDialogOpen(true)
    setAnchorEl(null)
  }

  const handleMenuOpen = (event: React.MouseEvent<HTMLElement>, team: AgentTeam) => {
    setAnchorEl(event.currentTarget)
    setMenuTeam(team)
  }

  const handleMenuClose = () => {
    setAnchorEl(null)
    setMenuTeam(null)
  }

  const handleCreateSubmit = async () => {
    try {
      let teamId = ''
      
      // 如果有生成的团队配置，先创建团队
      if (generatedTeamConfig) {
        const createdTeam = await teamService.create({
          ...formData,
          ownerId: undefined,
          templateId: undefined,
          agents: undefined,
        })
        teamId = createdTeam.id
        
        // 为每个生成的 Agent 创建 AWS
        for (const agentConfig of generatedTeamConfig.agents) {
          await teamService.addAgent(teamId, {
            name: agentConfig.name,
            role: agentConfig.role,
            systemPrompt: agentConfig.systemPrompt,
            llmProviderId: selectedProviderId || '',
            modelName: agentConfig.recommendedModel || 'gpt-4o-mini',
            temperature: agentConfig.temperature,
          })
        }
        
        showSnackbar('团队和 Agent 创建成功', 'success')
      } else {
        // 普通创建
        await teamService.create({
          ...formData,
          ownerId: undefined,
          templateId: undefined,
          agents: undefined,
        })
        showSnackbar('团队创建成功', 'success')
      }
      
      setCreateDialogOpen(false)
      setGeneratedTeamConfig(null)
      loadTeams()
    } catch (err) {
      const message = err instanceof Error ? err.message : '创建团队失败'
      showSnackbar(message, 'error')
    }
  }

  const handleEditSubmit = async () => {
    if (!selectedTeam) return
    try {
      await teamService.update(selectedTeam.id, formData)
      showSnackbar('团队更新成功', 'success')
      setEditDialogOpen(false)
      loadTeams()
    } catch (err) {
      const message = err instanceof Error ? err.message : '更新团队失败'
      showSnackbar(message, 'error')
    }
  }

  const handleDeleteConfirm = async () => {
    if (!selectedTeam) return
    try {
      await teamService.delete(selectedTeam.id)
      showSnackbar('团队删除成功', 'success')
      setDeleteDialogOpen(false)
      loadTeams()
    } catch (err) {
      const message = err instanceof Error ? err.message : '删除团队失败'
      showSnackbar(message, 'error')
    }
  }

  const handleViewTeamDetails = () => {
    if (selectedTeam) {
      navigate(`/teams/${selectedTeam.id}`)
    }
  }

  const handleQuickRun = (team: AgentTeam) => {
    showSnackbar(`启动团队：${team.name}`, 'info')
    setAnchorEl(null)
  }

  // 表格列定义
  const columns: GridColDef[] = useMemo(() => [
    {
      field: 'name',
      headerName: '团队名称',
      flex: 1,
      minWidth: 200,
      renderCell: (params: GridRenderCellParams) => (
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
          <Avatar
            sx={{
              width: 40,
              height: 40,
              bgcolor: 'primary.light',
              color: 'primary.main',
            }}
          >
            <GroupsIcon fontSize="small" />
          </Avatar>
          <Box>
            <Typography variant="body2" fontWeight={600}>
              {params.value}
            </Typography>
            <Typography variant="caption" color="text.secondary">
              {params.row.description || '暂无描述'}
            </Typography>
          </Box>
        </Box>
      ),
    },
    {
      field: 'workflowType',
      headerName: '工作流类型',
      width: 140,
      renderCell: (params: GridRenderCellParams) => {
        const option = workflowTypeOptions.find(o => o.value === params.value)
        return (
          <Chip
            label={option?.label || params.value}
            size="small"
            variant="outlined"
            sx={{ borderRadius: 1, fontWeight: 500 }}
          />
        )
      },
    },
    {
      field: 'status',
      headerName: '状态',
      width: 120,
      renderCell: (params: GridRenderCellParams) => (
        <TeamStatusBadge status={params.value as 'active' | 'inactive' | 'archived'} />
      ),
    },
    {
      field: 'createdAt',
      headerName: '创建时间',
      width: 180,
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
      width: 120,
      renderCell: (params: GridRenderCellParams) => {
        const team = params.row as AgentTeam
        return (
          <Box sx={{ display: 'flex', gap: 0.5 }}>
            <Tooltip title="更多操作">
              <IconButton
                size="small"
                onClick={(e) => handleMenuOpen(e, team)}
              >
                <MoreVertIcon fontSize="small" />
              </IconButton>
            </Tooltip>
          </Box>
        )
      },
    },
  ], [])

  // 渲染团队卡片（网格视图）
  const renderTeamCard = (team: AgentTeam, index: number) => (
    <motion.div
      key={team.id}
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
                bgcolor: 'primary.light',
                color: 'primary.main',
              }}
            >
              <GroupsIcon />
            </Avatar>
            <TeamStatusBadge status={team.status as 'active' | 'inactive' | 'archived'} />
          </Box>
          
          <Typography variant="h6" sx={{ fontWeight: 600, mb: 1 }}>
            {team.name}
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
            {team.description || '暂无描述'}
          </Typography>

          <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap' }}>
            <Chip
              label={workflowTypeOptions.find(o => o.value === team.workflowType)?.label || team.workflowType}
              size="small"
              variant="outlined"
              sx={{ borderRadius: 1 }}
            />
          </Box>
        </CardContent>

        <CardActions sx={{ p: 2, pt: 0 }}>
          <Button
            size="small"
            startIcon={<VisibilityIcon />}
            onClick={() => handleViewClick(team)}
            sx={{ flex: 1 }}
          >
            查看
          </Button>
          <IconButton
            size="small"
            onClick={(e) => handleMenuOpen(e, team)}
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
      PaperProps={{
        sx: {
          borderRadius: 2,
          minWidth: 180,
          boxShadow: 4,
        },
      }}
    >
      <MuiMenuItem onClick={() => { handleViewClick(menuTeam!); handleMenuClose() }}>
        <VisibilityIcon sx={{ mr: 1.5, fontSize: 20 }} />
        查看详情
      </MuiMenuItem>
      <MuiMenuItem onClick={() => { handleEditClick(menuTeam!); handleMenuClose() }}>
        <EditIcon sx={{ mr: 1.5, fontSize: 20 }} />
        编辑
      </MuiMenuItem>
      <MuiMenuItem onClick={() => { handleCloneClick(menuTeam!); handleMenuClose() }}>
        <ContentCopyIcon sx={{ mr: 1.5, fontSize: 20 }} />
        克隆
      </MuiMenuItem>
      <Divider />
      <MuiMenuItem onClick={() => { handleQuickRun(menuTeam!); handleMenuClose() }}>
        <PlayArrowIcon sx={{ mr: 1.5, fontSize: 20 }} color="success" />
        快速启动
      </MuiMenuItem>
      <MuiMenuItem
        onClick={() => { handleDeleteClick(menuTeam!); handleMenuClose() }}
        sx={{ color: 'error.main' }}
      >
        <DeleteIcon sx={{ mr: 1.5, fontSize: 20 }} />
        删除
      </MuiMenuItem>
    </Menu>
  )

  // 渲染统计卡片
  const renderStatsCards = () => (
    <Grid container spacing={2} sx={{ mb: 3 }}>
      <Grid item xs={6} sm={3}>
        <Paper
          sx={{
            p: 2,
            textAlign: 'center',
            borderRadius: 3,
            bgcolor: 'primary.lighter',
          }}
        >
          <Typography variant="h4" sx={{ fontWeight: 700, color: 'primary.main' }}>
            {stats.total}
          </Typography>
          <Typography variant="body2" color="text.secondary">
            总团队数
          </Typography>
        </Paper>
      </Grid>
      <Grid item xs={6} sm={3}>
        <Paper
          sx={{
            p: 2,
            textAlign: 'center',
            borderRadius: 3,
            bgcolor: 'success.lighter',
          }}
        >
          <Typography variant="h4" sx={{ fontWeight: 700, color: 'success.main' }}>
            {stats.active}
          </Typography>
          <Typography variant="body2" color="text.secondary">
            活跃
          </Typography>
        </Paper>
      </Grid>
      <Grid item xs={6} sm={3}>
        <Paper
          sx={{
            p: 2,
            textAlign: 'center',
            borderRadius: 3,
            bgcolor: 'grey.100',
          }}
        >
          <Typography variant="h4" sx={{ fontWeight: 700, color: 'text.secondary' }}>
            {stats.inactive}
          </Typography>
          <Typography variant="body2" color="text.secondary">
            停用
          </Typography>
        </Paper>
      </Grid>
      <Grid item xs={6} sm={3}>
        <Paper
          sx={{
            p: 2,
            textAlign: 'center',
            borderRadius: 3,
            bgcolor: 'warning.lighter',
          }}
        >
          <Typography variant="h4" sx={{ fontWeight: 700, color: 'warning.main' }}>
            {stats.archived}
          </Typography>
          <Typography variant="body2" color="text.secondary">
            归档
          </Typography>
        </Paper>
      </Grid>
    </Grid>
  )

  return (
    <motion.div
      initial="hidden"
      animate="visible"
      variants={containerVariants}
    >
      {/* 页面标题栏 */}
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3, flexWrap: 'wrap', gap: 2 }}>
        <Box>
          <Typography variant="h4" component="h1" sx={{ fontWeight: 700 }}>
            Agent Teams 管理
          </Typography>
          <Typography variant="body2" color="text.secondary" sx={{ mt: 0.5 }}>
            管理和协作您的智能 Agent 团队
          </Typography>
        </Box>
        <Box sx={{ display: 'flex', gap: 1, alignItems: 'center' }}>
          <Tooltip title="AI 生成团队">
            <span>
              <Button
                variant="outlined"
                startIcon={<AutoAwesomeIcon />}
                onClick={() => setAiGeneratorOpen(true)}
                sx={{ borderRadius: 2, display: { xs: 'none', sm: 'flex' } }}
              >
                AI 生成
              </Button>
            </span>
          </Tooltip>
          <Tooltip title="刷新">
            <span>
              <IconButton onClick={() => loadTeams(true)} disabled={refreshing}>
                <RefreshIcon sx={{ animation: refreshing ? 'spin 1s linear infinite' : 'none' }} />
              </IconButton>
            </span>
          </Tooltip>
          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={handleCreateClick}
            sx={{ borderRadius: 2 }}
          >
            创建团队
          </Button>
        </Box>
      </Box>

      {/* 统计卡片 */}
      {renderStatsCards()}

      {/* 视图切换标签 */}
      <Paper sx={{ mb: 3, borderRadius: 3 }}>
        <Tabs
          value={activeView}
          onChange={(_, value) => setActiveView(value)}
          variant="scrollable"
          scrollButtons="auto"
          sx={{ borderBottom: 1, borderColor: 'divider' }}
        >
          <Tab value="list" label="团队列表" icon={<ViewListIcon />} iconPosition="start" />
          <Tab value="workflow" label="工作流" icon={<InsightsIcon />} iconPosition="start" />
          <Tab value="timeline" label="时间线" icon={<TimelineIcon />} iconPosition="start" />
          <Tab value="stats" label="统计图表" icon={<TaskIcon />} iconPosition="start" />
        </Tabs>
      </Paper>

      {/* 可视化视图区域 */}
      {activeView !== 'list' && (
        <Box sx={{ mb: 3 }}>
          {activeView === 'workflow' && (
            <TeamWorkflow
              agents={mockAgents}
              workflowType="sequential"
              height={450}
            />
          )}
          {activeView === 'timeline' && (
            <TaskTimeline
              events={[]}
              maxItems={8}
            />
          )}
          {activeView === 'stats' && (
            <TeamStatsChart
              stats={{
                totalTasks: stats.total,
                completedTasks: teams.filter(t => t.status === 'archived').length,
                failedTasks: 0,
                pendingTasks: teams.filter(t => t.status === 'pending').length,
                processingTasks: teams.filter(t => t.status === 'active').length,
                totalCost: 0,
                avgDuration: 0,
              }}
              height={350}
            />
          )}
        </Box>
      )}

      {/* 筛选和视图控制栏 */}
      <Paper
        sx={{
          p: 2,
          mb: 3,
          borderRadius: 3,
          display: 'flex',
          gap: 2,
          flexWrap: 'wrap',
          alignItems: 'center',
        }}
      >
        {/* 搜索框 */}
        <TextField
          placeholder="搜索团队..."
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

        {/* 状态筛选 */}
        <FormControl size="small" sx={{ minWidth: 120 }}>
          <InputLabel>状态</InputLabel>
          <Select
            value={statusFilter}
            label="状态"
            onChange={(e) => setStatusFilter(e.target.value)}
          >
            <MenuItem value="all">全部</MenuItem>
            {statusOptions.map((option) => (
              <MenuItem key={option.value} value={option.value}>
                {option.label}
              </MenuItem>
            ))}
          </Select>
        </FormControl>

        {/* 工作流类型筛选 */}
        <FormControl size="small" sx={{ minWidth: 120 }}>
          <InputLabel>工作流</InputLabel>
          <Select
            value={workflowFilter}
            label="工作流"
            onChange={(e) => setWorkflowFilter(e.target.value)}
          >
            <MenuItem value="all">全部</MenuItem>
            {workflowTypeOptions.map((option) => (
              <MenuItem key={option.value} value={option.value}>
                {option.label}
              </MenuItem>
            ))}
          </Select>
        </FormControl>

        <Box sx={{ flexGrow: 1 }} />

        {/* 视图切换 */}
        <ToggleButtonGroup
          value={viewMode}
          exclusive
          onChange={(_, value) => value && setViewMode(value)}
          size="small"
          sx={{ bgcolor: 'action.hover', borderRadius: 2 }}
        >
          <ToggleButton value="list" sx={{ px: 2 }}>
            <ViewListIcon fontSize="small" sx={{ mr: 0.5 }} />
            列表
          </ToggleButton>
          <ToggleButton value="grid" sx={{ px: 2 }}>
            <ViewModuleIcon fontSize="small" sx={{ mr: 0.5 }} />
            网格
          </ToggleButton>
        </ToggleButtonGroup>
      </Paper>

      {/* 内容区域 */}
      {error ? (
        <Alert severity="error" sx={{ mb: 3, borderRadius: 2 }}>
          {error}
        </Alert>
      ) : viewMode === 'list' ? (
        /* 列表视图 */
        <Paper sx={{ borderRadius: 3, overflow: 'hidden' }}>
          <Box sx={{ height: 'auto', minHeight: 400, width: '100%' }}>
            <DataGrid
              rows={filteredTeams}
              columns={columns}
              loading={loading || refreshing}
              getRowId={(row) => row.id}
              rowCount={filteredTeams.length}
              paginationMode="client"
              initialState={{
                pagination: {
                  paginationModel: { pageSize: 10 },
                },
              }}
              pageSizeOptions={[10, 25, 50]}
              disableRowSelectionOnClick
              localeText={{
                noRowsLabel: filteredTeams.length === 0 && searchQuery ? '未找到匹配的团队' : '暂无团队数据',
                noResultsOverlayLabel: '未找到团队',
              }}
              sx={{
                border: 'none',
                '& .MuiDataGrid-columnHeaders': {
                  bgcolor: 'grey.50',
                  borderBottom: 1,
                  borderColor: 'divider',
                },
                '& .MuiDataGrid-cell': {
                  borderBottom: 1,
                  borderColor: 'divider',
                },
                '& .MuiDataGrid-main': { minHeight: 300 },
              }}
            />
          </Box>
        </Paper>
      ) : (
        /* 网格视图 */
        <motion.div
          variants={containerVariants}
          initial="hidden"
          animate="visible"
        >
          {filteredTeams.length > 0 ? (
            <Grid container spacing={3}>
              {filteredTeams.map((team, index) => renderTeamCard(team, index))}
            </Grid>
          ) : (
            <Box sx={{ py: 8 }}>
              <EmptyState
                title={searchQuery ? '未找到团队' : '暂无团队'}
                description={searchQuery ? '尝试其他搜索条件或清除筛选' : '创建您的第一个 Agent 团队开始协作吧！'}
                primaryAction={
                  !searchQuery
                    ? {
                        label: '创建团队',
                        onClick: handleCreateClick,
                      }
                    : undefined
                }
                secondaryAction={
                  searchQuery
                    ? {
                        label: '清除搜索',
                        onClick: () => setSearchQuery(''),
                      }
                    : undefined
                }
              />
            </Box>
          )}
        </motion.div>
      )}

      {/* 操作菜单 */}
      {renderMenu()}

      {/* 创建对话框 */}
      <Dialog open={createDialogOpen} onClose={() => setCreateDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>创建新团队</DialogTitle>
        <DialogContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
            <TextField
              autoFocus
              fullWidth
              label="团队名称"
              value={formData.name}
              onChange={(e) => setFormData(prev => ({ ...prev, name: e.target.value }))}
              required
              error={!formData.name.trim()}
              helperText={!formData.name.trim() ? '团队名称不能为空' : ''}
            />
            <TextField
              fullWidth
              label="描述"
              value={formData.description}
              onChange={(e) => setFormData(prev => ({ ...prev, description: e.target.value }))}
              multiline
              rows={3}
            />
            <FormControl fullWidth>
              <InputLabel>工作流类型</InputLabel>
              <Select
                value={formData.workflowType}
                label="工作流类型"
                onChange={(e) => setFormData(prev => ({ ...prev, workflowType: e.target.value }))}
              >
                {workflowTypeOptions.map((option) => (
                  <MenuItem key={option.value} value={option.value}>
                    {option.label}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>
            <TextField
              fullWidth
              label="工作流配置 (JSON)"
              value={formData.workflowConfig}
              onChange={(e) => setFormData(prev => ({ ...prev, workflowConfig: e.target.value }))}
              multiline
              rows={4}
              helperText="可选的 JSON 格式工作流配置"
            />
            <FormControl fullWidth>
              <InputLabel>状态</InputLabel>
              <Select
                value={formData.status}
                label="状态"
                onChange={(e) => setFormData(prev => ({ ...prev, status: e.target.value }))}
              >
                {statusOptions.map((option) => (
                  <MenuItem key={option.value} value={option.value}>
                    {option.label}
                  </MenuItem>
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
            disabled={!formData.name.trim()}
            sx={{ borderRadius: 2, px: 3 }}
          >
            创建
          </Button>
        </DialogActions>
      </Dialog>

      {/* 编辑对话框 */}
      <Dialog open={editDialogOpen} onClose={() => setEditDialogOpen(false)} maxWidth="sm" fullWidth>
        <DialogTitle>编辑团队</DialogTitle>
        <DialogContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
            <TextField
              autoFocus
              fullWidth
              label="团队名称"
              value={formData.name}
              onChange={(e) => setFormData(prev => ({ ...prev, name: e.target.value }))}
              required
              error={!formData.name.trim()}
              helperText={!formData.name.trim() ? '团队名称不能为空' : ''}
            />
            <TextField
              fullWidth
              label="描述"
              value={formData.description}
              onChange={(e) => setFormData(prev => ({ ...prev, description: e.target.value }))}
              multiline
              rows={3}
            />
            <FormControl fullWidth>
              <InputLabel>工作流类型</InputLabel>
              <Select
                value={formData.workflowType}
                label="工作流类型"
                onChange={(e) => setFormData(prev => ({ ...prev, workflowType: e.target.value }))}
              >
                {workflowTypeOptions.map((option) => (
                  <MenuItem key={option.value} value={option.value}>
                    {option.label}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>
            <TextField
              fullWidth
              label="工作流配置 (JSON)"
              value={formData.workflowConfig}
              onChange={(e) => setFormData(prev => ({ ...prev, workflowConfig: e.target.value }))}
              multiline
              rows={4}
              helperText="可选的 JSON 格式工作流配置"
            />
            <FormControl fullWidth>
              <InputLabel>状态</InputLabel>
              <Select
                value={formData.status}
                label="状态"
                onChange={(e) => setFormData(prev => ({ ...prev, status: e.target.value }))}
              >
                {statusOptions.map((option) => (
                  <MenuItem key={option.value} value={option.value}>
                    {option.label}
                  </MenuItem>
                ))}
              </Select>
            </FormControl>
          </Box>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 3 }}>
          <Button onClick={() => setEditDialogOpen(false)}>取消</Button>
          <Button
            onClick={handleEditSubmit}
            variant="contained"
            disabled={!formData.name.trim()}
            sx={{ borderRadius: 2, px: 3 }}
          >
            保存
          </Button>
        </DialogActions>
      </Dialog>

      {/* 删除确认对话框 */}
      <DeleteConfirmDialog
        open={deleteDialogOpen}
        onClose={() => setDeleteDialogOpen(false)}
        onConfirm={handleDeleteConfirm}
        itemName={selectedTeam?.name}
        itemType="团队"
      />

      {/* 查看对话框 */}
      <Dialog open={viewDialogOpen} onClose={() => setViewDialogOpen(false)} maxWidth="md" fullWidth>
        <DialogTitle>团队详情</DialogTitle>
        <DialogContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
            <Box>
              <Typography variant="subtitle2" color="text.secondary">团队名称</Typography>
              <Typography fontWeight={600}>{selectedTeam?.name}</Typography>
            </Box>
            <Box>
              <Typography variant="subtitle2" color="text.secondary">描述</Typography>
              <Typography>{selectedTeam?.description || '-'}</Typography>
            </Box>
            <Box>
              <Typography variant="subtitle2" color="text.secondary">工作流类型</Typography>
              <Typography>
                {workflowTypeOptions.find(o => o.value === selectedTeam?.workflowType)?.label || selectedTeam?.workflowType}
              </Typography>
            </Box>
            <Box>
              <Typography variant="subtitle2" color="text.secondary">工作流配置</Typography>
              <Typography
                component="pre"
                sx={{
                  bgcolor: 'grey.100',
                  p: 2,
                  borderRadius: 2,
                  fontSize: '0.8125rem',
                  overflow: 'auto',
                  maxHeight: 200,
                  whiteSpace: 'pre-wrap',
                  wordBreak: 'break-all',
                }}
              >
                {selectedTeam?.workflowConfig || '-'}
              </Typography>
            </Box>
            <Box>
              <Typography variant="subtitle2" color="text.secondary">状态</Typography>
              <TeamStatusBadge status={selectedTeam?.status as 'active' | 'inactive' | 'archived'} size="medium" />
            </Box>
            <Box>
              <Typography variant="subtitle2" color="text.secondary">创建时间</Typography>
              <Typography>{selectedTeam?.createdAt ? new Date(selectedTeam.createdAt).toLocaleString('zh-CN') : '-'}</Typography>
            </Box>
            <Box>
              <Typography variant="subtitle2" color="text.secondary">更新时间</Typography>
              <Typography>{selectedTeam?.updatedAt ? new Date(selectedTeam.updatedAt).toLocaleString('zh-CN') : '-'}</Typography>
            </Box>
            {selectedTeam?.agents && selectedTeam.agents.length > 0 && (
              <Box>
                <Typography variant="subtitle2" color="text.secondary">Agent 列表</Typography>
                <Box sx={{ mt: 1 }}>
                  {selectedTeam.agents.map((agent, index) => (
                    <Chip
                      key={agent.id}
                      label={`${index + 1}. ${agent.name} (${agent.role})`}
                      size="small"
                      sx={{ m: 0.5, borderRadius: 1 }}
                    />
                  ))}
                </Box>
              </Box>
            )}
          </Box>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 3 }}>
          <Button onClick={() => setViewDialogOpen(false)}>关闭</Button>
          <Button
            onClick={handleViewTeamDetails}
            variant="contained"
            sx={{ borderRadius: 2, px: 3 }}
          >
            进入团队页面
          </Button>
        </DialogActions>
      </Dialog>

      {/* Snackbar 通知 */}
      <Snackbar
        open={snackbar.open}
        autoHideDuration={4000}
        onClose={handleCloseSnackbar}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
      >
        <Alert
          onClose={handleCloseSnackbar}
          severity={snackbar.severity}
          sx={{ width: '100%', borderRadius: 2 }}
        >
          {snackbar.message}
        </Alert>
      </Snackbar>

      {/* AI 生成对话框 */}
      <Dialog
        open={aiGeneratorOpen}
        onClose={() => setAiGeneratorOpen(false)}
        maxWidth="md"
        fullWidth
      >
        <DialogTitle>AI 生成团队</DialogTitle>
        <DialogContent>
          <AIGenerator
            type="team"
            onGenerated={(data) => {
              // 保存生成的团队配置
              setGeneratedTeamConfig(data as GeneratedTeam)
              
              // 自动填充表单
              setFormData({
                name: data.name,
                description: data.description || '',
                workflowType: data.workflowType === 'sequential' ? 'sequential' : data.workflowType === 'parallel' ? 'parallel' : 'conditional',
                workflowConfig: data.workflowConfig || '',
                status: 'active',
              })
              
              setAiGeneratorOpen(false)
              setCreateDialogOpen(true)
              showSnackbar('团队配置已生成，请检查并提交', 'success')
            }}
          />
        </DialogContent>
        <DialogActions sx={{ p: 3 }}>
          <Button onClick={() => setAiGeneratorOpen(false)}>关闭</Button>
        </DialogActions>
      </Dialog>
    </motion.div>
  )
}
