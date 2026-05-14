namespace ChatApp.Domain.Entities;

public class User
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? AvatarColor { get; set; }
    public bool IsOnline { get; set; }
    public DateTime? LastSeen { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<GroupMember> GroupMemberships { get; set; } = [];
    public ICollection<Message> SentMessages { get; set; } = [];
    public ICollection<MessageReadReceipt> MessageReadReceipts { get; set; } = [];
}
