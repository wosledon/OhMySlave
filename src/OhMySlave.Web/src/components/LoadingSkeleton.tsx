import React from 'react'
import { Box, Skeleton, Grid, Card, CardContent } from '@mui/material'

interface LoadingSkeletonProps {
  variant?: 'circular' | 'rectangular' | 'rounded' | 'text'
  width?: string | number
  height?: string | number
  count?: number
  animation?: 'pulse' | 'wave' | false
}

/**
 * 通用加载骨架屏组件
 * 用于在数据加载时显示占位内容
 */
export const LoadingSkeleton: React.FC<LoadingSkeletonProps> = ({
  variant = 'rectangular',
  width,
  height,
  count = 1,
  animation = 'pulse',
}) => {
  return (
    <>
      {Array.from({ length: count }).map((_, index) => (
        <Skeleton
          key={index}
          variant={variant}
          width={width}
          height={height}
          animation={animation}
          sx={{
            borderRadius: variant === 'circular' ? '50%' : 2,
            bgcolor: 'grey.200',
          }}
        />
      ))}
    </>
  )
}

/**
 * 统计卡片骨架屏
 * 用于 Dashboard 统计卡片的加载状态
 */
export const StatCardSkeleton: React.FC = () => {
  return (
    <Card sx={{ borderRadius: 3, boxShadow: 2 }}>
      <CardContent>
        <Box sx={{ display: 'flex', alignItems: 'center', gap: 2 }}>
          <Skeleton variant="circular" width={48} height={48} />
          <Box sx={{ flex: 1 }}>
            <Skeleton variant="text" width="60%" height={24} sx={{ mb: 1 }} />
            <Skeleton variant="text" width="40%" height={32} />
          </Box>
        </Box>
      </CardContent>
    </Card>
  )
}

/**
 * 表格骨架屏
 * 用于 DataGrid 表格的加载状态
 */
export const TableSkeleton: React.FC<{ rows?: number; columns?: number }> = ({
  rows = 5,
  columns = 4,
}) => {
  return (
    <Box sx={{ width: '100%' }}>
      <Box sx={{ display: 'flex', gap: 2, mb: 2, p: 2 }}>
        {Array.from({ length: columns }).map((_, i) => (
          <Skeleton key={i} variant="text" width={`${100 / columns}%`} height={40} />
        ))}
      </Box>
      {Array.from({ length: rows }).map((_, rowIndex) => (
        <Box key={rowIndex} sx={{ display: 'flex', gap: 2, p: 2, borderBottom: 1, borderColor: 'divider' }}>
          {Array.from({ length: columns }).map((_, colIndex) => (
            <Skeleton
              key={colIndex}
              variant="text"
              width={`${100 / columns}%`}
              height={32}
            />
          ))}
        </Box>
      ))}
    </Box>
  )
}

/**
 * 列表骨架屏
 * 用于列表项的加载状态
 */
export const ListSkeleton: React.FC<{ count?: number }> = ({ count = 5 }) => {
  return (
    <Box sx={{ width: '100%' }}>
      {Array.from({ length: count }).map((_, index) => (
        <Box
          key={index}
          sx={{
            display: 'flex',
            alignItems: 'center',
            gap: 2,
            p: 2,
            borderBottom: index < count - 1 ? 1 : 0,
            borderColor: 'divider',
          }}
        >
          <Skeleton variant="circular" width={40} height={40} />
          <Box sx={{ flex: 1 }}>
            <Skeleton variant="text" width="70%" height={24} sx={{ mb: 0.5 }} />
            <Skeleton variant="text" width="50%" height={20} />
          </Box>
        </Box>
      ))}
    </Box>
  )
}

/**
 * 卡片网格骨架屏
 * 用于卡片网格布局的加载状态
 */
export const CardGridSkeleton: React.FC<{ count?: number }> = ({ count = 6 }) => {
  return (
    <Grid container spacing={3}>
      {Array.from({ length: count }).map((_, index) => (
        <Grid item xs={12} sm={6} md={4} key={index}>
          <Card sx={{ borderRadius: 3 }}>
            <Skeleton variant="rectangular" height={140} />
            <CardContent>
              <Skeleton variant="text" width="80%" height={32} sx={{ mb: 1 }} />
              <Skeleton variant="text" width="60%" height={24} />
            </CardContent>
          </Card>
        </Grid>
      ))}
    </Grid>
  )
}

/**
 * 页面内容骨架屏
 * 用于整个页面内容的加载状态
 */
export const PageSkeleton: React.FC = () => {
  return (
    <Box sx={{ p: 3 }}>
      <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', mb: 4 }}>
        <Skeleton variant="text" width={200} height={48} />
        <Skeleton variant="rectangular" width={150} height={40} />
      </Box>
      
      <Grid container spacing={3} sx={{ mb: 4 }}>
        {Array.from({ length: 4 }).map((_, index) => (
          <Grid item xs={12} sm={6} md={3} key={index}>
            <StatCardSkeleton />
          </Grid>
        ))}
      </Grid>
      
      <Card sx={{ borderRadius: 3 }}>
        <CardContent>
          <Skeleton variant="text" width="30%" height={32} sx={{ mb: 2 }} />
          <TableSkeleton rows={5} columns={5} />
        </CardContent>
      </Card>
    </Box>
  )
}

export default LoadingSkeleton
