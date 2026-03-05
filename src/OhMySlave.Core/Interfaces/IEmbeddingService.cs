namespace OhMySlave.Core.Interfaces;

/// <summary>
/// 向量嵌入服务接口
/// </summary>
public interface IEmbeddingService
{
    /// <summary>
    /// 生成文本的向量嵌入
    /// </summary>
    Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 批量生成向量嵌入
    /// </summary>
    Task<float[][]> GenerateEmbeddingsAsync(IEnumerable<string> texts, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// 计算两个向量的相似度（余弦相似度）
    /// </summary>
    double CalculateSimilarity(float[] vector1, float[] vector2);
    
    /// <summary>
    /// 搜索最相似的向量
    /// </summary>
    Task<List<EmbeddingResult>> SearchSimilarAsync(
        float[] queryVector,
        IEnumerable<EmbeddingDocument> documents,
        int topK = 10,
        CancellationToken cancellationToken = default);
}

/// <summary>
/// 嵌入文档
/// </summary>
public class EmbeddingDocument
{
    public string Id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public float[] Vector { get; set; } = Array.Empty<float>();
    public Dictionary<string, object>? Metadata { get; set; }
}

/// <summary>
/// 嵌入搜索结果
/// </summary>
public class EmbeddingResult
{
    public string Id { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public double Similarity { get; set; }
    public Dictionary<string, object>? Metadata { get; set; }
}
