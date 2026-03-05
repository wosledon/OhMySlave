using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;
using OhMySlave.Core.Entities;
using OhMySlave.Core.Interfaces;
using OhMySlave.Core.Services;

namespace OhMySlave.ServiceTests;

public class WorkflowEngineTests
{
    private readonly Mock<IAgentOrchestratorService> _orchestratorServiceMock;
    private readonly Mock<IToolRegistry> _toolRegistryMock;
    private readonly Mock<ILogger<WorkflowEngine>> _loggerMock;
    private readonly WorkflowEngine _workflowEngine;

    public WorkflowEngineTests()
    {
        _orchestratorServiceMock = new Mock<IAgentOrchestratorService>();
        _toolRegistryMock = new Mock<IToolRegistry>();
        _loggerMock = new Mock<ILogger<WorkflowEngine>>();
        _workflowEngine = new WorkflowEngine(
            _orchestratorServiceMock.Object,
            _toolRegistryMock.Object,
            _loggerMock.Object);
    }

    [Fact]
    public async Task ExecuteAsync_SequentialWorkflow_ShouldExecuteNodesInSequence()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "SequentialWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "input1", Name = "InputNode", Type = WorkflowNodeType.Input, OutputMappings = ["inputData"] },
                new() { Id = "agent1", Name = "AgentNode", Type = WorkflowNodeType.Agent, AgentId = "agent1", OutputMappings = ["agentResult"] },
                new() { Id = "output1", Name = "OutputNode", Type = WorkflowNodeType.Output, InputMappings = ["agentResult"] }
            },
            Edges = new List<WorkflowEdge>
            {
                new() { From = "input1", To = "agent1" },
                new() { From = "agent1", To = "output1" }
            },
            Variables = new Dictionary<string, object> { ["teamId"] = "team1" }
        };

        var executionResult = new ExecutionResult
        {
            Success = true,
            Result = "Agent execution result"
        };

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(executionResult);

        // Act
        var result = await _workflowEngine.ExecuteAsync(graph, "task1");

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(WorkflowStatus.Completed);
        result!.ExecutedNodes.Should().Contain("input1");
        result!.ExecutedNodes.Should().Contain("agent1");
        result!.ExecutedNodes.Should().Contain("output1");
    }

    [Fact]
    public async Task ExecuteAsync_ParallelWorkflow_ShouldExecuteInParallel()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "ParallelWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "parallel1", Name = "ParallelNode", Type = WorkflowNodeType.Parallel },
                new() { Id = "agent1", Name = "AgentNode1", Type = WorkflowNodeType.Agent, AgentId = "agent1" },
                new() { Id = "agent2", Name = "AgentNode2", Type = WorkflowNodeType.Agent, AgentId = "agent2" }
            },
            Edges = new List<WorkflowEdge>
            {
                new() { From = "parallel1", To = "agent1" },
                new() { From = "parallel1", To = "agent2" }
            },
            Variables = new Dictionary<string, object> { ["teamId"] = "team1" }
        };

        var executionResult = new ExecutionResult
        {
            Success = true,
            Result = "Result"
        };

        _orchestratorServiceMock.SetupSequence(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(executionResult)
            .ReturnsAsync(executionResult);

        // Act
        var result = await _workflowEngine.ExecuteAsync(graph, "task1");

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(WorkflowStatus.Completed);
        result!.ExecutedNodes.Should().Contain("parallel1");
        result!.ExecutedNodes.Should().Contain("agent1");
        result!.ExecutedNodes.Should().Contain("agent2");
    }

    [Fact]
    public async Task GetStatusAsync_WithExistingExecution_ReturnsContext()
    {
        // Arrange
        var graph = new WorkflowGraph { Name = "TestWorkflow" };
        var context = new WorkflowExecutionContext
        {
            TaskId = "task1",
            Graph = graph,
            Status = WorkflowStatus.Running
        };

        // Use reflection to add execution context
        typeof(WorkflowEngine)
            .GetField("_runningWorkflows", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(_workflowEngine, new System.Collections.Concurrent.ConcurrentDictionary<string, WorkflowExecutionContext>
            {
                ["task1"] = context
            });

        // Act
        var result = await _workflowEngine.GetStatusAsync("task1");

        // Assert
        result.Should().NotBeNull();
        result!.TaskId.Should().Be("task1");
        result!.Status.Should().Be(WorkflowStatus.Running);
    }

    [Fact]
    public async Task GetStatusAsync_WithNonExistingExecution_ThrowsKeyNotFoundException()
    {
        // Arrange
        // Ensure no running workflows

        // Act & Assert
        await Assert.ThrowsAsync<KeyNotFoundException>(() => _workflowEngine.GetStatusAsync("non-existing"));
    }

    [Fact]
    public async Task CancelAsync_WithRunningWorkflow_CancelsExecution()
    {
        // Arrange
        var graph = new WorkflowGraph { Name = "TestWorkflow" };
        var context = new WorkflowExecutionContext
        {
            TaskId = "task1",
            Graph = graph,
            Status = WorkflowStatus.Running
        };

        typeof(WorkflowEngine)
            .GetField("_runningWorkflows", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(_workflowEngine, new System.Collections.Concurrent.ConcurrentDictionary<string, WorkflowExecutionContext>
            {
                ["task1"] = context
            });

        var cts = new CancellationTokenSource();
        typeof(WorkflowEngine)
            .GetField("_cancellationTokens", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)
            ?.SetValue(_workflowEngine, new System.Collections.Concurrent.ConcurrentDictionary<string, CancellationTokenSource>
            {
                ["task1"] = cts
            });

        // Act
        await _workflowEngine.CancelAsync("task1");

        // Assert
        Thread.Sleep(200); // 等待取消完成
        var cancellationTokensField = typeof(WorkflowEngine)
            .GetField("_cancellationTokens", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
        var cancellationTokens = (System.Collections.Concurrent.ConcurrentDictionary<string, CancellationTokenSource>)cancellationTokensField!.GetValue(_workflowEngine)!;
        cancellationTokens.Should().ContainKey("task1");
        cancellationTokens["task1"].Token.IsCancellationRequested.Should().BeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_ConditionNode_EvaluatesCondition()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "ConditionalWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "condition1", Name = "ConditionNode", Type = WorkflowNodeType.Condition, Condition = "{{score}} == 100" },
                new() { Id = "success", Name = "SuccessNode", Type = WorkflowNodeType.Output }
            },
            Edges = new List<WorkflowEdge>
            {
                new() { From = "condition1", To = "success" }
            },
            Variables = new Dictionary<string, object> { ["score"] = 100 }
        };

        // Act
        var result = await _workflowEngine.ExecuteAsync(graph, "task1");

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(WorkflowStatus.Completed);
        result!.ExecutedNodes.Should().Contain("condition1");
    }

    [Fact]
    public async Task ExecuteAsync_AgentNode_ExecutesAgent()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "AgentWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "agent1", Name = "AgentNode", Type = WorkflowNodeType.Agent, AgentId = "agent1", OutputMappings = ["result"] }
            },
            Edges = new List<WorkflowEdge>(),
            Variables = new Dictionary<string, object> { ["teamId"] = "team1" }
        };

        var executionResult = new ExecutionResult
        {
            Success = true,
            Result = "Agent output"
        };

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(executionResult);

        // Act
        var result = await _workflowEngine.ExecuteAsync(graph, "task1");

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(WorkflowStatus.Completed);
        result!.NodeResults.Should().ContainKey("agent1");
    }

    [Fact]
    public async Task ExecuteAsync_OutputNode_CollectsOutput()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "OutputWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "agent1", Name = "AgentNode", Type = WorkflowNodeType.Agent, OutputMappings = ["agentResult"] },
                new() { Id = "output1", Name = "OutputNode", Type = WorkflowNodeType.Output, OutputMappings = ["agentResult"] }
            },
            Edges = new List<WorkflowEdge>
            {
                new() { From = "agent1", To = "output1" }
            },
            Variables = new Dictionary<string, object> { ["teamId"] = "team1" }
        };

        var executionResult = new ExecutionResult
        {
            Success = true,
            Result = "Agent output"
        };

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(executionResult);

        // Act
        var result = await _workflowEngine.ExecuteAsync(graph, "task1");

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(WorkflowStatus.Completed);
        result!.Variables.Should().ContainKey("agentResult");
    }

    [Fact]
    public async Task ExecuteAsync_SequenceNode_ExecutesSequentially()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "SequenceWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "sequence1", Name = "SequenceNode", Type = WorkflowNodeType.Sequence },
                new() { Id = "node1", Name = "Node1", Type = WorkflowNodeType.Output },
                new() { Id = "node2", Name = "Node2", Type = WorkflowNodeType.Output }
            },
            Edges = new List<WorkflowEdge>
            {
                new() { From = "sequence1", To = "node1" },
                new() { From = "sequence1", To = "node2" }
            },
            Variables = new Dictionary<string, object> { ["teamId"] = "team1" }
        };

        var executionResult = new ExecutionResult { Success = true, Result = "Result" };

        _orchestratorServiceMock.SetupSequence(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(executionResult)
            .ReturnsAsync(executionResult);

        // Act
        var result = await _workflowEngine.ExecuteAsync(graph, "task1");

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(WorkflowStatus.Completed);
    }

    [Fact]
    public async Task ExecuteAsync_NodeFailure_SetsErrorNodes()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "ErrorWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "agent1", Name = "AgentNode", Type = WorkflowNodeType.Agent, AgentId = "agent1" }
            },
            Edges = new List<WorkflowEdge>(),
            Variables = new Dictionary<string, object> { ["teamId"] = "team1" }
        };

        var executionResult = new ExecutionResult
        {
            Success = false,
            Error = "Agent failed"
        };

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(executionResult);

        // Act
        var result = await _workflowEngine.ExecuteAsync(graph, "task1");

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(WorkflowStatus.Completed); // Workflow completed even with node failure
        result!.ErrorNodes.Should().Contain("agent1");
    }

    [Fact]
    public async Task ExecuteAsync_NoStartNode_ThrowsInvalidOperationException()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "InvalidWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "agent1", Name = "AgentNode", Type = WorkflowNodeType.Agent }
            },
            Edges = new List<WorkflowEdge>() // No edges means no start node
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _workflowEngine.ExecuteAsync(graph, "task1"));
    }

    [Fact]
    public async Task ExecuteAsync_CancellationRequested_SetsCancelledStatus()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "CancellationWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "agent1", Name = "AgentNode", Type = WorkflowNodeType.Agent, AgentId = "agent1" }
            },
            Edges = new List<WorkflowEdge>(),
            Variables = new Dictionary<string, object> { ["teamId"] = "team1" }
        };

        _orchestratorServiceMock.Setup(o => o.ExecuteTaskAsync("team1", It.IsAny<string>(), null, It.IsAny<CancellationToken>()))
            .ThrowsAsync(new OperationCanceledException());

        // Act
        var result = await _workflowEngine.ExecuteAsync(graph, "task1", cancellationToken: new CancellationToken(true));

        // Assert
        result.Should().NotBeNull();
        result!.Status.Should().Be(WorkflowStatus.Cancelled);
    }

    [Fact]
    public async Task ExecuteAsync_AgentNodeWithNoAgentId_ThrowsInvalidOperationException()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "InvalidAgentWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "agent1", Name = "AgentNode", Type = WorkflowNodeType.Agent }
            },
            Edges = new List<WorkflowEdge>(),
            Variables = new Dictionary<string, object> { ["teamId"] = "team1" }
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _workflowEngine.ExecuteAsync(graph, "task1"));
    }

    [Fact]
    public async Task ExecuteAsync_NoTeamId_ThrowsInvalidOperationException()
    {
        // Arrange
        var graph = new WorkflowGraph
        {
            Name = "MissingTeamWorkflow",
            Nodes = new List<WorkflowNode>
            {
                new() { Id = "agent1", Name = "AgentNode", Type = WorkflowNodeType.Agent, AgentId = "agent1" }
            },
            Edges = new List<WorkflowEdge>(),
            Variables = new Dictionary<string, object>() // No teamId
        };

        // Act & Assert
        await Assert.ThrowsAsync<InvalidOperationException>(() => _workflowEngine.ExecuteAsync(graph, "task1"));
    }
}
