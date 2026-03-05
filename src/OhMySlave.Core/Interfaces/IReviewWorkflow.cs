namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 评审结果
/// </summary>
public class ReviewResult
{
    public bool Approved { get; set; }
    public List<string> Comments { get; set; } = new();
    public List<string> RequiredChanges { get; set; } = new();
    public int Score { get; set; }  // 0-100
    public string? Summary { get; set; }
}

/// <summary>
/// 评审标准
/// </summary>
public class ReviewCriteria
{
    public List<string> Requirements { get; set; } = new();
    public List<string> Checkpoints { get; set; } = new();
    public Dictionary<string, object> Standards { get; set; } = new();
    public int MinScore { get; set; } = 70;
}

/// <summary>
/// 评审工作流接口
/// </summary>
public interface IReviewWorkflow
{
    int MaxRounds { get; set; }
    
    Task<ReviewResult> ExecuteAsync(
        string taskId,
        string content,
        ReviewCriteria criteria,
        CancellationToken cancellationToken = default);
}
