namespace Chatbot.Services;


using Chatbot.Interfaces;
using Chatbot.Models;
using Microsoft.Extensions.Options;



public class EmbeddingService : IEmbeddingService
{
    private readonly IOpenAIClient _client;
    private readonly string _model;

    public EmbeddingService(IOpenAIClient client, IOptions<OpenAIOptions> options)
    {
        _client = client;
        _model = options.Value.EmbeddingModel;
    }

    public Task<float[]> EmbedAsync(string text, CancellationToken ct)
        => _client.CreateEmbeddingAsync(_model, text, ct);
}

