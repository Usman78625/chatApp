using ChatApp.Application.Common.Models;
using ChatApp.Application.DTOs.Groups;

namespace ChatApp.Application.Common.Interfaces;

public interface IGroupService
{
    Task<Result<List<GroupDto>>> GetUserGroupsAsync(Guid userId);
    Task<Result<GroupDto>> CreateGroupAsync(CreateGroupRequest request, Guid createdBy);
    Task<Result<GroupDto>> GetGroupByIdAsync(Guid groupId);
    Task<Result<bool>> AddMemberToGroupAsync(Guid groupId, Guid userId);
    Task<Result<bool>> RemoveMemberFromGroupAsync(Guid groupId, Guid userId);
}
