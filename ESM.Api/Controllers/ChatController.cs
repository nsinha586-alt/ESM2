using ESM.Application.DTOs;
using ESM.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ESM.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ChatController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost]
    public async Task<IActionResult> Chat(
        [FromBody] ChatRequestDto request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Message is required.");
        }

        var answer = await _chatService.GetResponseAsync(
            request.Message,
            cancellationToken);

        return Ok(new ChatResponseDto
        {
            Answer = answer
        });
    }
}