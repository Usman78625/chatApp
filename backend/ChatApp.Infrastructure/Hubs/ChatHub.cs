using ChatApp.Application.Common.Interfaces;
using ChatApp.Application.DTOs.Messages;
using ChatApp.Domain.Entities;
using ChatApp.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using System.Collections.Concurrent;
using System.Security.Claims;

namespace ChatApp.Infrastructure.Hubs;

[Authorize]
public class ChatHub : Hub
{
    private readonly IAppDbContext _context;
    private static readonly ConcurrentDictionary<string, Guid> _connectionUserMap = new();

    public ChatHub(IAppDbContext context)
    {
        _context = context;
    }

    public override async Task OnConnectedAsync()
    {
        var userId = GetUserId();
        _connectionUserMap[Context.ConnectionId] = userId;

        var user = await _context.Users.FindAsync(userId);
        if (user != null)
        {
            user.IsOnline = true;
            user.LastSeen = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        var groups = await _context.GroupMembers
            .Where(gm => gm.UserId == userId)
            .Select(gm => gm.GroupId.ToString())
            .ToListAsync();

        foreach (var groupId in groups)
            await Groups.AddToGroupAsync(Context.ConnectionId, groupId);

        await Clients.Others.SendAsync("UserOnline", userId);
        await base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        if (_connectionUserMap.TryRemove(Context.ConnectionId, out var userId))
        {
            var stillConnected = _connectionUserMap.Values.Contains(userId);
            if (!stillConnected)
            {
                var user = await _context.Users.FindAsync(userId);
                if (user != null)
                {
                    user.IsOnline = false;
                    user.LastSeen = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
                await Clients.Others.SendAsync("UserOffline", userId);
            }
        }
        await base.OnDisconnectedAsync(exception);
    }

    public async Task SendDirectMessage(Guid recipientId, string content)
    {
        var senderId = GetUserId();
        var message = new Message
        {
            Id = Guid.NewGuid(),
            SenderId = senderId,
            RecipientId = recipientId,
            Content = content,
            Type = MessageType.Text,
            CreatedAt = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        var sender = await _context.Users.FindAsync(senderId);
        var dto = MapToMessageDto(message, sender);

        await Clients.User(recipientId.ToString()).SendAsync("ReceiveDirectMessage", dto);
        await Clients.Caller.SendAsync("ReceiveDirectMessage", dto);
    }

    public async Task SendGroupMessage(Guid groupId, string content)
    {
        var senderId = GetUserId();
        var isMember = await _context.GroupMembers
            .AnyAsync(gm => gm.GroupId == groupId && gm.UserId == senderId);

        if (!isMember)
            return;

        var message = new Message
        {
            Id = Guid.NewGuid(),
            SenderId = senderId,
            GroupId = groupId,
            Content = content,
            Type = MessageType.Text,
            CreatedAt = DateTime.UtcNow
        };

        _context.Messages.Add(message);
        await _context.SaveChangesAsync();

        var sender = await _context.Users.FindAsync(senderId);
        var dto = MapToMessageDto(message, sender);

        await Clients.Group(groupId.ToString()).SendAsync("ReceiveGroupMessage", dto);
    }

    public async Task MarkAsRead(Guid messageId)
    {
        var userId = GetUserId();
        var alreadyRead = await _context.MessageReadReceipts
            .AnyAsync(r => r.MessageId == messageId && r.UserId == userId);

        if (alreadyRead)
            return;

        _context.MessageReadReceipts.Add(new MessageReadReceipt
        {
            MessageId = messageId,
            UserId = userId,
            ReadAt = DateTime.UtcNow
        });
        await _context.SaveChangesAsync();

        var message = await _context.Messages.FindAsync(messageId);
        if (message?.SenderId != null)
        {
            var user = await _context.Users.FindAsync(userId);
            await Clients.User(message.SenderId.ToString())
                .SendAsync("MessageRead", new { messageId, userId, username = user?.Username, readAt = DateTime.UtcNow });
        }
    }

    public async Task StartTyping(string conversationId)
    {
        var userId = GetUserId();
        await Clients.OthersInGroup(conversationId)
            .SendAsync("TypingStarted", new { userId, conversationId });
    }

    public async Task StopTyping(string conversationId)
    {
        var userId = GetUserId();
        await Clients.OthersInGroup(conversationId)
            .SendAsync("TypingStopped", new { userId, conversationId });
    }

    public async Task JoinGroup(string groupId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, groupId);
    }

    public async Task LeaveGroup(string groupId)
    {
        await Groups.RemoveFromGroupAsync(Context.ConnectionId, groupId);
    }

    public async Task EditMessage(Guid messageId, string newContent)
    {
        var userId = GetUserId();
        var message = await _context.Messages.FindAsync(messageId);

        if (message?.SenderId != userId || string.IsNullOrWhiteSpace(newContent))
            return;

        message.Content = newContent.Trim();
        await _context.SaveChangesAsync();

        // Determine broadcast target
        if (message.GroupId.HasValue)
            await Clients.Group(message.GroupId.ToString()).SendAsync("MessageEdited", messageId, newContent);
        else if (message.RecipientId.HasValue)
        {
            await Clients.User(message.RecipientId.ToString()).SendAsync("MessageEdited", messageId, newContent);
            await Clients.Caller.SendAsync("MessageEdited", messageId, newContent);
        }
    }

    public async Task DeleteMessage(Guid messageId)
    {
        var userId = GetUserId();
        var message = await _context.Messages.FindAsync(messageId);

        if (message?.SenderId != userId)
            return;

        message.IsDeleted = true;
        await _context.SaveChangesAsync();

        // Determine broadcast target
        if (message.GroupId.HasValue)
            await Clients.Group(message.GroupId.ToString()).SendAsync("MessageDeleted", messageId);
        else if (message.RecipientId.HasValue)
        {
            await Clients.User(message.RecipientId.ToString()).SendAsync("MessageDeleted", messageId);
            await Clients.Caller.SendAsync("MessageDeleted", messageId);
        }
    }

    private Guid GetUserId()
    {
        var userIdClaim = Context.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(userIdClaim!);
    }

    private MessageDto MapToMessageDto(Message message, User? sender)
    {
        return new MessageDto
        {
            Id = message.Id,
            SenderId = message.SenderId,
            SenderUsername = sender?.Username ?? "Unknown",
            SenderAvatarColor = sender?.AvatarColor,
            GroupId = message.GroupId,
            RecipientId = message.RecipientId,
            Content = message.Content,
            Type = message.Type,
            IsDeleted = message.IsDeleted,
            CreatedAt = message.CreatedAt,
            EditedAt = message.EditedAt,
            ReadReceipts = []
        };
    }
}
