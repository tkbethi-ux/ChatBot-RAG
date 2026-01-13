namespace Chatbot.Controllers;


using System.Text;
using Chatbot.Interfaces;
using Chatbot.Models;

using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("")]
public class ChatController : ControllerBase
{
    private readonly IKnowledgeIndex _index;
    private readonly IRetriever _retriever;
    private readonly IAnswerService _answer;

    public ChatController(IKnowledgeIndex index, IRetriever retriever, IAnswerService answer)
    {
        _index = index;
        _retriever = retriever;
        _answer = answer;
    }

    [HttpPost("chat")]
    public async Task<ActionResult<RagAnswer>> Chat([FromBody] ChatRequest request, CancellationToken ct)
    {
        if (!_index.IsReady)
            return Problem($"Index is still loading. Status: {_index.Status}");

        if (_index.ChunkCount == 0)
            return Problem("No chunks were created. Make sure your docs files contain enough text.");

        if (request == null || string.IsNullOrWhiteSpace(request.Question))
            return BadRequest("Question is required.");

        var top = await _retriever.RetrieveTopAsync(request.Question, ct);

        var context = new StringBuilder();
        foreach (var item in top)
        {
            context.AppendLine($"SOURCE: {item.Chunk.SourceFile} (part {item.Chunk.ChunkIndex})");
            context.AppendLine(item.Chunk.Text);
            context.AppendLine("-----");
        }

        var answerText = await _answer.AnswerAsync(request.Question, context.ToString(), ct);

        var sources = top.Select(x => new RagSource(x.Chunk.SourceFile, x.Chunk.ChunkIndex, x.Score)).ToList();
        return Ok(new RagAnswer(answerText, sources));
    }
}

