namespace Chatbot.Controllers;

using Chatbot.Interfaces;
using Microsoft.AspNetCore.Mvc;


[ApiController]
[Route("")]
public class StatusController : ControllerBase
{
    private readonly IKnowledgeIndex _index;

    public StatusController(IKnowledgeIndex index)
    {
        _index = index;
    }

    [HttpGet("status")]
    public IActionResult Status()
    {
        return Ok(new
        {
            isIndexReady = _index.IsReady,
            indexStatus = _index.Status,
            chunks = _index.ChunkCount
        });
    }
}

