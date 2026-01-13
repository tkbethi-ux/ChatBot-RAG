using Chatbot.Models;

namespace Chatbot.Interfaces
{
    public interface IKnowledgeIndex
    {
        bool IsReady { get; }
        string Status { get; }
        int ChunkCount { get; }

        IReadOnlyList<KnowledgeChunk> AllChunks { get; }

        void SetLoading(string status);
        void SetReady(string status);
        void SetFailed(string status);
        void ReplaceAll(List<KnowledgeChunk> chunks);
    }
}
