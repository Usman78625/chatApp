using ChatApp.Application.DTOs.Messages;
using ChatApp.Application.DTOs.Users;

namespace ChatApp.Application.DTOs.Conversations;

public class ConversationDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? AvatarColor { get; set; }
    public MessageDto? LastMessage { get; set; }
    public int UnreadCount { get; set; }
    public bool IsGroup { get; set; }
    public UserDto? OtherUser { get; set; }
}
