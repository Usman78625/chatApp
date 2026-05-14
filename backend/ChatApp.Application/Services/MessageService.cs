using ChatApp.Application.Common.Interfaces;
using ChatApp.Application.Common.Models;
using ChatApp.Application.DTOs.Messages;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Application.Services;

public class MessageService : IMessageService
{
    private readonly IAppDbContext _context;

    public MessageService(IAppDbContext context)
    {
        _context = context;
    }

    public async Task<Result<PagedMessagesResponse>> GetDirectMessagesAsync(Guid userId, Guid otherUserId, int page = 1, int pageSize = 50)
    {
        var messages = await _context.Messages
            .Where(m => (m.SenderId == userId && m.RecipientId == otherUserId) ||
                        (m.SenderId == otherUserId && m.RecipientId == userId))
            .Where(m => m.GroupId == null)
            .Include(m => m.Sender)
            .Include(m => m.ReadReceipts)
            .ThenInclude(rr => rr.User)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        var totalCount = messages.Count;
        var pagedMessages = messages
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Reverse()
            .Select(MapToMessageDto)
            .ToList();

        return Result<PagedMessagesResponse>.Success(new PagedMessagesResponse
        {
            Messages = pagedMessages,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<Result<PagedMessagesResponse>> GetGroupMessagesAsync(Guid groupId, int page = 1, int pageSize = 50)
    {
        var messages = await _context.Messages
            .Where(m => m.GroupId == groupId)
            .Include(m => m.Sender)
            .Include(m => m.ReadReceipts)
            .ThenInclude(rr => rr.User)
            .OrderByDescending(m => m.CreatedAt)
            .ToListAsync();

        var totalCount = messages.Count;
        var pagedMessages = messages
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Reverse()
            .Select(MapToMessageDto)
            .ToList();

        return Result<PagedMessagesResponse>.Success(new PagedMessagesResponse
        {
            Messages = pagedMessages,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        });
    }

    public async Task<Result<bool>> DeleteMessageAsync(Guid messageId, Guid userId)
    {
        var message = await _context.Messages.FindAsync(messageId);
        if (message == null)
            return Result<bool>.NotFound("Message not found");

        if (message.SenderId != userId)
            return Result<bool>.BadRequest("You can only delete your own messages");

        message.IsDeleted = true;
        await _context.SaveChangesAsync();
        return Result<bool>.Success(true);
    }

    private MessageDto MapToMessageDto(ChatApp.Domain.Entities.Message message) => new()
    {
        Id = message.Id,
        SenderId = message.SenderId,
        SenderUsername = message.Sender?.Username ?? "Unknown",
        SenderAvatarColor = message.Sender?.AvatarColor,
        GroupId = message.GroupId,
        RecipientId = message.RecipientId,
        Content = message.Content,
        Type = message.Type,
        IsDeleted = message.IsDeleted,
        CreatedAt = message.CreatedAt,
        EditedAt = message.EditedAt,
        ReadReceipts = message.ReadReceipts?.Select(rr => new ReadReceiptDto
        {
            UserId = rr.UserId,
            Username = rr.User?.Username ?? "Unknown",
            ReadAt = rr.ReadAt
        }).ToList() ?? []
    };
}
