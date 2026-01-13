using Chatbot.Models;

namespace Chatbot.Interfaces
{
    public interface IRetriever
    {
        Task<List<(KnowledgeChunk Chunk, double Score)>> RetrieveTopAsync(string question, CancellationToken ct);
    }
}
