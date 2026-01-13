using Chatbot.Interfaces;
using Chatbot.Models;

namespace Chatbot.Services;

public class IndexBuildHostedService : BackgroundService
{
    private readonly IWebHostEnvironment _env;
    private readonly IKnowledgeIndex _index;
    private readonly IChunker _chunker;
    private readonly IEmbeddingService _embedder;

    public IndexBuildHostedService(
        IWebHostEnvironment env,
        IKnowledgeIndex index,
        IChunker chunker,
        IEmbeddingService embedder)
    {
        _env = env;
        _index = index;
        _chunker = chunker;
        _embedder = embedder;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var docsFolder = Path.Combine(_env.ContentRootPath, "docs");

        try
        {
            _index.SetLoading("Looking for documents...");

            if (!Directory.Exists(docsFolder))
            {
                _index.SetFailed($"Docs folder not found: {docsFolder}");
                return;
            }

            var files = Directory.GetFiles(docsFolder, "*.*", SearchOption.AllDirectories)
                .Where(f => f.EndsWith(".txt", StringComparison.OrdinalIgnoreCase) ||
                            f.EndsWith(".md", StringComparison.OrdinalIgnoreCase))
                .ToList();

            _index.SetLoading($"Found {files.Count} document files. Creating embeddings...");
            Console.WriteLine($"Found {files.Count} document files. Creating embeddings...");

            var chunksOut = new List<KnowledgeChunk>();

            foreach (var file in files)
            {
                var text = await File.ReadAllTextAsync(file, stoppingToken);
                var chunks = _chunker.SplitIntoChunks(text);

                for (int i = 0; i < chunks.Count; i++)
                {
                    var chunkText = chunks[i];
                    var vec = await _embedder.EmbedAsync(chunkText, stoppingToken);

                    chunksOut.Add(new KnowledgeChunk
                    {
                        SourceFile = Path.GetFileName(file),
                        ChunkIndex = i,
                        Text = chunkText,
                        Embedding = vec
                    });
                }
            }

            _index.ReplaceAll(chunksOut);
            _index.SetReady($"Ready. Total chunks in memory: {chunksOut.Count}");
        }
        catch (Exception ex)
        {
            _index.SetFailed($"Indexing failed: {ex.Message}");
        }
    }
}

