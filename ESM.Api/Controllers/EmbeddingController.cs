using ESM.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ESM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmbeddingController : ControllerBase
{
    private readonly IEmbeddingService _embeddingService;

    public EmbeddingController(
        IEmbeddingService embeddingService)
    {
        _embeddingService = embeddingService;
    }

    [HttpPost]
    public async Task<IActionResult> Generate(
        [FromBody] string text,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(text))
            return BadRequest("Text is required.");

        var embedding =
            await _embeddingService.GenerateEmbeddingAsync(
                text, cancellationToken);

        return Ok(new
        {
            Dimensions = embedding.Length,
            Embedding = embedding
        });
    }
}