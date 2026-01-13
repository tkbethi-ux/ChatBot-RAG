namespace Chatbot.Services;


using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using Chatbot.Interfaces;
using Chatbot.Models;
using Microsoft.Extensions.Options;


public class OpenAIClient : IOpenAIClient
{
    private const string BaseUrl = "https://api.openai.com/v1";
    private readonly HttpClient _http;

    public OpenAIClient(IOptions<OpenAIOptions> options)
    {
        var apiKey = options.Value.ApiKey;
        if (string.IsNullOrWhiteSpace(apiKey))
            throw new Exception("OpenAI:ApiKey is missing in appsettings.json");

        _http = new HttpClient();
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);
    }

    public async Task<float[]> CreateEmbeddingAsync(string model, string input, CancellationToken ct)
    {
        var url = $"{BaseUrl}/embeddings";
        var body = new { model, input };

        using var resp = await _http.PostAsync(
            url,
            new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"),
            ct);

        var json = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            throw new Exception($"Embedding error: {resp.StatusCode} - {json}");

        using var doc = JsonDocument.Parse(json);
        return doc.RootElement.GetProperty("data")[0].GetProperty("embedding")
            .EnumerateArray()
            .Select(x => x.GetSingle())
            .ToArray();
    }

    public async Task<string> CreateAnswerAsync(string model, string instructions, string input, CancellationToken ct)
    {
        var url = $"{BaseUrl}/responses";
        var body = new
        {
            model,
            instructions,
            input,
            temperature = 0.2
        };

        using var resp = await _http.PostAsync(
            url,
            new StringContent(JsonSerializer.Serialize(body), Encoding.UTF8, "application/json"),
            ct);

        var json = await resp.Content.ReadAsStringAsync(ct);
        if (!resp.IsSuccessStatusCode)
            throw new Exception($"Response error: {resp.StatusCode} - {json}");

        using var doc = JsonDocument.Parse(json);

        var sb = new StringBuilder();
        foreach (var item in doc.RootElement.GetProperty("output").EnumerateArray())
        {
            if (item.TryGetProperty("content", out var contentArray))
            {
                foreach (var c in contentArray.EnumerateArray())
                {
                    if (c.TryGetProperty("text", out var t))
                        sb.Append(t.GetString());
                }
            }
        }
        return sb.ToString();
    }
}

