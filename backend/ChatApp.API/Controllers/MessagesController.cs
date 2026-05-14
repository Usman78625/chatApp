using ChatApp.Application.Common.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class MessagesController : ControllerBase
{
    private readonly IMessageService _messageService;
    private readonly ICurrentUserService _currentUserService;

    public MessagesController(IMessageService messageService, ICurrentUserService currentUserService)
    {
        _messageService = messageService;
        _currentUserService = currentUserService;
    }

    [HttpGet("direct/{userId}")]
    public async Task<IActionResult> GetDirectMessages([FromRoute] Guid userId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var currentUserId = _currentUserService.UserId;
        if (!currentUserId.HasValue)
            return Unauthorized();

        var result = await _messageService.GetDirectMessagesAsync(currentUserId.Value, userId, page, pageSize);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpGet("group/{groupId}")]
    public async Task<IActionResult> GetGroupMessages([FromRoute] Guid groupId, [FromQuery] int page = 1, [FromQuery] int pageSize = 50)
    {
        var result = await _messageService.GetGroupMessagesAsync(groupId, page, pageSize);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteMessage([FromRoute] Guid id)
    {
        var currentUserId = _currentUserService.UserId;
        if (!currentUserId.HasValue)
            return Unauthorized();

        var result = await _messageService.DeleteMessageAsync(id, currentUserId.Value);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { error = result.Error });

        return Ok(new { message = "Message deleted successfully" });
    }
}
