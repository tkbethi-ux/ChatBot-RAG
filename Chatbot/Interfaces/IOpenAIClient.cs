namespace Chatbot.Interfaces
{
    public interface IOpenAIClient
    {
        Task<float[]> CreateEmbeddingAsync(string model, string input, CancellationToken ct);
        Task<string> CreateAnswerAsync(string model, string instructions, string input, CancellationToken ct);
    }
}
