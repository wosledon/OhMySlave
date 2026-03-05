import { useState, useEffect, useCallback, useMemo } from 'react'
import {
  Box,
  Typography,
  Grid,
  Card,
  CardContent,
  CardActions,
  Chip,
  Avatar,
  Paper,
  Table,
  TableBody,
  TableCell,
  TableContainer,
  TableHead,
  TableRow,
  Tooltip,
  IconButton,
  Alert,
  Skeleton,
  ToggleButtonGroup,
  ToggleButton,
} from '@mui/material'
import RefreshIcon from '@mui/icons-material/Refresh'
import EmojiEventsIcon from '@mui/icons-material/EmojiEvents'
import WorkspacePremiumIcon from '@mui/icons-material/WorkspacePremium'
import StarIcon from '@mui/icons-material/Star'
import LocalFireDepartmentIcon from '@mui/icons-material/LocalFireDepartment'
import SpeedIcon from '@mui/icons-material/Speed'
import PsychologyIcon from '@mui/icons-material/Psychology'
import AutoAwesomeIcon from '@mui/icons-material/AutoAwesome'
import { badgeService } from '../services/badges'
import type { Badge } from '../types'

// 徽章配置
const badgeConfig: Record<string, {
  icon: React.ReactNode
  color: string
  description: string
  category: 'achievement' | 'milestone' | 'special'
}> = {
  first_task: {
    icon: <StarIcon />,
    color: 'primary',
    description: '完成第一个任务',
    category: 'milestone',
  },
  hundred_tasks: {
    icon: <EmojiEventsIcon />,
    color: 'warning',
    description: '完成 100 个任务',
    category: 'milestone',
  },
  thousand_tasks: {
    icon: <WorkspacePremiumIcon />,
    color: 'error',
    description: '完成 1000 个任务',
    category: 'milestone',
  },
  speed_demon: {
    icon: <SpeedIcon />,
    color: 'info',
    description: '快速完成任务',
    category: 'achievement',
  },
  team_player: {
    icon: <PsychologyIcon />,
    color: 'success',
    description: '团队协作专家',
    category: 'achievement',
  },
  streak_7: {
    icon: <LocalFireDepartmentIcon />,
    color: 'orange',
    description: '连续 7 天活跃',
    category: 'special',
  },
  streak_30: {
    icon: <LocalFireDepartmentIcon />,
    color: 'red',
    description: '连续 30 天活跃',
    category: 'special',
  },
  early_adopter: {
    icon: <AutoAwesomeIcon />,
    color: 'purple',
    description: '早期采用者',
    category: 'special',
  },
}

type ViewMode = 'grid' | 'list'

export default function Badges() {
  const [badges, setBadges] = useState<Badge[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)
  const [viewMode, setViewMode] = useState<ViewMode>('grid')
  const [filterCategory, setFilterCategory] = useState<string>('all')

  const loadBadges = useCallback(async () => {
    try {
      setLoading(true)
      setError(null)
      // 使用默认用户 ID 获取徽章
      const data = await badgeService.getByUser('default-user')
      setBadges(data)
    } catch (err) {
      const message = err instanceof Error ? err.message : '加载徽章数据失败'
      setError(message)
      setBadges([]) // 使用空数组作为后备
    } finally {
      setLoading(false)
    }
  }, [])

  useEffect(() => {
    loadBadges()
  }, [loadBadges])

  const handleViewModeChange = (_: React.MouseEvent<HTMLElement>, newMode: ViewMode | null) => {
    if (newMode) setViewMode(newMode)
  }

  const handleCategoryChange = (_: React.MouseEvent<HTMLElement>, newCategory: string | null) => {
    if (newCategory) setFilterCategory(newCategory)
  }

  // 按类别过滤徽章
  const filteredBadges = useMemo(() => {
    if (filterCategory === 'all') return badges
    return badges.filter(badge => {
      const config = badgeConfig[badge.badgeType]
      return config?.category === filterCategory
    })
  }, [badges, filterCategory])

  // 统计
  const stats = useMemo(() => {
    const total = badges.length
    const byCategory = {
      achievement: badges.filter(b => badgeConfig[b.badgeType]?.category === 'achievement').length,
      milestone: badges.filter(b => badgeConfig[b.badgeType]?.category === 'milestone').length,
      special: badges.filter(b => badgeConfig[b.badgeType]?.category === 'special').length,
    }
    const uniqueUsers = new Set(badges.map(b => b.userId)).size
    
    return { total, byCategory, uniqueUsers }
  }, [badges])

  // 按用户分组的徽章
  const badgesByUser = useMemo(() => {
    const grouped = new Map<string, Badge[]>()
    badges.forEach(badge => {
      const existing = grouped.get(badge.userId) || []
      grouped.set(badge.userId, [...existing, badge])
    })
    return Array.from(grouped.entries()).map(([userId, userBadges]) => ({
      userId,
      badgeCount: userBadges.length,
      badges: userBadges,
    })).sort((a, b) => b.badgeCount - a.badgeCount)
  }, [badges])

  const getBadgeConfig = (badgeType: string) => {
    return badgeConfig[badgeType] || {
      icon: <EmojiEventsIcon />,
      color: 'default',
      description: '未知徽章',
      category: 'achievement' as const,
    }
  }

  const formatTime = (dateString: string) => {
    const date = new Date(dateString)
    return date.toLocaleString('zh-CN')
  }

  const renderGridCard = (badge: Badge) => {
    const config = getBadgeConfig(badge.badgeType)
    return (
      <Card
        key={badge.id}
        sx={{
          height: '100%',
          display: 'flex',
          flexDirection: 'column',
          transition: 'transform 0.2s',
          '&:hover': {
            transform: 'translateY(-4px)',
            boxShadow: 6,
          },
        }}
      >
        <CardContent sx={{ flexGrow: 1, textAlign: 'center' }}>
          <Avatar
            sx={{
              width: 64,
              height: 64,
              bgcolor: `${config.color}.main`,
              margin: '0 auto 16px',
            }}
          >
            {config.icon}
          </Avatar>
          <Typography variant="h6" gutterBottom>
            {badge.badgeType.replace(/_/g, ' ').toUpperCase()}
          </Typography>
          <Typography variant="body2" color="text.secondary">
            {config.description}
          </Typography>
          <Chip
            label={config.category === 'achievement' ? '成就' : config.category === 'milestone' ? '里程碑' : '特殊'}
            size="small"
            sx={{ mt: 1 }}
            color={config.color as any}
            variant="outlined"
          />
        </CardContent>
        <CardActions sx={{ justifyContent: 'center', pb: 2 }}>
          <Typography variant="caption" color="text.secondary">
            获得于 {formatTime(badge.awardedAt)}
          </Typography>
        </CardActions>
      </Card>
    )
  }

  return (
    <Box>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 3 }}>
        <Typography variant="h4" component="h1">
          徽章中心
        </Typography>
        <Box sx={{ display: 'flex', gap: 1 }}>
          <ToggleButtonGroup
            value={viewMode}
            exclusive
            onChange={handleViewModeChange}
            size="small"
          >
            <ToggleButton value="grid">网格</ToggleButton>
            <ToggleButton value="list">列表</ToggleButton>
          </ToggleButtonGroup>
          <Tooltip title="刷新">
            <span>
              <IconButton onClick={loadBadges} disabled={loading}>
                <RefreshIcon />
              </IconButton>
            </span>
          </Tooltip>
        </Box>
      </Box>

      {error && (
        <Alert severity="error" sx={{ mb: 3 }}>
          {error}
        </Alert>
      )}

      {/* 统计卡片 */}
      <Grid container spacing={2} sx={{ mb: 4 }}>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center' }}>
            <Typography variant="h4">{stats.total}</Typography>
            <Typography variant="body2" color="text.secondary">总徽章数</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center' }}>
            <Typography variant="h4" color="primary.main">{stats.byCategory.achievement}</Typography>
            <Typography variant="body2" color="text.secondary">成就徽章</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center' }}>
            <Typography variant="h4" color="warning.main">{stats.byCategory.milestone}</Typography>
            <Typography variant="body2" color="text.secondary">里程碑徽章</Typography>
          </Paper>
        </Grid>
        <Grid item xs={6} sm={3}>
          <Paper sx={{ p: 2, textAlign: 'center' }}>
            <Typography variant="h4" color="error.main">{stats.byCategory.special}</Typography>
            <Typography variant="body2" color="text.secondary">特殊徽章</Typography>
          </Paper>
        </Grid>
      </Grid>

      {/* 类别筛选 */}
      <Box sx={{ mb: 3 }}>
        <ToggleButtonGroup
          value={filterCategory}
          exclusive
          onChange={handleCategoryChange}
          size="small"
        >
          <ToggleButton value="all">全部</ToggleButton>
          <ToggleButton value="achievement">成就</ToggleButton>
          <ToggleButton value="milestone">里程碑</ToggleButton>
          <ToggleButton value="special">特殊</ToggleButton>
        </ToggleButtonGroup>
      </Box>

      {/* 徽章展示 */}
      {loading ? (
        <Grid container spacing={3}>
          {[1, 2, 3, 4, 5, 6].map((i) => (
            <Grid item xs={12} sm={6} md={4} lg={3} key={i}>
              <Skeleton variant="rectangular" height={280} />
            </Grid>
          ))}
        </Grid>
      ) : viewMode === 'grid' ? (
        filteredBadges.length > 0 ? (
          <Grid container spacing={3}>
            {filteredBadges.map((badge) => (
              <Grid item xs={12} sm={6} md={4} lg={3} key={badge.id}>
                {renderGridCard(badge)}
              </Grid>
            ))}
          </Grid>
        ) : (
          <Paper sx={{ p: 6, textAlign: 'center' }}>
            <EmojiEventsIcon sx={{ fontSize: 64, color: 'text.disabled', mb: 2 }} />
            <Typography variant="h6" color="text.secondary">
              暂无徽章
            </Typography>
            <Typography variant="body2" color="text.secondary">
              完成任务和达成成就来获得徽章
            </Typography>
          </Paper>
        )
      ) : (
        <TableContainer component={Paper}>
          <Table>
            <TableHead>
              <TableRow>
                <TableCell>徽章</TableCell>
                <TableCell>描述</TableCell>
                <TableCell>类别</TableCell>
                <TableCell>获得者</TableCell>
                <TableCell>获得时间</TableCell>
              </TableRow>
            </TableHead>
            <TableBody>
              {filteredBadges.map((badge) => {
                const config = getBadgeConfig(badge.badgeType)
                return (
                  <TableRow key={badge.id} hover>
                    <TableCell>
                      <Box sx={{ display: 'flex', alignItems: 'center', gap: 1 }}>
                        <Avatar sx={{ width: 32, height: 32, bgcolor: `${config.color}.main` }}>
                          {config.icon}
                        </Avatar>
                        <Typography variant="body2" fontWeight="medium">
                          {badge.badgeType.replace(/_/g, ' ')}
                        </Typography>
                      </Box>
                    </TableCell>
                    <TableCell>{config.description}</TableCell>
                    <TableCell>
                      <Chip
                        label={config.category === 'achievement' ? '成就' : config.category === 'milestone' ? '里程碑' : '特殊'}
                        size="small"
                        color={config.color as any}
                        variant="outlined"
                      />
                    </TableCell>
                    <TableCell>
                      <Typography variant="body2" color="text.secondary">
                        用户 {badge.userId.slice(0, 8)}...
                      </Typography>
                    </TableCell>
                    <TableCell>{formatTime(badge.awardedAt)}</TableCell>
                  </TableRow>
                )
              })}
            </TableBody>
          </Table>
        </TableContainer>
      )}

      {/* 用户徽章排行 */}
      {!loading && badgesByUser.length > 0 && (
        <Box sx={{ mt: 4 }}>
          <Typography variant="h6" sx={{ mb: 2 }}>
            徽章收藏家排行
          </Typography>
          <TableContainer component={Paper}>
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell sx={{ width: 80 }}>排名</TableCell>
                  <TableCell>用户</TableCell>
                  <TableCell sx={{ width: 120 }}>徽章数量</TableCell>
                  <TableCell sx={{ width: 200 }}>最近徽章</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {badgesByUser.slice(0, 10).map((user, index) => {
                  const latestBadge = user.badges.sort((a, b) => 
                    new Date(b.awardedAt).getTime() - new Date(a.awardedAt).getTime()
                  )[0]
                  const latestConfig = latestBadge ? getBadgeConfig(latestBadge.badgeType) : null
                  return (
                    <TableRow key={user.userId} hover>
                      <TableCell>
                        <Chip
                          label={index + 1}
                          size="small"
                          color={index < 3 ? 'warning' : 'default'}
                        />
                      </TableCell>
                      <TableCell>
                        <Typography variant="body2">
                          用户 {user.userId.slice(0, 8)}...
                        </Typography>
                      </TableCell>
                      <TableCell>
                        <Chip label={user.badgeCount} size="small" color="primary" />
                      </TableCell>
                      <TableCell>
                        {latestConfig && (
                          <Box sx={{ display: 'flex', alignItems: 'center', gap: 0.5 }}>
                            <Avatar sx={{ width: 24, height: 24, bgcolor: `${latestConfig.color}.main` }}>
                              {latestConfig.icon}
                            </Avatar>
                            <Typography variant="caption" color="text.secondary">
                              {latestBadge?.badgeType.replace(/_/g, ' ')}
                            </Typography>
                          </Box>
                        )}
                      </TableCell>
                    </TableRow>
                  )
                })}
              </TableBody>
            </Table>
          </TableContainer>
        </Box>
      )}
    </Box>
  )
}
