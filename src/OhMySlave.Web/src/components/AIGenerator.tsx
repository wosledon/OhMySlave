import { useState, useCallback, useEffect } from 'react'
import { motion, AnimatePresence } from 'framer-motion'
import {
  Box,
  Paper,
  Typography,
  TextField,
  Button,
  Alert,
  Dialog,
  DialogTitle,
  DialogContent,
  DialogActions,
  Chip,
  Avatar,
  useTheme,
  alpha,
  Grid,
  Card,
  CardContent,
  LinearProgress,
  IconButton,
  Tooltip,
  Tabs,
  Tab,
  FormControl,
  InputLabel,
  Select,
  MenuItem,
  SelectChangeEvent,
} from '@mui/material'
import {
  AutoAwesome as AutoAwesomeIcon,
  SmartToy as SmartToyIcon,
  Groups as GroupsIcon,
  Edit as EditIcon,
  Check as CheckIcon,
  Refresh as RefreshIcon,
  ContentCopy as ContentCopyIcon,
} from '@mui/icons-material'
import { aiService, GeneratedAgent, GeneratedTeam } from '../services/ai'
import { llmProviderService } from '../services/llmProviders'
import type { LlmProvider } from '../types'

interface AIGeneratorProps {
  type: 'agent' | 'team'
  onGenerated?: (data: GeneratedAgent | GeneratedTeam) => void
}

// 示例提示词
const examplePrompts = {
  agent: [
    '创建一个帮助回答技术问题的客服 Agent',
    '创建一个分析市场数据的金融分析师 Agent',
    '创建一个编写代码的软件工程师 Agent',
  ],
  team: [
    '创建一个处理客户支持的团队，包含接待、技术解答和投诉处理',
    '创建一个内容创作团队，包含选题、写作和审核角色',
    '创建一个数据分析团队，包含数据收集、分析和可视化角色',
  ],
}

export default function AIGenerator({ type, onGenerated }: AIGeneratorProps) {
  const theme = useTheme()
  const [prompt, setPrompt] = useState('')
  const [selectedProviderId, setSelectedProviderId] = useState<string>('')
  const [llmProviders, setLlmProviders] = useState<LlmProvider[]>([])
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState<string | null>(null)
  const [generatedAgent, setGeneratedAgent] = useState<GeneratedAgent | null>(null)
  const [generatedTeam, setGeneratedTeam] = useState<GeneratedTeam | null>(null)
  const [confirmDialogOpen, setConfirmDialogOpen] = useState(false)
  const [activeTab, setActiveTab] = useState(0)

  // 加载 LLM 提供商列表
  useEffect(() => {
    const loadProviders = async () => {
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
    loadProviders()
  }, [])

  // AI 生成处理
  const handleGenerate = useCallback(async () => {
    if (!prompt.trim()) {
      setError('请输入描述')
      return
    }

    setLoading(true)
    setError(null)

    try {
      // 调用后端 AI 生成 API
      if (type === 'agent') {
        const result = await aiService.generateAgent(prompt, {
          providerId: selectedProviderId || undefined,
        })
        setGeneratedAgent(result)
      } else {
        const result = await aiService.generateTeam(prompt, {
          providerId: selectedProviderId || undefined,
        })
        setGeneratedTeam(result)
      }
    } catch (err) {
      setError(err instanceof Error ? err.message : '生成失败')
    } finally {
      setLoading(false)
    }
  }, [prompt, type, selectedProviderId])

  const handleConfirm = () => {
    if (type === 'agent' && generatedAgent) {
      onGenerated?.(generatedAgent)
    } else if (type === 'team' && generatedTeam) {
      onGenerated?.(generatedTeam)
    }
    setConfirmDialogOpen(false)
  }

  const handleUseExample = (example: string) => {
    setPrompt(example)
    setError(null)
  }

  const copyToClipboard = (text: string) => {
    navigator.clipboard.writeText(text)
  }

  return (
    <>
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
            bgcolor: alpha(theme.palette.primary.main, 0.05),
          }}
        >
          <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5 }}>
            <Avatar
              sx={{
                bgcolor: alpha(theme.palette.primary.main, 0.2),
                color: theme.palette.primary.main,
              }}
            >
              <AutoAwesomeIcon />
            </Avatar>
            <Box>
              <Typography variant="h6" fontWeight={600}>
                AI 生成{type === 'agent' ? 'Agent' : 'Team'}
              </Typography>
              <Typography variant="body2" color="text.secondary">
                描述你需要的功能，AI 将自动生成配置
              </Typography>
            </Box>
          </Box>
        </Box>

        {/* 内容区域 */}
        <Box sx={{ p: 3 }}>
          {/* 输入区域 */}
          <TextField
            fullWidth
            multiline
            rows={4}
            placeholder={type === 'agent' 
              ? '例如：创建一个帮助回答技术问题的客服 Agent，需要能够理解用户问题并提供准确的解决方案...'
              : '例如：创建一个处理客户支持的团队，包含接待、技术解答和投诉处理三个角色...'
            }
            value={prompt}
            onChange={(e) => setPrompt(e.target.value)}
            error={!!error}
            helperText={error}
            sx={{ mb: 2 }}
          />

          {/* 示例提示词 */}
          <Box sx={{ mb: 3 }}>
            <Typography variant="body2" color="text.secondary" sx={{ mb: 1 }}>
              试试这些示例：
            </Typography>
            <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap' }}>
              {examplePrompts[type].map((example, index) => (
                <Chip
                  key={index}
                  label={example}
                  size="small"
                  onClick={() => handleUseExample(example)}
                  sx={{
                    borderRadius: 1,
                    fontWeight: 500,
                    bgcolor: alpha(theme.palette.primary.main, 0.08),
                    '&:hover': {
                      bgcolor: alpha(theme.palette.primary.main, 0.16),
                    },
                  }}
                />
              ))}
            </Box>
          </Box>

          {/* LLM 提供商选择 */}
          <FormControl fullWidth sx={{ mb: 2 }}>
            <InputLabel id="llm-provider-label">LLM 提供商</InputLabel>
            <Select
              labelId="llm-provider-label"
              id="llm-provider-select"
              value={selectedProviderId}
              label="LLM 提供商"
              onChange={(event: SelectChangeEvent) => setSelectedProviderId(event.target.value)}
              disabled={loading}
            >
              {llmProviders.length === 0 ? (
                <MenuItem value="" disabled>
                  <em>请先配置 LLM 提供商</em>
                </MenuItem>
              ) : (
                llmProviders.map((provider) => (
                  <MenuItem key={provider.id} value={provider.id}>
                    {provider.name} {provider.defaultModel ? `(${provider.defaultModel})` : ''}
                  </MenuItem>
                ))
              )}
            </Select>
          </FormControl>

          {/* 生成按钮 */}
          <Button
            variant="contained"
            fullWidth
            size="large"
            onClick={handleGenerate}
            disabled={loading || !prompt.trim()}
            startIcon={loading ? <RefreshIcon sx={{ animation: 'spin 1s linear infinite' }} /> : <AutoAwesomeIcon />}
            sx={{
              py: 1.5,
              borderRadius: 2,
              fontWeight: 600,
            }}
          >
            {loading ? '正在生成...' : `AI 生成${type === 'agent' ? 'Agent' : 'Team'}`}
          </Button>

          {/* 加载进度 */}
          {loading && (
            <Box sx={{ mt: 3 }}>
              <LinearProgress sx={{ borderRadius: 1, height: 4 }} />
              <Typography variant="caption" color="text.secondary" sx={{ mt: 1, display: 'block', textAlign: 'center' }}>
                AI 正在分析你的需求并生成配置...
              </Typography>
            </Box>
          )}
        </Box>
      </Paper>

      {/* 生成的配置预览 */}
      <AnimatePresence>
        {(generatedAgent || generatedTeam) && (
          <motion.div
            initial={{ opacity: 0, y: 20 }}
            animate={{ opacity: 1, y: 0 }}
            exit={{ opacity: 0, y: -20 }}
          >
            <Paper
              sx={{
                mt: 3,
                borderRadius: 3,
                overflow: 'hidden',
                border: `1px solid ${alpha(theme.palette.success.main, 0.3)}`,
              }}
            >
              <Box
                sx={{
                  p: 2,
                  borderBottom: 1,
                  borderColor: 'divider',
                  bgcolor: alpha(theme.palette.success.main, 0.05),
                  display: 'flex',
                  justifyContent: 'space-between',
                  alignItems: 'center',
                }}
              >
                <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                  <Avatar
                    sx={{
                      bgcolor: alpha(theme.palette.success.main, 0.2),
                      color: theme.palette.success.main,
                    }}
                  >
                    <CheckIcon />
                  </Avatar>
                  <Typography variant="h6" fontWeight={600} color="success.main">
                    生成成功
                  </Typography>
                </Box>
                <Box sx={{ display: 'flex', gap: 1 }}>
                  <Tooltip title="重新生成">
                    <IconButton size="small" onClick={handleGenerate}>
                      <RefreshIcon fontSize="small" />
                    </IconButton>
                  </Tooltip>
                  <Tooltip title="确认使用">
                    <IconButton
                      size="small"
                      color="success"
                      onClick={() => setConfirmDialogOpen(true)}
                    >
                      <CheckIcon fontSize="small" />
                    </IconButton>
                  </Tooltip>
                </Box>
              </Box>

              <Box sx={{ p: 3 }}>
                {type === 'agent' && generatedAgent && (
                  <Grid container spacing={3}>
                    <Grid item xs={12}>
                      <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, mb: 2 }}>
                        <Avatar
                          sx={{
                            width: 56,
                            height: 56,
                            bgcolor: alpha(theme.palette.primary.main, 0.2),
                            color: theme.palette.primary.main,
                          }}
                        >
                          <SmartToyIcon />
                        </Avatar>
                        <Box>
                          <Typography variant="h6" fontWeight={600}>
                            {generatedAgent.name}
                          </Typography>
                          <Chip
                            label={generatedAgent.role}
                            size="small"
                            sx={{ borderRadius: 1, mt: 0.5 }}
                          />
                        </Box>
                      </Box>
                    </Grid>

                    <Grid item xs={12} md={6}>
                      <Paper
                        sx={{
                          p: 2,
                          borderRadius: 2,
                          bgcolor: alpha(theme.palette.background.paper, 0.5),
                        }}
                      >
                        <Typography variant="subtitle2" fontWeight={600} sx={{ mb: 1 }}>
                          推荐模型
                        </Typography>
                        <Typography variant="body2" color="text.secondary">
                          {generatedAgent.recommendedModel}
                        </Typography>
                      </Paper>
                    </Grid>

                    <Grid item xs={12} md={6}>
                      <Paper
                        sx={{
                          p: 2,
                          borderRadius: 2,
                          bgcolor: alpha(theme.palette.background.paper, 0.5),
                        }}
                      >
                        <Typography variant="subtitle2" fontWeight={600} sx={{ mb: 1 }}>
                          温度值
                        </Typography>
                        <Typography variant="body2" color="text.secondary">
                          {generatedAgent.temperature}
                        </Typography>
                      </Paper>
                    </Grid>

                    <Grid item xs={12}>
                      <Paper
                        sx={{
                          p: 2,
                          borderRadius: 2,
                          bgcolor: alpha(theme.palette.background.paper, 0.5),
                        }}
                      >
                        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 1 }}>
                          <Typography variant="subtitle2" fontWeight={600}>
                            系统提示词
                          </Typography>
                          <IconButton
                            size="small"
                            onClick={() => copyToClipboard(generatedAgent.systemPrompt)}
                          >
                            <ContentCopyIcon fontSize="small" />
                          </IconButton>
                        </Box>
                        <Typography
                          variant="body2"
                          color="text.secondary"
                          sx={{
                            whiteSpace: 'pre-wrap',
                            fontFamily: 'monospace',
                            fontSize: '0.8125rem',
                            maxHeight: 200,
                            overflow: 'auto',
                          }}
                        >
                          {generatedAgent.systemPrompt}
                        </Typography>
                      </Paper>
                    </Grid>

                    {generatedAgent.tools && (
                      <Grid item xs={12}>
                        <Typography variant="subtitle2" fontWeight={600} sx={{ mb: 1 }}>
                          推荐工具
                        </Typography>
                        <Box sx={{ display: 'flex', gap: 1, flexWrap: 'wrap' }}>
                          {generatedAgent.tools.map((tool) => (
                            <Chip
                              key={tool}
                              label={tool}
                              size="small"
                              variant="outlined"
                              sx={{ borderRadius: 1 }}
                            />
                          ))}
                        </Box>
                      </Grid>
                    )}
                  </Grid>
                )}

                {type === 'team' && generatedTeam && (
                  <Grid container spacing={3}>
                    <Grid item xs={12}>
                      <Box sx={{ display: 'flex', alignItems: 'center', gap: 2, mb: 2 }}>
                        <Avatar
                          sx={{
                            width: 56,
                            height: 56,
                            bgcolor: alpha(theme.palette.primary.main, 0.2),
                            color: theme.palette.primary.main,
                          }}
                        >
                          <GroupsIcon />
                        </Avatar>
                        <Box>
                          <Typography variant="h6" fontWeight={600}>
                            {generatedTeam.name}
                          </Typography>
                          <Typography variant="body2" color="text.secondary">
                            {generatedTeam.description}
                          </Typography>
                        </Box>
                      </Box>
                    </Grid>

                    <Grid item xs={12}>
                      <Typography variant="subtitle2" fontWeight={600} sx={{ mb: 2 }}>
                        团队成员 ({generatedTeam.agents.length})
                      </Typography>
                      <Grid container spacing={2}>
                        {generatedTeam.agents.map((agent, index) => (
                          <Grid item xs={12} md={4} key={index}>
                            <Card
                              sx={{
                                borderRadius: 2,
                                height: '100%',
                                border: `1px solid ${alpha(theme.palette.divider, 0.3)}`,
                              }}
                            >
                              <CardContent>
                                <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5, mb: 1 }}>
                                  <Avatar
                                    sx={{
                                      width: 40,
                                      height: 40,
                                      bgcolor: alpha(theme.palette.primary.main, 0.2),
                                      color: theme.palette.primary.main,
                                    }}
                                  >
                                    <SmartToyIcon fontSize="small" />
                                  </Avatar>
                                  <Box>
                                    <Typography variant="subtitle2" fontWeight={600}>
                                              {agent.name}
                                            </Typography>
                                    <Typography variant="caption" color="text.secondary">
                                              {agent.role}
                                            </Typography>
                                  </Box>
                                </Box>
                                <Typography
                                  variant="body2"
                                  color="text.secondary"
                                  sx={{
                                    fontSize: '0.8125rem',
                                    display: '-webkit-box',
                                    WebkitLineClamp: 3,
                                    WebkitBoxOrient: 'vertical',
                                    overflow: 'hidden',
                                  }}
                                >
                                  {agent.systemPrompt}
                                </Typography>
                              </CardContent>
                            </Card>
                          </Grid>
                        ))}
                      </Grid>
                    </Grid>

                    <Grid item xs={12}>
                      <Paper
                        sx={{
                          p: 2,
                          borderRadius: 2,
                          bgcolor: alpha(theme.palette.background.paper, 0.5),
                        }}
                      >
                        <Typography variant="subtitle2" fontWeight={600} sx={{ mb: 1 }}>
                          工作流类型
                        </Typography>
                        <Chip
                          label={generatedTeam.workflowType === 'sequential' ? '顺序执行' : generatedTeam.workflowType === 'parallel' ? '并行执行' : '条件执行'}
                          size="small"
                          sx={{ borderRadius: 1 }}
                        />
                      </Paper>
                    </Grid>
                  </Grid>
                )}
              </Box>

              <Box sx={{ p: 2, borderTop: 1, borderColor: 'divider', bgcolor: 'background.default' }}>
                <Button
                  variant="contained"
                  fullWidth
                  onClick={() => setConfirmDialogOpen(true)}
                  sx={{ borderRadius: 2, py: 1.5 }}
                >
                  确认并使用此配置
                </Button>
              </Box>
            </Paper>
          </motion.div>
        )}
      </AnimatePresence>

      {/* 确认对话框 */}
      <Dialog
        open={confirmDialogOpen}
        onClose={() => setConfirmDialogOpen(false)}
        maxWidth="sm"
        fullWidth
      >
        <DialogTitle>确认配置</DialogTitle>
        <DialogContent>
          <Typography variant="body2">
            确定要使用此{type === 'agent' ? 'Agent' : 'Team'}配置吗？你可以在下一步中进行编辑和调整。
          </Typography>
        </DialogContent>
        <DialogActions sx={{ p: 3 }}>
          <Button onClick={() => setConfirmDialogOpen(false)}>
            取消
          </Button>
          <Button
            onClick={handleConfirm}
            variant="contained"
            sx={{ borderRadius: 2 }}
          >
            确认
          </Button>
        </DialogActions>
      </Dialog>
    </>
  )
}
