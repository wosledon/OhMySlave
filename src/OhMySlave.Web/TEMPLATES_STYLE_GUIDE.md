# Templates 页面列表样式说明

## 概述

本文档说明 OhMySlave 模板库页面 (`Templates.tsx`) 的列表样式实现。

## 设计目标

1. **简洁清晰** - 使用 MUI 标准组件，避免复杂自定义样式
2. **功能完整** - 保留搜索、筛选、查看详情、使用模板等所有功能
3. **响应式设计** - 适配移动端、平板和桌面设备
4. **可访问性** - 符合无障碍设计标准

## 组件结构

```
Templates
├── 页面标题栏
│   ├── 标题 (Typography h4)
│   └── 刷新按钮 (IconButton + Tooltip)
├── 筛选栏 (Paper)
│   ├── 搜索框 (TextField)
│   ├── 分类下拉框 (FormControl + Select)
│   └── 清除筛选按钮 (Button)
├── 模板列表 (Paper + List)
│   ├── 骨架屏加载状态
│   ├── 错误状态
│   ├── 空状态
│   └── 列表项 (ListItem)
│       ├── 头像 (ListItemAvatar + Avatar)
│       ├── 文本内容 (ListItemText)
│       │   ├── 标题 + 内置标签
│       │   └── 分类标签 + 描述
│       └── 操作按钮 (ListItemSecondaryAction)
├── 创建对话框 (Dialog)
├── 查看对话框 (Dialog)
└── 通知 (Snackbar + Alert)
```

## 列表项样式规范

### 容器样式

```tsx
<ListItem
  sx={{
    py: 2,              // 上下内边距
    px: 3,              // 左右内边距
    borderBottom: '1px solid',
    borderColor: 'divider',
    '&:hover': {
      backgroundColor: 'action.hover',
    },
  }}
}
```

### 头像样式

```tsx
<Avatar
  sx={{
    width: 48,
    height: 48,
    bgcolor: `${categoryColor}.light`,
    color: `${categoryColor}.main`,
    borderRadius: 2,
  }}
>
```

### 标题样式

- 字体：`subtitle1`
- 字重：`600` (加粗)
- 行高：`1.4`
- 内置标签：小尺寸 Chip，成功色

### 描述样式

- 字体：`body2`
- 颜色：`text.secondary`
- 最大行数：2 行 (使用 `-webkit-line-clamp`)
- 超出省略：`overflow: hidden`

### 分类标签

```tsx
<Chip
  label={getCategoryLabel(template.category)}
  size="small"
  color={getCategoryColor(template.category)}
  variant="outlined"
  sx={{ height: 24, borderRadius: 1, fontWeight: 500 }}
/>
```

### 操作按钮

- 查看按钮：`outlined` 变体
- 使用按钮：`contained` 变体
- 最小宽度：`70px`
- 圆角：`1` (小圆角)

## 响应式设计

### 移动端 (< 600px)
- 筛选栏：垂直堆叠
- 搜索框：完整宽度
- 列表项：自适应高度

### 平板 (600px - 960px)
- 筛选栏：水平排列
- 搜索框：最小宽度 200px
- 列表项：标准内边距

### 桌面 (> 960px)
- 容器：最大宽度限制
- 列表项：完整展示
- 操作按钮：并排显示

## 状态处理

### 加载状态
- 显示 5 个骨架屏列表项
- 刷新按钮禁用并显示旋转动画

### 错误状态
- 显示红色 Alert 组件
- 显示错误消息

### 空状态
- 有筛选条件：提示"未找到模板"
- 无筛选条件：提示"暂无模板"
- 提供"清除筛选"操作

## 分类系统

| 分类值 | 分类标签 | 颜色 | 图标 |
|--------|----------|------|------|
| development | 开发 | primary | CodeIcon |
| writing | 写作 | secondary | AutoStoriesIcon |
| analysis | 分析 | info | ScienceIcon |
| general | 通用 | success | BusinessIcon |

## 动画效果

### 刷新图标旋转
```css
@keyframes spin {
  from { transform: rotate(0deg); }
  to { transform: rotate(360deg); }
}
```

### 悬停效果
- 列表项背景色变化
- 过渡时间：默认 MUI 过渡

## 可访问性

- 使用语义化 HTML 标签
- 按钮包含图标和文本
- Tooltip 提供额外说明
- 颜色对比度符合 WCAG 标准

## 技术实现

### 使用的 MUI 组件
- `List`, `ListItem`, `ListItemAvatar`, `ListItemText`, `ListItemSecondaryAction`
- `Avatar`, `Chip`, `Divider`
- `Paper`, `Box`, `Typography`, `Button`
- `TextField`, `Select`, `MenuItem`, `FormControl`, `InputLabel`
- `Dialog`, `DialogTitle`, `DialogContent`, `DialogActions`
- `Snackbar`, `Alert`, `Tooltip`, `IconButton`
- `Skeleton` (加载骨架屏)

### TypeScript 类型
```tsx
import type { TeamTemplate } from '../types'
```

### 状态管理
- `useState` - 组件状态
- `useEffect` - 副作用处理
- `useCallback` - 回调函数记忆
- `useMemo` - 计算结果缓存

## 构建验证

确保以下命令执行成功：

```bash
# 类型检查
npm run type-check

# 构建
npm run build

# 开发服务器
npm run dev
```

## 文件位置

- 组件文件：`src/OhMySlave.Web/src/pages/Templates.tsx`
- 服务文件：`src/OhMySlave.Web/src/services/templates.ts`
- 类型定义：`src/OhMySlave.Web/src/types/index.ts`

## 更新日志

### v2.0 - 列表视图重写
- ✅ 使用 MUI 标准 List 组件
- ✅ 简化自定义样式
- ✅ 优化列表项布局
- ✅ 添加清除筛选功能
- ✅ 改进响应式设计
- ✅ 完善加载/错误/空状态
