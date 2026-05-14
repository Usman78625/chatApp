using ChatApp.Application.Common.Interfaces;
using ChatApp.Application.Common.Models;
using ChatApp.Application.DTOs.Groups;
using ChatApp.Application.DTOs.Users;
using ChatApp.Domain.Entities;
using ChatApp.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Application.Services;

public class GroupService : IGroupService
{
    private readonly IAppDbContext _context;

    public GroupService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<List<GroupDto>>> GetUserGroupsAsync(Guid userId)
    {
        var groups = await _context.GroupMembers
            .Where(gm => gm.UserId == userId)
            .Include(gm => gm.Group)
            .ThenInclude(g => g.Members)
            .ThenInclude(m => m.User)
            .Select(gm => gm.Group)
            .ToListAsync();

        var groupDtos = groups.Select(MapToGroupDto).ToList();
        return Result<List<GroupDto>>.Success(groupDtos);
    }

    public async Task<Result<GroupDto>> CreateGroupAsync(CreateGroupRequest request, Guid createdBy)
    {
        var group = new Group
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            CreatedBy = createdBy,
            CreatedAt = DateTime.UtcNow
        };

        var members = new List<GroupMember>();

        // Always add creator as admin
        members.Add(new GroupMember
        {
            GroupId = group.Id,
            UserId = createdBy,
            Role = GroupRole.Admin,
            JoinedAt = DateTime.UtcNow
        });

        // Add other selected members
        foreach (var memberId in request.MemberIds ?? [])
        {
            if (memberId != createdBy) // Don't add creator twice
            {
                members.Add(new GroupMember
                {
                    GroupId = group.Id,
                    UserId = memberId,
                    Role = GroupRole.Member,
                    JoinedAt = DateTime.UtcNow
                });
            }
        }

        _context.Groups.Add(group);
        _context.GroupMembers.AddRange(members);
        await _context.SaveChangesAsync();

        // Reload the group with members and users to return complete DTO
        var createdGroup = await _context.Groups
            .Include(g => g.Members)
            .ThenInclude(m => m.User)
            .FirstOrDefaultAsync(g => g.Id == group.Id);

        return Result<GroupDto>.Created(MapToGroupDto(createdGroup!));
    }

    public async Task<Result<GroupDto>> GetGroupByIdAsync(Guid groupId)
    {
        var group = await _context.Groups
            .Include(g => g.Members)
            .ThenInclude(m => m.User)
            .FirstOrDefaultAsync(g => g.Id == groupId);

        if (group == null)
            return Result<GroupDto>.NotFound("Group not found");

        return Result<GroupDto>.Success(MapToGroupDto(group));
    }

    public async Task<Result<bool>> AddMemberToGroupAsync(Guid groupId, Guid userId)
    {
        var group = await _context.Groups.FindAsync(groupId);
        if (group == null)
            return Result<bool>.NotFound("Group not found");

        var user = await _context.Users.FindAsync(userId);
        if (user == null)
            return Result<bool>.NotFound("User not found");

        var exists = await _context.GroupMembers
            .AnyAsync(gm => gm.GroupId == groupId && gm.UserId == userId);

        if (exists)
            return Result<bool>.BadRequest("User is already a member of this group");

        _context.GroupMembers.Add(new GroupMember
        {
            GroupId = groupId,
            UserId = userId,
            Role = GroupRole.Member,
            JoinedAt = DateTime.UtcNow
        });

        await _context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

    public async Task<Result<bool>> RemoveMemberFromGroupAsync(Guid groupId, Guid userId)
    {
        var member = await _context.GroupMembers
            .FirstOrDefaultAsync(gm => gm.GroupId == groupId && gm.UserId == userId);

        if (member == null)
            return Result<bool>.NotFound("Member not found");

        _context.GroupMembers.Remove(member);
        await _context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

    private GroupDto MapToGroupDto(Group group) => new()
    {
        Id = group.Id,
        Name = group.Name,
        Description = group.Description,
        CreatedBy = group.CreatedBy,
        CreatedAt = group.CreatedAt,
        Members = group.Members?.Select(m => MapToUserDto(m.User)).ToList() ?? []
    };

    private UserDto MapToUserDto(ChatApp.Domain.Entities.User user) => new()
    {
        Id = user.Id,
        Username = user.Username,
        Email = user.Email,
        AvatarColor = user.AvatarColor,
        IsOnline = user.IsOnline,
        LastSeen = user.LastSeen
    };
}
