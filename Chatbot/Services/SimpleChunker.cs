namespace Chatbot.Services;

using Chatbot.Interfaces;
using Chatbot.Models;
using Microsoft.Extensions.Options;

public class SimpleChunker : IChunker
{
    private readonly int _chunkSize;
    private readonly int _overlap;

    public SimpleChunker(IOptions<OpenAIOptions> options)
    {
        _chunkSize = options.Value.ChunkSizeCharacters;
        _overlap = options.Value.ChunkOverlapCharacters;
    }

    public List<string> SplitIntoChunks(string text)
    {
        text = (text ?? "").Replace("\r\n", "\n").Trim();
        var result = new List<string>();
        int start = 0;

        while (start < text.Length)
        {
            int length = Math.Min(_chunkSize, text.Length - start);
            var chunk = text.Substring(start, length).Trim();

            if (!string.IsNullOrWhiteSpace(chunk))
                result.Add(chunk);

            if (start + length >= text.Length) break;
            start = Math.Max(0, start + length - _overlap);
        }

        return result;
    }
}

