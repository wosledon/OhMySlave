import { useCallback, useMemo } from 'react'
import ReactFlow, {
  Background,
  Controls,
  MiniMap,
  useNodesState,
  useEdgesState,
  Position,
  type Node,
  type Edge,
  type NodeTypes,
} from 'reactflow'
import 'reactflow/dist/style.css'
import {
  Box,
  Paper,
  Typography,
  Chip,
  Avatar,
  useTheme,
  alpha,
} from '@mui/material'
import SmartToyIcon from '@mui/icons-material/SmartToy'
import GroupsIcon from '@mui/icons-material/Groups'
import TaskIcon from '@mui/icons-material/Task'

interface AgentNodeData {
  label: string
  role: string
  status: 'active' | 'inactive' | 'busy' | 'idle'
  avatarColor: string
}

interface WorkflowNode extends Node {
  type: 'agent' | 'start' | 'end'
  data: AgentNodeData
}

interface Agent {
  id: string
  name: string
  role: string
  isActive: boolean
}

interface TeamWorkflowProps {
  agents: Agent[]
  workflowType: string
  activeAgentId?: string
  height?: number
}

// 自定义节点样式
const AgentNode = ({ data }: { data: AgentNodeData }) => {
  const theme = useTheme()
  
  const statusColors = {
    active: '#22c55e',
    inactive: '#94a3b8',
    busy: '#f59e0b',
    idle: '#38bdf8',
  }

  return (
    <Box
      sx={{
        padding: 2,
        borderRadius: 3,
        backgroundColor: theme.palette.background.paper,
        border: `2px solid ${alpha(data.avatarColor || theme.palette.primary.main, 0.3)}`,
        boxShadow: '0 4px 12px rgba(0, 0, 0, 0.1)',
        minWidth: 180,
        transition: 'all 0.2s ease',
        '&:hover': {
          boxShadow: '0 8px 24px rgba(0, 0, 0, 0.15)',
          transform: 'translateY(-2px)',
        },
      }}
    >
      <Box sx={{ display: 'flex', alignItems: 'center', gap: 1.5, mb: 1 }}>
        <Avatar
          sx={{
            width: 40,
            height: 40,
            bgcolor: alpha(data.avatarColor || theme.palette.primary.main, 0.2),
            color: data.avatarColor || theme.palette.primary.main,
          }}
        >
          <SmartToyIcon fontSize="small" />
        </Avatar>
        <Box sx={{ flex: 1 }}>
          <Typography variant="subtitle2" fontWeight={600} noWrap>
            {data.label}
          </Typography>
          <Typography variant="caption" color="text.secondary" noWrap>
            {data.role}
          </Typography>
        </Box>
      </Box>
      <Chip
        label={data.status}
        size="small"
        sx={{
          height: 20,
          fontSize: '0.65rem',
          fontWeight: 600,
          bgcolor: alpha(statusColors[data.status], 0.15),
          color: statusColors[data.status],
          '& .MuiChip-label': {
            px: 1,
          },
        }}
      />
    </Box>
  )
}

const StartNode = ({ data }: { data: AgentNodeData }) => {
  const theme = useTheme()
  
  return (
    <Box
      sx={{
        padding: 2,
        borderRadius: 9999,
        backgroundColor: alpha(theme.palette.success.main, 0.15),
        border: `2px solid ${theme.palette.success.main}`,
        minWidth: 120,
        textAlign: 'center',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        gap: 1,
      }}
    >
      <TaskIcon color="success" fontSize="small" />
      <Typography variant="subtitle2" fontWeight={600} color="success.main">
        {data.label}
      </Typography>
    </Box>
  )
}

const EndNode = ({ data }: { data: AgentNodeData }) => {
  const theme = useTheme()
  
  return (
    <Box
      sx={{
        padding: 2,
        borderRadius: 9999,
        backgroundColor: alpha(theme.palette.primary.main, 0.15),
        border: `2px solid ${theme.palette.primary.main}`,
        minWidth: 120,
        textAlign: 'center',
        display: 'flex',
        alignItems: 'center',
        justifyContent: 'center',
        gap: 1,
      }}
    >
      <GroupsIcon color="primary" fontSize="small" />
      <Typography variant="subtitle2" fontWeight={600} color="primary.main">
        {data.label}
      </Typography>
    </Box>
  )
}

const nodeTypes: NodeTypes = {
  agent: AgentNode,
  start: StartNode,
  end: EndNode,
}

export default function TeamWorkflow({
  agents,
  workflowType,
  activeAgentId,
  height = 400,
}: TeamWorkflowProps) {
  const theme = useTheme()

  // 根据工作流类型生成节点和边
  const { initialNodes, initialEdges } = useMemo(() => {
    const nodes: WorkflowNode[] = []
    const edges: Edge[] = []
    
    // 起始节点
    nodes.push({
      id: 'start',
      type: 'start',
      position: { x: 100, y: 200 },
      data: { label: '任务开始', role: '入口', status: 'active', avatarColor: theme.palette.success.main },
      sourcePosition: Position.Right,
      targetPosition: Position.Left,
    })

    // Agent 节点
    const agentColors = [
      theme.palette.primary.main,
      theme.palette.secondary.main,
      theme.palette.tertiary?.main || theme.palette.info.main,
      theme.palette.warning.main,
      theme.palette.success.main,
    ]

    agents.forEach((agent, index) => {
      const x = 300 + index * 220
      const y = 200
      
      nodes.push({
        id: agent.id,
        type: 'agent',
        position: { x, y },
        data: {
          label: agent.name,
          role: agent.role,
          status: activeAgentId === agent.id ? 'active' : agent.isActive ? 'idle' : 'inactive',
          avatarColor: agentColors[index % agentColors.length],
        },
        sourcePosition: Position.Right,
        targetPosition: Position.Left,
      })

      // 连接边
      if (index === 0) {
        edges.push({
          id: `start-${agent.id}`,
          source: 'start',
          target: agent.id,
          type: 'smoothstep',
          animated: activeAgentId === agent.id,
          style: { stroke: theme.palette.primary.main, strokeWidth: 2 },
        })
      } else {
        const prevAgent = agents[index - 1]
        edges.push({
          id: `${prevAgent.id}-${agent.id}`,
          source: prevAgent.id,
          target: agent.id,
          type: 'smoothstep',
          animated: activeAgentId === agent.id,
          style: { stroke: theme.palette.primary.main, strokeWidth: 2 },
        })
      }
    })

    // 结束节点
    const endX = 300 + agents.length * 220
    nodes.push({
      id: 'end',
      type: 'end',
      position: { x: endX, y: 200 },
      data: { label: '任务完成', role: '出口', status: 'active', avatarColor: theme.palette.primary.main },
      sourcePosition: Position.Right,
      targetPosition: Position.Left,
    })

    // 连接到结束节点
    if (agents.length > 0) {
      const lastAgent = agents[agents.length - 1]
      edges.push({
        id: `${lastAgent.id}-end`,
        source: lastAgent.id,
        target: 'end',
        type: 'smoothstep',
        animated: false,
        style: { stroke: theme.palette.primary.main, strokeWidth: 2 },
      })
    }

    return { initialNodes: nodes, initialEdges: edges }
  }, [agents, activeAgentId, theme])

  const [nodes, setNodes, onNodesChange] = useNodesState(initialNodes)
  const [edges, setEdges, onEdgesChange] = useEdgesState(initialEdges)

  // 当 agents 变化时更新节点
  useMemo(() => {
    setNodes(initialNodes)
    setEdges(initialEdges)
  }, [initialNodes, initialEdges, setNodes, setEdges])

  return (
    <Paper
      sx={{
        borderRadius: 3,
        overflow: 'hidden',
        border: `1px solid ${alpha(theme.palette.divider, 0.5)}`,
      }}
    >
      <Box sx={{ p: 2, borderBottom: 1, borderColor: 'divider', bgcolor: 'background.default' }}>
        <Box sx={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
          <Typography variant="h6" fontWeight={600}>
            团队工作流
          </Typography>
          <Chip
            label={workflowType === 'sequential' ? '顺序执行' : workflowType === 'parallel' ? '并行执行' : workflowType}
            size="small"
            variant="outlined"
            sx={{ borderRadius: 1, fontWeight: 500 }}
          />
        </Box>
      </Box>
      <Box sx={{ height: `${height}px`, width: '100%' }}>
        <ReactFlow
          nodes={nodes}
          edges={edges}
          onNodesChange={onNodesChange}
          onEdgesChange={onEdgesChange}
          nodeTypes={nodeTypes}
          fitView
          attributionPosition="bottom-left"
          defaultEdgeOptions={{
            type: 'smoothstep',
            style: { stroke: theme.palette.primary.main, strokeWidth: 2 },
          }}
        >
          <Controls 
            showInteractive={false}
            style={{
              backgroundColor: theme.palette.background.paper,
              borderRadius: 8,
              border: `1px solid ${alpha(theme.palette.divider, 0.5)}`,
              boxShadow: '0 2px 8px rgba(0, 0, 0, 0.1)',
            }}
          />
          <MiniMap
            nodeColor={(node) => {
              switch (node.type) {
                case 'start':
                  return theme.palette.success.main
                case 'end':
                  return theme.palette.primary.main
                default:
                  return theme.palette.primary.main
              }
            }}
            maskColor={alpha(theme.palette.mode === 'dark' ? '#0f172a' : '#f1f5f9', 0.8)}
            style={{
              backgroundColor: theme.palette.background.paper,
              borderRadius: 8,
              border: `1px solid ${alpha(theme.palette.divider, 0.5)}`,
              boxShadow: '0 2px 8px rgba(0, 0, 0, 0.1)',
            }}
          />
          <Background 
            color={alpha(theme.palette.primary.main, 0.2)} 
            gap={20} 
            size={1}
          />
        </ReactFlow>
      </Box>
    </Paper>
  )
}
