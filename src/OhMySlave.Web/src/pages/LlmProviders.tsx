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
  InputAdornment,
  CircularProgress,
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
import CheckCircleIcon from '@mui/icons-material/CheckCircle'
import ErrorIcon from '@mui/icons-material/Error'
import VisibilityIcon from '@mui/icons-material/Visibility'
import VisibilityOffIcon from '@mui/icons-material/VisibilityOff'
import { llmProviderService } from '../services/llmProviders'
import type { LlmProvider } from '../types'

const providerTypeOptions = [
  { value: 'openai', label: 'OpenAI' },
  { value: 'azureopenai', label: 'Azure OpenAI' },
  { value: 'anthropic', label: 'Anthropic' },
  { value: 'google', label: 'Google' },
  { value: 'ollama', label: 'Ollama' },
  { value: 'lmstudio', label: 'LM Studio' },
  { value: 'custom', label: '自定义' },
]

interface ProviderFormData {
  name: string
  providerType: string
  apiKey: string
  baseUrl: string
  defaultModel: string
  isEnabled: boolean
  priority: number
}

const initialFormData: ProviderFormData = {
  name: '',
  providerType: 'openai',
  apiKey: '',
  baseUrl: '',
  defaultModel: '',
  isEnabled: true,
  priority: 0,
}

export default function LlmProviders() {
  const [providers, setProviders] = useState<LlmProvider[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [testingId, setTestingId] = useState<string | null>(null)
  
  // Dialog states
  const [createDialogOpen, setCreateDialogOpen] = useState(false)
  const [editDialogOpen, setEditDialogOpen] = useState(false)
  const [deleteDialogOpen, setDeleteDialogOpen] = useState(false)
  const [selectedProvider, setSelectedProvider] = useState<LlmProvider | null>(null)
  
  // Form state
  const [formData, setFormData] = useState<ProviderFormData>(initialFormData)
  const [showApiKey, setShowApiKey] = useState(false)
  
  // Test result state
  const [testResult, setTestResult] = useState<{ success: boolean; message: string } | null>(null)
  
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

  const loadProviders = useCallback(async () => {
    try {
      setLoading(true)
      setError(null)
      const data = await llmProviderService.getAll()
      setProviders(data)
    } catch (err) {
      const message = err instanceof Error ? err.message : '加载提供商列表失败'
      setError(message)
      showSnackbar(message, 'error')
    } finally {
      setLoading(false)
    }
  }, [showSnackbar])

  useEffect(() => {
    loadProviders()
  }, [loadProviders])

  const handleCreateClick = () => {
    setFormData(initialFormData)
    setShowApiKey(false)
    setTestResult(null)
    setCreateDialogOpen(true)
  }

  const handleEditClick = (provider: LlmProvider) => {
    setSelectedProvider(provider)
    setFormData({
      name: provider.name,
      providerType: provider.providerType.toLowerCase(), // 确保小写
      apiKey: '', // 留空表示不修改 ApiKey
      baseUrl: provider.baseUrl || '',
      defaultModel: provider.defaultModel || '',
      isEnabled: provider.isEnabled,
      priority: provider.priority,
    })
    setShowApiKey(false)
    setTestResult(null)
    setEditDialogOpen(true)
  }

  const handleDeleteClick = (provider: LlmProvider) => {
    setSelectedProvider(provider)
    setDeleteDialogOpen(true)
  }

  const handleTestConnection = async () => {
    if (!selectedProvider) return
    
    setTestingId(selectedProvider.id)
    setTestResult(null)
    
    try {
      const result = await llmProviderService.testConnection(selectedProvider.id)
      setTestResult(result)
      showSnackbar(result.message, result.success ? 'success' : 'error')
    } catch (err) {
      const message = err instanceof Error ? err.message : '测试连接失败'
      setTestResult({ success: false, message })
      showSnackbar(message, 'error')
    } finally {
      setTestingId(null)
    }
  }

  const handleCreateSubmit = async () => {
    try {
      await llmProviderService.create(formData)
      showSnackbar('提供商添加成功', 'success')
      setCreateDialogOpen(false)
      loadProviders()
    } catch (err) {
      const message = err instanceof Error ? err.message : '添加提供商失败'
      showSnackbar(message, 'error')
    }
  }

  const handleEditSubmit = async () => {
    if (!selectedProvider) return
    try {
      // 如果 ApiKey 为空，表示用户没有修改，不发送到后端
      const updateData = {
        ...formData,
        apiKey: formData.apiKey.trim() === '' ? undefined : formData.apiKey,
      }
      await llmProviderService.update(selectedProvider.id, updateData)
      showSnackbar('提供商更新成功', 'success')
      setEditDialogOpen(false)
      loadProviders()
    } catch (err) {
      const message = err instanceof Error ? err.message : '更新提供商失败'
      showSnackbar(message, 'error')
    }
  }

  const handleDeleteConfirm = async () => {
    if (!selectedProvider) return
    try {
      await llmProviderService.delete(selectedProvider.id)
      showSnackbar('提供商删除成功', 'success')
      setDeleteDialogOpen(false)
      loadProviders()
    } catch (err) {
      const message = err instanceof Error ? err.message : '删除提供商失败'
      showSnackbar(message, 'error')
    }
  }

  const columns: GridColDef[] = [
    {
      field: 'name',
      headerName: '名称',
      flex: 1,
      minWidth: 150,
    },
    {
      field: 'providerType',
      headerName: '类型',
      width: 120,
      renderCell: (params: GridRenderCellParams) => {
        const option = providerTypeOptions.find(o => o.value === params.value)
        return option?.label || params.value
      },
    },
    {
      field: 'defaultModel',
      headerName: '默认模型',
      flex: 1,
      minWidth: 150,
      renderCell: (params: GridRenderCellParams) => params.value || '-',
    },
    {
      field: 'baseUrl',
      headerName: 'API 地址',
      flex: 1,
      minWidth: 200,
      renderCell: (params: GridRenderCellParams) => {
        const url = params.value as string
        return url ? (
          <Typography variant="body2" noWrap sx={{ maxWidth: 300 }}>
            {url}
          </Typography>
        ) : (
          <Typography variant="body2" color="text.secondary">使用默认地址</Typography>
        )
      },
    },
    {
      field: 'isEnabled',
      headerName: '状态',
      width: 100,
      renderCell: (params: GridRenderCellParams) => (
        <Chip
          label={params.value ? '启用' : '禁用'}
          color={params.value ? 'success' : 'default'}
          size="small"
          variant="outlined"
        />
      ),
    },
    {
      field: 'priority',
      headerName: '优先级',
      width: 80,
      renderCell: (params: GridRenderCellParams) => (
        <Typography variant="body2">{params.value}</Typography>
      ),
    },
    {
      field: 'actions',
      headerName: '操作',
      width: 180,
      renderCell: (params: GridRenderCellParams) => {
        const provider = params.row as LlmProvider
        return (
          <Box sx={{ display: 'flex', gap: 0.5 }}>
            <Tooltip title="编辑">
              <IconButton
                size="small"
                color="primary"
                onClick={() => handleEditClick(provider)}
              >
                <EditIcon />
              </IconButton>
            </Tooltip>
            <Tooltip title="删除">
              <IconButton
                size="small"
                color="error"
                onClick={() => handleDeleteClick(provider)}
              >
                <DeleteIcon />
              </IconButton>
            </Tooltip>
          </Box>
        )
      },
    },
  ]

  const renderCreateDialog = () => (
    <Dialog open={createDialogOpen} onClose={() => setCreateDialogOpen(false)} maxWidth="sm" fullWidth>
      <DialogTitle>添加 LLM 提供商</DialogTitle>
      <DialogContent>
        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
          <TextField
            autoFocus
            fullWidth
            label="提供商名称"
            value={formData.name}
            onChange={(e) => setFormData(prev => ({ ...prev, name: e.target.value }))}
            required
            helperText="例如：OpenAI 主账号、Anthropic 备用"
          />
          <FormControl fullWidth required>
            <InputLabel>提供商类型</InputLabel>
            <Select
              value={formData.providerType}
              label="提供商类型"
              onChange={(e) => setFormData(prev => ({ 
                ...prev, 
                providerType: e.target.value,
                // Reset baseUrl when type changes
                baseUrl: '',
              }))}
            >
              {providerTypeOptions.map((option) => (
                <MenuItem key={option.value} value={option.value}>
                  {option.label}
                </MenuItem>
              ))}
            </Select>
          </FormControl>
          <TextField
            fullWidth
            label="API Key"
            value={formData.apiKey}
            onChange={(e) => setFormData(prev => ({ ...prev, apiKey: e.target.value }))}
            type={showApiKey ? 'text' : 'password'}
            InputProps={{
              endAdornment: (
                <InputAdornment position="end">
                  <IconButton
                    size="small"
                    onClick={() => setShowApiKey(!showApiKey)}
                    edge="end"
                  >
                    {showApiKey ? <VisibilityOffIcon /> : <VisibilityIcon />}
                  </IconButton>
                </InputAdornment>
              ),
            }}
            required
            helperText="您的 API 密钥将被安全存储"
          />
          <TextField
            fullWidth
            label="自定义 API 地址"
            value={formData.baseUrl}
            onChange={(e) => setFormData(prev => ({ ...prev, baseUrl: e.target.value }))}
            placeholder="留空使用默认地址"
            helperText="例如：https://api.openai.com/v1"
          />
          <TextField
            fullWidth
            label="默认模型"
            value={formData.defaultModel}
            onChange={(e) => setFormData(prev => ({ ...prev, defaultModel: e.target.value }))}
            placeholder="例如：gpt-4, claude-3-opus"
            helperText="该提供商的默认使用模型"
          />
          <TextField
            fullWidth
            label="优先级"
            type="number"
            value={formData.priority}
            onChange={(e) => setFormData(prev => ({ ...prev, priority: Number(e.target.value) }))}
            helperText="数字越大优先级越高，用于多提供商选择"
          />
          <FormControlLabel
            control={
              <Switch
                checked={formData.isEnabled}
                onChange={(e) => setFormData(prev => ({ ...prev, isEnabled: e.target.checked }))}
                color="primary"
              />
            }
            label="启用此提供商"
          />
        </Box>
      </DialogContent>
      <DialogActions>
        <Button onClick={() => setCreateDialogOpen(false)}>取消</Button>
        <Button 
          onClick={handleCreateSubmit} 
          variant="contained" 
          disabled={!formData.name.trim() || !formData.apiKey.trim()}
        >
          添加
        </Button>
      </DialogActions>
    </Dialog>
  )

  const renderEditDialog = () => (
    <Dialog open={editDialogOpen} onClose={() => setEditDialogOpen(false)} maxWidth="sm" fullWidth>
      <DialogTitle>编辑 LLM 提供商</DialogTitle>
      <DialogContent>
        <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2, pt: 1 }}>
          <TextField
            autoFocus
            fullWidth
            label="提供商名称"
            value={formData.name}
            onChange={(e) => setFormData(prev => ({ ...prev, name: e.target.value }))}
            required
          />
          <FormControl fullWidth required>
            <InputLabel>提供商类型</InputLabel>
            <Select
              value={formData.providerType}
              label="提供商类型"
              onChange={(e) => setFormData(prev => ({ 
                ...prev, 
                providerType: e.target.value,
              }))}
            >
              {providerTypeOptions.map((option) => (
                <MenuItem key={option.value} value={option.value}>
                  {option.label}
                </MenuItem>
              ))}
            </Select>
          </FormControl>
          <TextField
            fullWidth
            label="API Key"
            value={formData.apiKey}
            onChange={(e) => setFormData(prev => ({ ...prev, apiKey: e.target.value }))}
            type={showApiKey ? 'text' : 'password'}
            InputProps={{
              endAdornment: (
                <InputAdornment position="end">
                  <IconButton
                    size="small"
                    onClick={() => setShowApiKey(!showApiKey)}
                    edge="end"
                  >
                    {showApiKey ? <VisibilityOffIcon /> : <VisibilityIcon />}
                  </IconButton>
                </InputAdornment>
              ),
            }}
            helperText="留空表示不修改"
          />
          <TextField
            fullWidth
            label="自定义 API 地址"
            value={formData.baseUrl}
            onChange={(e) => setFormData(prev => ({ ...prev, baseUrl: e.target.value }))}
            placeholder="留空使用默认地址"
          />
          <TextField
            fullWidth
            label="默认模型"
            value={formData.defaultModel}
            onChange={(e) => setFormData(prev => ({ ...prev, defaultModel: e.target.value }))}
          />
          <TextField
            fullWidth
            label="优先级"
            type="number"
            value={formData.priority}
            onChange={(e) => setFormData(prev => ({ ...prev, priority: Number(e.target.value) }))}
          />
          <FormControlLabel
            control={
              <Switch
                checked={formData.isEnabled}
                onChange={(e) => setFormData(prev => ({ ...prev, isEnabled: e.target.checked }))}
                color="primary"
              />
            }
            label="启用此提供商"
          />
          {testResult && (
            <Box sx={{ 
              p: 2, 
              borderRadius: 1, 
              bgcolor: testResult.success ? 'success.light' : 'error.light',
              display: 'flex',
              alignItems: 'center',
              gap: 1,
            }}>
              {testResult.success ? <CheckCircleIcon /> : <ErrorIcon />}
              <Typography variant="body2">{testResult.message}</Typography>
            </Box>
          )}
        </Box>
      </DialogContent>
      <DialogActions sx={{ justifyContent: 'space-between' }}>
        <Box>
          <Button 
            onClick={handleTestConnection} 
            disabled={testingId === selectedProvider?.id}
          >
            {testingId === selectedProvider?.id ? <CircularProgress size={20} /> : '测试连接'}
          </Button>
        </Box>
        <Box>
          <Button onClick={() => setEditDialogOpen(false)}>取消</Button>
          <Button 
            onClick={handleEditSubmit} 
            variant="contained" 
            disabled={!formData.name.trim()}
          >
            保存
          </Button>
        </Box>
      </DialogActions>
    </Dialog>
  )

  const renderDeleteDialog = () => (
    <Dialog open={deleteDialogOpen} onClose={() => setDeleteDialogOpen(false)}>
      <DialogTitle>确认删除</DialogTitle>
      <DialogContent>
        <Typography>
          确定要删除 LLM 提供商 <strong>{selectedProvider?.name}</strong> 吗？
          删除后，依赖此提供商的任务将无法执行。
        </Typography>
      </DialogContent>
      <DialogActions>
        <Button onClick={() => setDeleteDialogOpen(false)}>取消</Button>
        <Button onClick={handleDeleteConfirm} variant="contained" color="error">
          删除
        </Button>
      </DialogActions>
    </Dialog>
  )

  // Statistics
  const stats = useMemo(() => {
    const total = providers.length
    const enabled = providers.filter(p => p.isEnabled).length
    const disabled = total - enabled
    const byType = providerTypeOptions.map(type => ({
      type: type.label,
      count: providers.filter(p => p.providerType === type.value).length,
    }))
    
    return { total, enabled, disabled, byType }
  }, [providers])

  return (
    <Box>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h4" component="h1">
          LLM 提供商管理
        </Typography>
        <Box sx={{ display: 'flex', gap: 1 }}>
          <Tooltip title="刷新">
            <span>
              <IconButton onClick={loadProviders} disabled={loading}>
                <RefreshIcon />
              </IconButton>
            </span>
          </Tooltip>
          <Button
            variant="contained"
            startIcon={<AddIcon />}
            onClick={handleCreateClick}
          >
            添加提供商
          </Button>
        </Box>
      </Box>

      {/* Statistics Cards */}
      <Grid container spacing={2} sx={{ mb: 3 }}>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center' }}>
            <Typography variant="h4">{stats.total}</Typography>
            <Typography variant="body2" color="text.secondary">总提供商数</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center' }}>
            <Typography variant="h4" color="success.main">{stats.enabled}</Typography>
            <Typography variant="body2" color="text.secondary">已启用</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center' }}>
            <Typography variant="h4" color="text.secondary">{stats.disabled}</Typography>
            <Typography variant="body2" color="text.secondary">已禁用</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center' }}>
            <Typography variant="h6">
              {stats.byType.filter(t => t.count > 0).length}
            </Typography>
            <Typography variant="body2" color="text.secondary">不同类型</Typography>
          </Paper>
        </Grid>
      </Grid>

      <Box sx={{ 
        height: 'calc(100vh - 280px)', 
        minHeight: 400,
        bgcolor: 'background.paper',
        borderRadius: 1,
      }}>
        {error ? (
          <Box sx={{ display: 'flex', justifyContent: 'center', alignItems: 'center', height: '100%' }}>
            <Alert severity="error">{error}</Alert>
          </Box>
        ) : (
          <DataGrid
            rows={providers}
            columns={columns}
            loading={loading}
            getRowId={(row) => row.id}
            rowCount={providers.length}
            paginationMode="client"
            initialState={{
              pagination: {
                paginationModel: { pageSize: 10 },
              },
            }}
            pageSizeOptions={[10, 25, 50]}
            disableRowSelectionOnClick
            localeText={{
              noRowsLabel: '暂无 LLM 提供商数据',
              noResultsOverlayLabel: '未找到提供商',
            }}
            sx={{
              border: 'none',
              '& .MuiDataGrid-columnHeaders': {
                bgcolor: 'grey.50',
              },
            }}
          />
        )}
      </Box>

      {renderCreateDialog()}
      {renderEditDialog()}
      {renderDeleteDialog()}

      <Snackbar
        open={snackbar.open}
        autoHideDuration={4000}
        onClose={handleCloseSnackbar}
        anchorOrigin={{ vertical: 'bottom', horizontal: 'right' }}
      >
        <Alert onClose={handleCloseSnackbar} severity={snackbar.severity} sx={{ width: '100%' }}>
          {snackbar.message}
        </Alert>
      </Snackbar>
    </Box>
  )
}
