import { useState, useCallback } from 'react'
import {
  Box,
  Typography,
  Paper,
  Grid,
  TextField,
  Button,
  Switch,
  FormControlLabel,
  Divider,
  List,
  ListItem,
  ListItemText,
  ListItemIcon,
  ListItemSecondaryAction,
  IconButton,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogContentText,
  DialogActions,
  Alert,
  AlertTitle,
  Link,
  Chip,
} from '@mui/material'
import {
  DarkMode as DarkModeIcon,
  Notifications as NotificationsIcon,
  Storage as StorageIcon,
  Api as ApiIcon,
  Info as InfoIcon,
  BugReport as BugReportIcon,
  Description as DescriptionIcon,
  GitHub as GitHubIcon,
  Email as EmailIcon,
} from '@mui/icons-material'

interface SettingsState {
  // 外观设置
  darkMode: boolean
  language: string
  compactMode: boolean
  
  // 通知设置
  emailNotifications: boolean
  pushNotifications: boolean
  soundEnabled: boolean
  
  // 任务设置
  autoRetry: boolean
  maxRetries: number
  taskTimeout: number
  
  // API 设置
  apiBaseUrl: string
  apiTimeout: number
  enableCors: boolean
}

const initialSettings: SettingsState = {
  darkMode: false,
  language: 'zh-CN',
  compactMode: false,
  emailNotifications: true,
  pushNotifications: true,
  soundEnabled: true,
  autoRetry: true,
  maxRetries: 3,
  taskTimeout: 300,
  apiBaseUrl: 'http://localhost:5000/api',
  apiTimeout: 30000,
  enableCors: true,
}

export default function Settings() {
  const [settings, setSettings] = useState<SettingsState>(initialSettings)
  const [saved, setSaved] = useState(false)
  const [resetDialogOpen, setResetDialogOpen] = useState(false)

  const handleSettingChange = useCallback((key: keyof SettingsState, value: any) => {
    setSettings(prev => ({ ...prev, [key]: value }))
    setSaved(false)
  }, [])

  const handleSave = useCallback(() => {
    // 这里应该调用 API 保存设置
    console.log('保存设置:', settings)
    setSaved(true)
    setTimeout(() => setSaved(false), 3000)
  }, [settings])

  const handleReset = useCallback(() => {
    setSettings(initialSettings)
    setResetDialogOpen(false)
    setSaved(true)
    setTimeout(() => setSaved(false), 3000)
  }, [])

  return (
    <Box>
      <Typography variant="h4" component="h1" sx={{ mb: 3 }}>
        系统设置
      </Typography>

      {saved && (
        <Alert severity="success" sx={{ mb: 3 }}>
          <AlertTitle>设置已保存</AlertTitle>
          您的更改已成功保存。
        </Alert>
      )}

      <Grid container spacing={3}>
        {/* 外观设置 */}
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
              <DarkModeIcon sx={{ mr: 1, color: 'primary.main' }} />
              <Typography variant="h6">外观设置</Typography>
            </Box>
            <Divider sx={{ mb: 2 }} />
            
            <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
              <FormControlLabel
                control={
                  <Switch
                    checked={settings.darkMode}
                    onChange={(e) => handleSettingChange('darkMode', e.target.checked)}
                    color="primary"
                  />
                }
                label="深色模式"
              />
              <FormControlLabel
                control={
                  <Switch
                    checked={settings.compactMode}
                    onChange={(e) => handleSettingChange('compactMode', e.target.checked)}
                    color="primary"
                  />
                }
                label="紧凑模式"
              />
              <TextField
                select
                fullWidth
                label="语言"
                value={settings.language}
                onChange={(e) => handleSettingChange('language', e.target.value)}
                SelectProps={{
                  native: true,
                }}
              >
                <option value="zh-CN">简体中文</option>
                <option value="zh-TW">繁體中文</option>
                <option value="en-US">English</option>
                <option value="ja-JP">日本語</option>
              </TextField>
            </Box>
          </Paper>
        </Grid>

        {/* 通知设置 */}
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
              <NotificationsIcon sx={{ mr: 1, color: 'info.main' }} />
              <Typography variant="h6">通知设置</Typography>
            </Box>
            <Divider sx={{ mb: 2 }} />
            
            <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
              <FormControlLabel
                control={
                  <Switch
                    checked={settings.emailNotifications}
                    onChange={(e) => handleSettingChange('emailNotifications', e.target.checked)}
                    color="primary"
                  />
                }
                label="邮件通知"
              />
              <FormControlLabel
                control={
                  <Switch
                    checked={settings.pushNotifications}
                    onChange={(e) => handleSettingChange('pushNotifications', e.target.checked)}
                    color="primary"
                  />
                }
                label="推送通知"
              />
              <FormControlLabel
                control={
                  <Switch
                    checked={settings.soundEnabled}
                    onChange={(e) => handleSettingChange('soundEnabled', e.target.checked)}
                    color="primary"
                  />
                }
                label="启用提示音"
              />
            </Box>
          </Paper>
        </Grid>

        {/* 任务设置 */}
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
              <StorageIcon sx={{ mr: 1, color: 'success.main' }} />
              <Typography variant="h6">任务设置</Typography>
            </Box>
            <Divider sx={{ mb: 2 }} />
            
            <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
              <FormControlLabel
                control={
                  <Switch
                    checked={settings.autoRetry}
                    onChange={(e) => handleSettingChange('autoRetry', e.target.checked)}
                    color="primary"
                  />
                }
                label="失败时自动重试"
              />
              <TextField
                fullWidth
                label="最大重试次数"
                type="number"
                value={settings.maxRetries}
                onChange={(e) => handleSettingChange('maxRetries', parseInt(e.target.value) || 0)}
                inputProps={{ min: 0, max: 10 }}
              />
              <TextField
                fullWidth
                label="任务超时时间（秒）"
                type="number"
                value={settings.taskTimeout}
                onChange={(e) => handleSettingChange('taskTimeout', parseInt(e.target.value) || 0)}
                inputProps={{ min: 10, max: 3600 }}
                helperText="超过此时间的任务将被自动取消"
              />
            </Box>
          </Paper>
        </Grid>

        {/* API 设置 */}
        <Grid item xs={12} md={6}>
          <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
              <ApiIcon sx={{ mr: 1, color: 'warning.main' }} />
              <Typography variant="h6">API 设置</Typography>
            </Box>
            <Divider sx={{ mb: 2 }} />
            
            <Box sx={{ display: 'flex', flexDirection: 'column', gap: 2 }}>
              <TextField
                fullWidth
                label="API 基础地址"
                value={settings.apiBaseUrl}
                onChange={(e) => handleSettingChange('apiBaseUrl', e.target.value)}
                helperText="后端 API 服务地址"
              />
              <TextField
                fullWidth
                label="API 超时时间（毫秒）"
                type="number"
                value={settings.apiTimeout}
                onChange={(e) => handleSettingChange('apiTimeout', parseInt(e.target.value) || 0)}
                inputProps={{ min: 1000, max: 300000 }}
              />
              <FormControlLabel
                control={
                  <Switch
                    checked={settings.enableCors}
                    onChange={(e) => handleSettingChange('enableCors', e.target.checked)}
                    color="primary"
                  />
                }
                label="启用 CORS"
              />
            </Box>
          </Paper>
        </Grid>

        {/* 系统信息 */}
        <Grid item xs={12}>
          <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
              <InfoIcon sx={{ mr: 1, color: 'text.secondary' }} />
              <Typography variant="h6">系统信息</Typography>
            </Box>
            <Divider sx={{ mb: 2 }} />
            
            <Grid container spacing={2}>
              <Grid item xs={12} sm={6} md={3}>
                <Box>
                  <Typography variant="body2" color="text.secondary">
                    系统版本
                  </Typography>
                  <Typography variant="h6">v1.0.0</Typography>
                </Box>
              </Grid>
              <Grid item xs={12} sm={6} md={3}>
                <Box>
                  <Typography variant="body2" color="text.secondary">
                    React 版本
                  </Typography>
                  <Typography variant="h6">18.2.0</Typography>
                </Box>
              </Grid>
              <Grid item xs={12} sm={6} md={3}>
                <Box>
                  <Typography variant="body2" color="text.secondary">
                    MUI 版本
                  </Typography>
                  <Typography variant="h6">5.15.3</Typography>
                </Box>
              </Grid>
              <Grid item xs={12} sm={6} md={3}>
                <Box>
                  <Typography variant="body2" color="text.secondary">
                    构建时间
                  </Typography>
                  <Typography variant="h6">2024-01-01</Typography>
                </Box>
              </Grid>
            </Grid>
          </Paper>
        </Grid>

        {/* 相关链接 */}
        <Grid item xs={12}>
          <Paper sx={{ p: 3 }}>
            <Box sx={{ display: 'flex', alignItems: 'center', mb: 2 }}>
              <DescriptionIcon sx={{ mr: 1, color: 'text.secondary' }} />
              <Typography variant="h6">相关链接</Typography>
            </Box>
            <Divider sx={{ mb: 2 }} />
            
            <List>
              <ListItem>
                <ListItemIcon>
                  <GitHubIcon color="action" />
                </ListItemIcon>
                <ListItemText
                  primary="GitHub 仓库"
                  secondary="查看源代码和贡献代码"
                />
                <ListItemSecondaryAction>
                  <Link href="https://github.com" target="_blank" rel="noopener noreferrer">
                    <IconButton edge="end">
                      <GitHubIcon />
                    </IconButton>
                  </Link>
                </ListItemSecondaryAction>
              </ListItem>
              <ListItem>
                <ListItemIcon>
                  <DescriptionIcon color="action" />
                </ListItemIcon>
                <ListItemText
                  primary="文档中心"
                  secondary="查看使用文档和 API 文档"
                />
                <ListItemSecondaryAction>
                  <IconButton edge="end">
                    <DescriptionIcon />
                  </IconButton>
                </ListItemSecondaryAction>
              </ListItem>
              <ListItem>
                <ListItemIcon>
                  <BugReportIcon color="action" />
                </ListItemIcon>
                <ListItemText
                  primary="问题反馈"
                  secondary="报告 Bug 或提出建议"
                />
                <ListItemSecondaryAction>
                  <IconButton edge="end">
                    <BugReportIcon />
                  </IconButton>
                </ListItemSecondaryAction>
              </ListItem>
              <ListItem>
                <ListItemIcon>
                  <EmailIcon color="action" />
                </ListItemIcon>
                <ListItemText
                  primary="联系我们"
                  secondary="发送邮件至 support@ohmyslave.com"
                />
                <ListItemSecondaryAction>
                  <IconButton edge="end">
                    <EmailIcon />
                  </IconButton>
                </ListItemSecondaryAction>
              </ListItem>
            </List>
          </Paper>
        </Grid>

        {/* 操作按钮 */}
        <Grid item xs={12}>
          <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
            <Box>
              <Chip label="开发环境" color="warning" size="small" />
              <Chip label="调试模式" color="info" size="small" sx={{ ml: 1 }} />
            </Box>
            <Box sx={{ display: 'flex', gap: 2 }}>
              <Button
                variant="outlined"
                color="error"
                onClick={() => setResetDialogOpen(true)}
              >
                重置为默认
              </Button>
              <Button
                variant="contained"
                onClick={handleSave}
                size="large"
              >
                保存设置
              </Button>
            </Box>
          </Box>
        </Grid>
      </Grid>

      {/* 重置确认对话框 */}
      <Dialog open={resetDialogOpen} onClose={() => setResetDialogOpen(false)}>
        <DialogTitle>确认重置</DialogTitle>
        <DialogContent>
          <DialogContentText>
            确定要将所有设置重置为默认值吗？此操作不可撤销。
          </DialogContentText>
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setResetDialogOpen(false)}>取消</Button>
          <Button onClick={handleReset} variant="contained" color="error">
            确认重置
          </Button>
        </DialogActions>
      </Dialog>
    </Box>
  )
}
