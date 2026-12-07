
using Microsoft.AspNetCore.Mvc;
using PromoCatcher.Services;

namespace PromoCatcher.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MessagesController : ControllerBase
{
    private readonly MessageFilterService _messageFilterService;

    public MessagesController(MessageFilterService messageFilterService)
    {
        _messageFilterService = messageFilterService;
    }

    [HttpPost]
    public async Task<IActionResult> ReceiveMessage([FromBody] string message)
    {
        var results = await _messageFilterService.FilterMessage(message);

        return Ok(results);
    }
}
