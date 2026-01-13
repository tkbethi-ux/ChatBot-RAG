namespace Chatbot.Services;

using Chatbot.Interfaces;
using Chatbot.Models;
using Microsoft.Extensions.Options;


public class Retriever : IRetriever
{
    private readonly IKnowledgeIndex _index;
    private readonly IEmbeddingService _embedder;
    private readonly int _topK;

    public Retriever(IKnowledgeIndex index, IEmbeddingService embedder, IOptions<OpenAIOptions> options)
    {
        _index = index;
        _embedder = embedder;
        _topK = options.Value.TopK;
    }

    public async Task<List<(KnowledgeChunk Chunk, double Score)>> RetrieveTopAsync(string question, CancellationToken ct)
    {
        var q = await _embedder.EmbedAsync(question, ct);
        var all = _index.AllChunks;

        return all.Select(c => (Chunk: c, Score: CosineSimilarity(q, c.Embedding)))
                  .OrderByDescending(x => x.Score)
                  .Take(_topK)
                  .ToList();
    }

    private static double CosineSimilarity(float[] a, float[] b)
    {
        double dot = 0, normA = 0, normB = 0;
        int len = Math.Min(a.Length, b.Length);

        for (int i = 0; i < len; i++)
        {
            dot += a[i] * b[i];
            normA += a[i] * a[i];
            normB += b[i] * b[i];
        }

        if (normA == 0 || normB == 0) return 0;
        return dot / (Math.Sqrt(normA) * Math.Sqrt(normB));
    }
}
