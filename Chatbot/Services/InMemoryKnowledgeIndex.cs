using Chatbot.Interfaces;
using Chatbot.Models;

namespace Chatbot.Services;

public class InMemoryKnowledgeIndex : IKnowledgeIndex
{
    private readonly object _lock = new();
    private List<KnowledgeChunk> _chunks = new();

    public bool IsReady { get; private set; }
    public string Status { get; private set; } = "Starting...";
    public int ChunkCount { get { lock (_lock) return _chunks.Count; } }

    public IReadOnlyList<KnowledgeChunk> AllChunks
    {
        get { lock (_lock) return _chunks.ToList(); }
    }

    public void SetLoading(string status)
    {
        IsReady = false;
        Status = status;
    }

    public void SetReady(string status)
    {
        IsReady = true;
        Status = status;
    }

    public void SetFailed(string status)
    {
        IsReady = false;
        Status = status;
    }

    public void ReplaceAll(List<KnowledgeChunk> chunks)
    {
        lock (_lock)
        {
            _chunks = chunks;
        }
    }
}

