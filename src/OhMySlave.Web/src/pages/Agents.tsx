import { useState, useEffect, useCallback, useMemo } from 'react'
import { motion, type Variants } from 'framer-motion'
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
  Switch,
  FormControlLabel,
  Grid,
  Paper,
  Slider,
  InputAdornment,
  Avatar,
  Card,
  CardContent,
  CardActions,
  Skeleton,
  ToggleButtonGroup,
  ToggleButton,
  Menu,
  MenuItem as MuiMenuItem,
  Divider,
  Checkbox,
  ListItemText,
} from '@mui/material'
import {
  DataGrid,
  GridColDef,
  GridRenderCellParams,
} from '@mui/x-data-grid'
import AddIcon from '@mui/icons-material/Add'
import EditIcon from '@mui/icons-material/Edit'
import DeleteIcon from '@mui/icons-material/Delete'
import RefreshIcon from '@mui/icons-material/Refresh'
import PsychologyIcon from '@mui/icons-material/Psychology'
import SearchIcon from '@mui/icons-material/Search'
import ViewListIcon from '@mui/icons-material/ViewList'
import ViewModuleIcon from '@mui/icons-material/ViewModule'
import MoreVertIcon from '@mui/icons-material/MoreVert'
import ContentCopyIcon from '@mui/icons-material/ContentCopy'
import SmartToyIcon from '@mui/icons-material/SmartToy'
import GroupsIcon from '@mui/icons-material/Groups'
import CloudIcon from '@mui/icons-material/Cloud'
import { agentService } from '../services/agentService'
import { teamService } from '../services/teams'
import { llmProviderService } from '../services/llmProviders'
import type { Agent, AgentTeam, LlmProvider } from '../types'
import { DeleteConfirmDialog, EmptyState, AgentStatusBadge } from '../components'

const roleOptions = [
  { value: 'researcher', label: '研究员' },
  { value: 'writer', label: '写作者' },
  { value: 'reviewer', label: '审核员' },
  { value: 'coder', label: '程序员' },
  { value: 'analyst', label: '分析师' },
  { value: 'translator', label: '翻译员' },
  { value: 'summarizer', label: '摘要员' },
  { value: 'custom', label: '自定义' },
]

const commonTools = [
  'web_search',
  'code_interpreter',
  'file_reader',
  'image_generator',
  'calculator',
  'database_query',
]

interface AgentFormData {
  teamId: string
  name: string
  role: string
  systemPrompt: string
  llmProviderId: string
  modelName: string
  temperature: number
  maxTokens: number
  tools: string[]
  isActive: boolean
}

const initialFormData: AgentFormData = {
  teamId: '',
  name: '',
  role: 'custom',
  systemPrompt: '',
  llmProviderId: '',
  modelName: '',
  temperature: 0.7,
  maxTokens: 2048,
  tools: [],
  isActive: true,
}

// 动画变体
const containerVariants: Variants = {
  hidden: { opacity: 0 },
  visible: {
    opacity: 1,
    transition: { staggerChildren: 0.05 },
  },
}

const itemVariants: Variants = {
  hidden: { opacity: 0, y: 20 },
  visible: {
    opacity: 1,
    y: 0,
    transition: { duration: 0.3 },
  },
}

export default function Agents() {
  const [agents, setAgents] = useState<Agent[]>([])
  const [teams, setTeams] = useState<AgentTeam[]>([])
  const [providers, setProviders] = useState<LlmProvider[]>([])
  const [loading, setLoading] = useState(true)
  const [refreshing, setRefreshing] = useState(false)
  const [error, setError] = useState<string | null>(null)

  // 视图模式
  const [viewMode, setViewMode] = useState<'grid' | 'list'>('list')
  
  // 搜索和筛选
  const [searchQuery, setSearchQuery] = useState('')
  const [roleFilter, setRoleFilter] = useState<string>('all')
  const [statusFilter, setStatusFilter] = useState<string>('all')

  // Dialog states
  const [createDialogOpen, setCreateDialogOpen] = useState(false)
  const [editDialogOpen, setEditDialogOpen] = useState(false)
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false)
  const [selectedAgent, setSelectedAgent] = useState<Agent | null>(null)

  // Form state
  const [formData, setFormData] = useState<AgentFormData>(initialFormData)

  // Menu state
  const [anchorEl, setAnchorEl] = useState<null | HTMLElement>(null)
  const [menuAgent, setMenuAgent] = useState<Agent | null>(null)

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

  const loadAgents = useCallback(async (isRefresh = false) => {
    try {
      if (isRefresh) {
        setRefreshing(true)
      } else {
        setLoading(true)
      }
      setError(null)
      const data = await agentService.getAll()
      setAgents(data)
    } catch (err) {
      const message = err instanceof Error ? err.message : '加载 Agent 列表失败'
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

  const loadProviders = useCallback(async () => {
    try {
      const data = await llmProviderService.getAll()
      setProviders(data.filter(p => p.isEnabled))
    } catch (err) {
      console.error('加载提供商列表失败:', err)
    }
  }, [])

  useEffect(() => {
    Promise.all([loadAgents(), loadTeams(), loadProviders()])
  }, [loadAgents, loadTeams, loadProviders])

  // 筛选后的 Agent 列表
  const filteredAgents = useMemo(() => {
    return agents.filter((agent) => {
      const matchesSearch = searchQuery === '' ||
        agent.name.toLowerCase().includes(searchQuery.toLowerCase()) ||
        agent.role.toLowerCase().includes(searchQuery.toLowerCase())
      
      const matchesRole = roleFilter === 'all' || agent.role === roleFilter
      const matchesStatus = statusFilter === 'all' || 
        (statusFilter === 'active' && agent.isActive) ||
        (statusFilter === 'inactive' && !agent.isActive)
      
      return matchesSearch && matchesRole && matchesStatus
    })
  }, [agents, searchQuery, roleFilter, statusFilter])

  // 统计信息
  const stats = useMemo(() => {
    const total = agents.length
    const active = agents.filter(a => a.isActive).length
    const inactive = total - active
    const byRole = roleOptions.map(role => ({
      role: role.label,
      count: agents.filter(a => a.role === role.value).length,
    }))

    return { total, active, inactive, byRole }
  }, [agents])

  const handleCreateClick = () => {
    setFormData(initialFormData)
    setCreateDialogOpen(true)
  }

  const handleEditClick = (agent: Agent) => {
    setSelectedAgent(agent)
    setFormData({
      teamId: agent.teamId,
      name: agent.name,
      role: agent.role,
      systemPrompt: agent.systemPrompt || '',
      llmProviderId: agent.llmProviderId,
      modelName: agent.modelName,
      temperature: agent.temperature,
      maxTokens: agent.maxTokens || 2048,
      tools: agent.tools || [],
      isActive: agent.isActive,
    })
    setEditDialogOpen(true)
  }

  const handleDeleteClick = (agent: Agent) => {
    setSelectedAgent(agent)
    setDeleteDialogOpen(true)
  }

  const handleCloneClick = (agent: Agent) => {
    setFormData({
      teamId: agent.teamId,
      name: `${agent.name} (副本)`,
      role: agent.role,
      systemPrompt: agent.systemPrompt || '',
      llmProviderId: agent.llmProviderId,
      modelName: agent.modelName,
      temperature: agent.temperature,
      maxTokens: agent.maxTokens || 2048,
      tools: agent.tools || [],
      isActive: false,
    })
    setCreateDialogOpen(true)
    setAnchorEl(null)
  }

  const handleMenuOpen = (event: React.MouseEvent<HTMLElement>, agent: Agent) => {
    setAnchorEl(event.currentTarget)
    setMenuAgent(agent)
  }

  const handleMenuClose = () => {
    setAnchorEl(null)
    setMenuAgent(null)
  }

  const handleCreateSubmit = async () => {
    try {
      await agentService.create(formData.teamId, {
        ...formData,
        orderIndex: agents.length,
      })
      showSnackbar('Agent 创建成功', 'success')
      setCreateDialogOpen(false)
      loadAgents()
    } catch (err) {
      const message = err instanceof Error ? err.message : '创建 Agent 失败'
      showSnackbar(message, 'error')
    }
  }

  const handleEditSubmit = async () => {
    if (!selectedAgent) return
    try {
      await agentService.update(selectedAgent.id, formData)
      showSnackbar('Agent 更新成功', 'success')
      setEditDialogOpen(false)
      loadAgents()
    } catch (err) {
      const message = err instanceof Error ? err.message : '更新 Agent 失败'
      showSnackbar(message, 'error')
    }
  }

  const handleDeleteConfirm = async () => {
    if (!selectedAgent) return
    try {
      await agentService.delete(selectedAgent.id)
      showSnackbar('Agent 删除成功', 'success')
      setDeleteDialogOpen(false)
      loadAgents()
    } catch (err) {
      const message = err instanceof Error ? err.message : '删除 Agent 失败'
      showSnackbar(message, 'error')
    }
  }

  const handleToggleAgent = async (agent: Agent) => {
    try {
      await agentService.toggleStatus(agent.id, agent.isActive)
      showSnackbar(`Agent 已${agent.isActive ? '禁用' : '启用'}`, 'info')
      loadAgents()
    } catch (err) {
      const message = err instanceof Error ? err.message : '切换状态失败'
      showSnackbar(message, 'error')
    }
  }

  // 表格列定义
  const columns: GridColDef[] = useMemo(() => [
    {
      field: 'name',
      headerName: '名称',
      flex: 1,
      minWidth: 180,
      renderCell: (params: GridRenderCellParams) => (
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
          <Avatar
            sx={{
              width: 40,
              height: 40,
              bgcolor: params.row.isActive ? 'success.light' : 'grey.200',
              color: params.row.isActive ? 'success.main' : 'grey.500',
            }}
          >
            <PsychologyIcon fontSize="small" />
          </Avatar>
          <Box>
            <Typography variant="body2" fontWeight={600}>
              {params.value}
            </Typography>
            <Typography variant="caption" color="text.secondary">
              {roleOptions.find(r => r.value === params.row.role)?.label || params.row.role}
            </Typography>
          </Box>
        </Box>
      ),
    },
    {
      field: 'role',
      headerName: '角色',
      width: 120,
      renderCell: (params: GridRenderCellParams) => (
        <Chip
          label={roleOptions.find(r => r.value === params.value)?.label || params.value}
          size="small"
          variant="outlined"
          sx={{ borderRadius: 1, fontWeight: 500 }}
        />
      ),
    },
    {
      field: 'teamId',
      headerName: '所属团队',
      width: 150,
      renderCell: (params: GridRenderCellParams) => {
        const team = teams.find(t => t.id === params.value)
        return team ? (
          <Chip label={team.name} size="small" variant="outlined" sx={{ borderRadius: 1 }} />
        ) : (
          <Typography variant="body2" color="text.secondary">-</Typography>
        )
      },
    },
    {
      field: 'modelName',
      headerName: '模型',
      flex: 1,
      minWidth: 150,
      renderCell: (params: GridRenderCellParams) => (
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
          <CloudIcon fontSize="small" color="action" />
          <Typography variant="body2">{params.value}</Typography>
        </Box>
      ),
    },
    {
      field: 'temperature',
      headerName: '温度',
      width: 100,
      renderCell: (params: GridRenderCellParams) => (
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
          <Slider
            value={params.value as number ?? 0.7}
            disabled
            sx={{ width: 60, py: 1 }}
          />
          <Typography variant="body2" sx={{ minWidth: 30 }}>
            {(params.value as number ?? 0.7).toFixed(1)}
          </Typography>
        </Box>
      ),
    },
    {
      field: 'isActive',
      headerName: '状态',
      width: 100,
      renderCell: (params: GridRenderCellParams) => (
        <AgentStatusBadge isActive={params.value as boolean} size="small" />
      ),
    },
    {
      field: 'actions',
      headerName: '操作',
      width: 100,
      renderCell: (params: GridRenderCellParams) => (
        <IconButton size="small" onClick={(e) => handleMenuOpen(e, params.row as Agent)}>
          <MoreVertIcon fontSize="small" />
        </IconButton>
      ),
    },
  ], [teams])

  // 渲染 Agent 卡片
  const renderAgentCard = (agent: Agent, index: number) => (
    <motion.div
      key={agent.id}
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
                bgcolor: agent.isActive ? 'success.light' : 'grey.200',
                color: agent.isActive ? 'success.main' : 'grey.500',
              }}
            >
              <PsychologyIcon />
            </Avatar>
            <AgentStatusBadge isActive={agent.isActive} />
          </Box>
          
          <Typography variant="h6" sx={{ fontWeight: 600, mb: 0.5 }}>
            {agent.name}
          </Typography>
          
          <Chip
            label={roleOptions.find(r => r.value === agent.role)?.label || agent.role}
            size="small"
            sx={{ mb: 2, borderRadius: 1, fontWeight: 500 }}
          />

          <Box sx={{ mb: 2 }}>
            <Typography variant="caption" color="text.secondary">
              所属团队
            </Typography>
            <Typography variant="body2" fontWeight={500}>
              {teams.find(t => t.id === agent.teamId)?.name || '-'}
            </Typography>
          </Box>

          <Box>
            <Typography variant="caption" color="text.secondary">
              模型
            </Typography>
            <Typography variant="body2">{agent.modelName}</Typography>
          </Box>

          <Box sx={{ mt: 2 }}>
            <Typography variant="caption" color="text.secondary">
              温度：{agent.temperature.toFixed(1)}
            </Typography>
          </Box>

          {agent.tools && agent.tools.length > 0 && (
            <Box sx={{ mt: 2, display: 'flex', gap: 0.5, flexWrap: 'wrap' }}>
              {agent.tools.slice(0, 3).map((tool) => (
                <Chip key={tool} label={tool} size="small" variant="outlined" sx={{ borderRadius: 1 }} />
              ))}
              {agent.tools.length > 3 && (
                <Chip label={`+${agent.tools.length - 3}`} size="small" color="default" />
              )}
            </Box>
          )}
        </CardContent>

        <CardActions sx={{ p: 2, pt: 0 }}>
          <Button
            size="small"
            color={agent.isActive ? 'warning' : 'success'}
            onClick={() => handleToggleAgent(agent)}
            sx={{ flex: 1 }}
          >
            {agent.isActive ? '禁用' : '启用'}
          </Button>
          <IconButton size="small" onClick={(e) => handleMenuOpen(e, agent)}>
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
      <MuiMenuItem onClick={() => { handleEditClick(menuAgent!); handleMenuClose() }}>
        <EditIcon sx={{ mr: 1.5, fontSize: 20 }} />
        编辑
      </MuiMenuItem>
      <MuiMenuItem onClick={() => { handleCloneClick(menuAgent!); handleMenuClose() }}>
        <ContentCopyIcon sx={{ mr: 1.5, fontSize: 20 }} />
        克隆
      </MuiMenuItem>
      <Divider />
      <MuiMenuItem
        onClick={() => { handleDeleteClick(menuAgent!); handleMenuClose() }}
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
          Agent 管理
        </Typography>
        <Box sx={{ display: 'flex', gap: 1 }}>
          <Tooltip title="刷新">
            <span>
              <IconButton onClick={() => loadAgents(true)} disabled={refreshing}>
                <RefreshIcon sx={{ animation: refreshing ? 'spin 1s linear infinite' : 'none' }} />
              </IconButton>
            </span>
          </Tooltip>
          <Button variant="contained" startIcon={<AddIcon />} onClick={handleCreateClick} sx={{ borderRadius: 2 }}>
            创建 Agent
          </Button>
        </Box>
      </Box>

      {/* 统计卡片 */}
      <Grid container spacing={2} sx={{ mb: 3 }}>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'primary.lighter' }}>
            <Typography variant="h4" sx={{ fontWeight: 700, color: 'primary.main' }}>{stats.total}</Typography>
            <Typography variant="body2" color="text.secondary">总 Agent 数</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'success.lighter' }}>
            <Typography variant="h4" sx={{ fontWeight: 700, color: 'success.main' }}>{stats.active}</Typography>
            <Typography variant="body2" color="text.secondary">活跃</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'grey.100' }}>
            <Typography variant="h4" sx={{ fontWeight: 700, color: 'text.secondary' }}>{stats.inactive}</Typography>
            <Typography variant="body2" color="text.secondary">停用</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center', borderRadius: 3, bgcolor: 'info.lighter' }}>
            <Typography variant="h6" sx={{ fontWeight: 700, color: 'info.main' }}>
              {stats.byRole.filter(r => r.count > 0).length}
            </Typography>
            <Typography variant="body2" color="text.secondary">不同角色</Typography>
          </Paper>
        </Grid>
      </Grid>

      {/* 筛选和视图控制栏 */}
      <Paper sx={{ p: 2, mb: 3, borderRadius: 3, display: 'flex', gap: 2, flexWrap: 'wrap', alignItems: 'center' }}>
        <TextField
          placeholder="搜索 Agent..."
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
          <InputLabel>角色</InputLabel>
          <Select value={roleFilter} label="角色" onChange={(e) => setRoleFilter(e.target.value)}>
            <MenuItem value="all">全部</MenuItem>
            {roleOptions.map((option) => (
              <MenuItem key={option.value} value={option.value}>{option.label}</MenuItem>
            ))}
          </Select>
        </FormControl>

        <FormControl size="small" sx={{ minWidth: 100 }}>
          <InputLabel>状态</InputLabel>
          <Select value={statusFilter} label="状态" onChange={(e) => setStatusFilter(e.target.value)}>
            <MenuItem value="all">全部</MenuItem>
            <MenuItem value="active">活跃</MenuItem>
            <MenuItem value="inactive">停用</MenuItem>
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
              rows={filteredAgents}
              columns={columns}
              loading={loading || refreshing}
              getRowId={(row) => row.id}
              rowCount={filteredAgents.length}
              paginationMode="client"
              initialState={{
                pagination: { paginationModel: { pageSize: 10 } },
              }}
              pageSizeOptions={[10, 25, 50]}
              disableRowSelectionOnClick
              localeText={{
                noRowsLabel: filteredAgents.length === 0 && searchQuery ? '未找到匹配的 Agent' : '暂无 Agent 数据',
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
          {filteredAgents.length > 0 ? (
            <Grid container spacing={3}>
              {filteredAgents.map((agent, index) => renderAgentCard(agent, index))}
            </Grid>
          ) : (
            <Box sx={{ py: 8 }}>
              <EmptyState
                title={searchQuery ? '未找到 Agent' : '暂无 Agent'}
                description={searchQuery ? '尝试其他搜索条件或清除筛选' : '创建您的第一个 Agent 吧！'}
                primaryAction={!searchQuery ? { label: '创建 Agent', onClick: handleCreateClick } : undefined}
                secondaryAction={searchQuery ? { label: '清除搜索', onClick: () => setSearchQuery('') } : undefined}
              />
            </Box>
          )}
        </motion.div>
      )}

      {/* 操作菜单 */}
      {renderMenu()}

      {/* 创建对话框 */}
      <Dialog open={createDialogOpen} onClose={() => setCreateDialogOpen(false)} maxWidth="md" fullWidth>
        <DialogTitle>创建新 Agent</DialogTitle>
        <DialogContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
            <Grid container spacing={2}>
              <Grid item xs={12} sm={6}>
                <TextField
                  autoFocus
                  fullWidth
                  label="Agent 名称"
                  value={formData.name}
                  onChange={(e) => setFormData(prev => ({ ...prev, name: e.target.value }))}
                  required
                />
              </Grid>
              <Grid item xs={12} sm={6}>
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
              </Grid>
              <Grid item xs={12} sm={6}>
                <FormControl fullWidth required>
                  <InputLabel>角色</InputLabel>
                  <Select
                    value={formData.role}
                    label="角色"
                    onChange={(e) => setFormData(prev => ({ ...prev, role: e.target.value }))}
                  >
                    {roleOptions.map((option) => (
                      <MenuItem key={option.value} value={option.value}>{option.label}</MenuItem>
                    ))}
                  </Select>
                </FormControl>
              </Grid>
              <Grid item xs={12} sm={6}>
                <FormControl fullWidth required>
                  <InputLabel>LLM 提供商</InputLabel>
                  <Select
                    value={formData.llmProviderId}
                    label="LLM 提供商"
                    onChange={(e) => setFormData(prev => ({ ...prev, llmProviderId: e.target.value }))}
                  >
                    {providers.map((provider) => (
                      <MenuItem key={provider.id} value={provider.id}>{provider.name}</MenuItem>
                    ))}
                  </Select>
                </FormControl>
              </Grid>
              <Grid item xs={12}>
                <TextField
                  fullWidth
                  label="模型名称"
                  value={formData.modelName}
                  onChange={(e) => setFormData(prev => ({ ...prev, modelName: e.target.value }))}
                  placeholder="例如：gpt-4, claude-3-opus"
                  required
                />
              </Grid>
              <Grid item xs={12}>
                <TextField
                  fullWidth
                  label="系统提示词"
                  value={formData.systemPrompt}
                  onChange={(e) => setFormData(prev => ({ ...prev, systemPrompt: e.target.value }))}
                  multiline
                  rows={4}
                  placeholder="定义 Agent 的行为和角色..."
                />
              </Grid>
              <Grid item xs={12} sm={6}>
                <Typography id="temperature-slider" gutterBottom>
                  温度：{formData.temperature.toFixed(1)}
                </Typography>
                <Slider
                  value={formData.temperature}
                  onChange={(_, value) => setFormData(prev => ({ ...prev, temperature: value as number }))}
                  step={0.1}
                  marks
                  min={0}
                  max={2}
                  valueLabelDisplay="auto"
                />
              </Grid>
              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  label="最大 Token 数"
                  type="number"
                  value={formData.maxTokens}
                  onChange={(e) => setFormData(prev => ({ ...prev, maxTokens: Number(e.target.value) }))}
                />
              </Grid>
              <Grid item xs={12}>
                <FormControl fullWidth>
                  <InputLabel>工具</InputLabel>
                  <Select
                    multiple
                    value={formData.tools}
                    onChange={(e) => setFormData(prev => ({ ...prev, tools: e.target.value as string[] }))}
                    renderValue={(selected) => (
                      <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 0.5 }}>
                        {selected.map((value) => (
                          <Chip key={value} label={value} size="small" variant="outlined" />
                        ))}
                      </Box>
                    )}
                    label="工具"
                  >
                    {commonTools.map((tool) => (
                      <MenuItem key={tool} value={tool}>
                        <Checkbox checked={formData.tools.indexOf(tool) > -1} size="small" />
                        <ListItemText primary={tool} />
                      </MenuItem>
                    ))}
                  </Select>
                </FormControl>
              </Grid>
              <Grid item xs={12}>
                <FormControlLabel
                  control={
                    <Switch
                      checked={formData.isActive}
                      onChange={(e) => setFormData(prev => ({ ...prev, isActive: e.target.checked }))}
                      color="primary"
                    />
                  }
                  label="启用此 Agent"
                />
              </Grid>
            </Grid>
          </Box>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 3 }}>
          <Button onClick={() => setCreateDialogOpen(false)}>取消</Button>
          <Button
            onClick={handleCreateSubmit}
            variant="contained"
            disabled={!formData.name.trim() || !formData.teamId || !formData.llmProviderId}
            sx={{ borderRadius: 2, px: 3 }}
          >
            创建
          </Button>
        </DialogActions>
      </Dialog>

      {/* 编辑对话框 */}
      <Dialog open={editDialogOpen} onClose={() => setEditDialogOpen(false)} maxWidth="md" fullWidth>
        <DialogTitle>编辑 Agent</DialogTitle>
        <DialogContent>
          <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
            <Grid container spacing={2}>
              <Grid item xs={12} sm={6}>
                <TextField
                  autoFocus
                  fullWidth
                  label="Agent 名称"
                  value={formData.name}
                  onChange={(e) => setFormData(prev => ({ ...prev, name: e.target.value }))}
                  required
                />
              </Grid>
              <Grid item xs={12} sm={6}>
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
              </Grid>
              <Grid item xs={12} sm={6}>
                <FormControl fullWidth required>
                  <InputLabel>角色</InputLabel>
                  <Select
                    value={formData.role}
                    label="角色"
                    onChange={(e) => setFormData(prev => ({ ...prev, role: e.target.value }))}
                  >
                    {roleOptions.map((option) => (
                      <MenuItem key={option.value} value={option.value}>{option.label}</MenuItem>
                    ))}
                  </Select>
                </FormControl>
              </Grid>
              <Grid item xs={12} sm={6}>
                <FormControl fullWidth required>
                  <InputLabel>LLM 提供商</InputLabel>
                  <Select
                    value={formData.llmProviderId}
                    label="LLM 提供商"
                    onChange={(e) => setFormData(prev => ({ ...prev, llmProviderId: e.target.value }))}
                  >
                    {providers.map((provider) => (
                      <MenuItem key={provider.id} value={provider.id}>{provider.name}</MenuItem>
                    ))}
                  </Select>
                </FormControl>
              </Grid>
              <Grid item xs={12}>
                <TextField
                  fullWidth
                  label="模型名称"
                  value={formData.modelName}
                  onChange={(e) => setFormData(prev => ({ ...prev, modelName: e.target.value }))}
                  required
                />
              </Grid>
              <Grid item xs={12}>
                <TextField
                  fullWidth
                  label="系统提示词"
                  value={formData.systemPrompt}
                  onChange={(e) => setFormData(prev => ({ ...prev, systemPrompt: e.target.value }))}
                  multiline
                  rows={4}
                />
              </Grid>
              <Grid item xs={12} sm={6}>
                <Typography id="edit-temperature-slider" gutterBottom>
                  温度：{formData.temperature.toFixed(1)}
                </Typography>
                <Slider
                  value={formData.temperature}
                  onChange={(_, value) => setFormData(prev => ({ ...prev, temperature: value as number }))}
                  step={0.1}
                  marks
                  min={0}
                  max={2}
                  valueLabelDisplay="auto"
                />
              </Grid>
              <Grid item xs={12} sm={6}>
                <TextField
                  fullWidth
                  label="最大 Token 数"
                  type="number"
                  value={formData.maxTokens}
                  onChange={(e) => setFormData(prev => ({ ...prev, maxTokens: Number(e.target.value) }))}
                />
              </Grid>
              <Grid item xs={12}>
                <FormControl fullWidth>
                  <InputLabel>工具</InputLabel>
                  <Select
                    multiple
                    value={formData.tools}
                    onChange={(e) => setFormData(prev => ({ ...prev, tools: e.target.value as string[] }))}
                    renderValue={(selected) => (
                      <Box sx={{ display: 'flex', flexWrap: 'wrap', gap: 0.5 }}>
                        {selected.map((value) => (
                          <Chip key={value} label={value} size="small" variant="outlined" />
                        ))}
                      </Box>
                    )}
                    label="工具"
                  >
                    {commonTools.map((tool) => (
                      <MenuItem key={tool} value={tool}>
                        <Checkbox checked={formData.tools.indexOf(tool) > -1} size="small" />
                        <ListItemText primary={tool} />
                      </MenuItem>
                    ))}
                  </Select>
                </FormControl>
              </Grid>
              <Grid item xs={12}>
                <FormControlLabel
                  control={
                    <Switch
                      checked={formData.isActive}
                      onChange={(e) => setFormData(prev => ({ ...prev, isActive: e.target.checked }))}
                      color="primary"
                    />
                  }
                  label="启用此 Agent"
                />
              </Grid>
            </Grid>
          </Box>
        </DialogContent>
        <DialogActions sx={{ px: 3, pb: 3 }}>
          <Button onClick={() => setEditDialogOpen(false)}>取消</Button>
          <Button
            onClick={handleEditSubmit}
            variant="contained"
            disabled={!formData.name.trim() || !formData.teamId}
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
        itemName={selectedAgent?.name}
        itemType="Agent"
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
