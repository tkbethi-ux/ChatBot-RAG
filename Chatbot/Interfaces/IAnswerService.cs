namespace Chatbot.Interfaces
{
    public interface IAnswerService
    {
        Task<string> AnswerAsync(string question, string context, CancellationToken ct);
    }
}
