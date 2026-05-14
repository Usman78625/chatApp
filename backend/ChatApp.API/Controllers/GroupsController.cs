using ChatApp.Application.Common.Interfaces;
using ChatApp.Application.DTOs.Groups;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ChatApp.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class GroupsController : ControllerBase
{
    private readonly IGroupService _groupService;
    private readonly ICurrentUserService _currentUserService;

    public GroupsController(IGroupService groupService, ICurrentUserService currentUserService)
    {
        _groupService = groupService;
        _currentUserService = currentUserService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUserGroups()
    {
        var userId = _currentUserService.UserId;
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _groupService.GetUserGroupsAsync(userId.Value);
        if (!result.IsSuccess)
            return BadRequest(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost]
    public async Task<IActionResult> CreateGroup([FromBody] CreateGroupRequest request)
    {
        var userId = _currentUserService.UserId;
        if (!userId.HasValue)
            return Unauthorized();

        var result = await _groupService.CreateGroupAsync(request, userId.Value);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { error = result.Error });

        return CreatedAtAction(nameof(GetGroupById), new { id = result.Value!.Id }, result.Value);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetGroupById([FromRoute] Guid id)
    {
        var result = await _groupService.GetGroupByIdAsync(id);
        if (!result.IsSuccess)
            return NotFound(new { error = result.Error });

        return Ok(result.Value);
    }

    [HttpPost("{id}/members")]
    public async Task<IActionResult> AddMemberToGroup([FromRoute] Guid id, [FromBody] AddMemberRequest request)
    {
        var result = await _groupService.AddMemberToGroupAsync(id, request.UserId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { error = result.Error });

        return Ok(new { message = "Member added successfully" });
    }

    [HttpDelete("{id}/members/{userId}")]
    public async Task<IActionResult> RemoveMemberFromGroup([FromRoute] Guid id, [FromRoute] Guid userId)
    {
        var result = await _groupService.RemoveMemberFromGroupAsync(id, userId);
        if (!result.IsSuccess)
            return StatusCode(result.StatusCode, new { error = result.Error });

        return Ok(new { message = "Member removed successfully" });
    }
}

public class AddMemberRequest
{
    public Guid UserId { get; set; }
}
