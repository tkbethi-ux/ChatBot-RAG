namespace Chatbot.Services;

using Chatbot.Interfaces;
using Chatbot.Models;
using Microsoft.Extensions.Options;

public class AnswerService : IAnswerService
{
    private readonly IOpenAIClient _client;
    private readonly string _model;

    public AnswerService(IOpenAIClient client, IOptions<OpenAIOptions> options)
    {
        _client = client;
        _model = options.Value.ChatModel;
    }

    public Task<string> AnswerAsync(string question, string context, CancellationToken ct)
    {
        var instructions =
            "You are a helpful support assistant. " +
            "Use ONLY the provided CONTEXT to answer the QUESTION. " +
            "If the answer is not in the context, say you do not know and ask one clarifying question. " +
            "At the end, include a 'Sources' section listing the SOURCE lines you used.";

        var input = $"QUESTION:\n{question}\n\nCONTEXT:\n{context}";
        return _client.CreateAnswerAsync(_model, instructions, input, ct);
    }
}

