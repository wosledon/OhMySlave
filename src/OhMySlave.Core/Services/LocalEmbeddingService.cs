using System.Collections.Concurrent;
using Microsoft.Extensions.Logging;
using OhMySlave.Core.Interfaces;

namespace OhMySlave.Core.Services;

/// <summary>
/// 本地向量嵌入服务（使用简化的词袋模型 + TF-IDF）
/// 生产环境建议集成 OpenAI Embeddings 或其他专业向量服务
/// </summary>
public class LocalEmbeddingService : IEmbeddingService, IDisposable
{
    private readonly ConcurrentDictionary<string, float> _vocabulary = new();
    private readonly ConcurrentDictionary<string, float> _idf = new();
    private readonly int _dimension;
    private readonly ILogger<LocalEmbeddingService> _logger;
    private int _documentCount;

    public LocalEmbeddingService(int dimension = 384, ILogger<LocalEmbeddingService> logger = null)
    {
        _dimension = dimension;
        _logger = logger;
        _documentCount = 0;
    }

    public Task<float[]> GenerateEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        var tokens = Tokenize(text);
        var vector = new float[_dimension];
        
        // 简单的哈希映射到固定维度
        foreach (var token in tokens)
        {
            var index = Math.Abs(token.GetHashCode()) % _dimension;
            vector[index] += 1.0f;
        }
        
        // L2 归一化
        Normalize(vector);
        
        return Task.FromResult(vector);
    }

    public async Task<float[][]> GenerateEmbeddingsAsync(IEnumerable<string> texts, CancellationToken cancellationToken = default)
    {
        var tasks = texts.Select(t => GenerateEmbeddingAsync(t, cancellationToken));
        return await Task.WhenAll(tasks);
    }

    public double CalculateSimilarity(float[] vector1, float[] vector2)
    {
        if (vector1.Length != vector2.Length)
            throw new ArgumentException("Vectors must have the same dimension");

        double dotProduct = 0;
        double norm1 = 0;
        double norm2 = 0;

        for (int i = 0; i < vector1.Length; i++)
        {
            dotProduct += vector1[i] * vector2[i];
            norm1 += vector1[i] * vector1[i];
            norm2 += vector2[i] * vector2[i];
        }

        if (norm1 == 0 || norm2 == 0)
            return 0;

        return dotProduct / (Math.Sqrt(norm1) * Math.Sqrt(norm2));
    }

    public async Task<List<EmbeddingResult>> SearchSimilarAsync(
        float[] queryVector,
        IEnumerable<EmbeddingDocument> documents,
        int topK = 10,
        CancellationToken cancellationToken = default)
    {
        var results = new List<(EmbeddingDocument doc, double similarity)>();

        foreach (var doc in documents)
        {
            if (cancellationToken.IsCancellationRequested)
                break;

            var similarity = CalculateSimilarity(queryVector, doc.Vector);
            results.Add((doc, similarity));
        }

        return results
            .OrderByDescending(r => r.similarity)
            .Take(topK)
            .Select(r => new EmbeddingResult
            {
                Id = r.doc.Id,
                Content = r.doc.Content,
                Similarity = r.similarity,
                Metadata = r.doc.Metadata
            })
            .ToList();
    }

    /// <summary>
    /// 更新 IDF 权重（调用此方法后需要重新计算所有文档的向量）
    /// </summary>
    public void UpdateCorpus(IEnumerable<string> documents)
    {
        var docList = documents.ToList();
        _documentCount = docList.Count;
        
        // 计算每个词在多少文档中出现
        var docFrequency = new ConcurrentDictionary<string, int>();
        
        Parallel.ForEach(docList, doc =>
        {
            var tokens = Tokenize(doc).Distinct();
            foreach (var token in tokens)
            {
                docFrequency.AddOrUpdate(token, 1, (_, v) => v + 1);
                _vocabulary.TryAdd(token, 1.0f);
            }
        });
        
        // 计算 IDF
        foreach (var kvp in docFrequency)
        {
            var idf = Math.Log((double)_documentCount / (kvp.Value + 1)) + 1;
            _idf[kvp.Key] = (float)idf;
        }
        
        _logger?.LogInformation("Updated corpus with {Count} documents, vocabulary size: {Vocab}", 
            _documentCount, _vocabulary.Count);
    }

    /// <summary>
    /// 使用 TF-IDF 生成嵌入
    /// </summary>
    public async Task<float[]> GenerateTfidfEmbeddingAsync(string text, CancellationToken cancellationToken = default)
    {
        var tokens = Tokenize(text);
        var tf = new Dictionary<string, float>();
        
        // 计算词频
        foreach (var token in tokens)
        {
            tf[token] = tf.GetValueOrDefault(token, 0) + 1;
        }
        
        // 归一化 TF
        var maxTf = tf.Values.DefaultIfEmpty(1).Max();
        
        var vector = new float[_dimension];
        foreach (var kvp in tf)
        {
            if (_idf.TryGetValue(kvp.Key, out var idf))
            {
                var normalizedTf = 0.5f + 0.5f * (kvp.Value / maxTf);
                var tfidf = normalizedTf * idf;
                var index = Math.Abs(kvp.Key.GetHashCode()) % _dimension;
                vector[index] += tfidf;
            }
        }
        
        Normalize(vector);
        return await Task.FromResult(vector);
    }

    private static List<string> Tokenize(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new List<string>();

        return text.ToLower()
            .Split(new[] { ' ', '\t', '\n', '\r', ',', '.', '!', '?', ';', ':', '"', '\'', '(', ')', '[', ']', '{', '}' }, 
                StringSplitOptions.RemoveEmptyEntries)
            .Where(t => t.Length > 1)
            .ToList();
    }

    private static void Normalize(float[] vector)
    {
        var norm = Math.Sqrt(vector.Sum(v => v * v));
        if (norm > 0)
        {
            for (int i = 0; i < vector.Length; i++)
            {
                vector[i] /= (float)norm;
            }
        }
    }

    public void Dispose()
    {
        _vocabulary.Clear();
        _idf.Clear();
    }
}
