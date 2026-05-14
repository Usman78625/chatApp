using ChatApp.Domain.Enums;

namespace ChatApp.Application.DTOs.Messages;

public class MessageDto
{
    public Guid Id { get; set; }
    public Guid SenderId { get; set; }
    public string SenderUsername { get; set; } = string.Empty;
    public string? SenderAvatarColor { get; set; }
    public Guid? GroupId { get; set; }
    public Guid? RecipientId { get; set; }
    public string Content { get; set; } = string.Empty;
    public MessageType Type { get; set; }
    public bool IsDeleted { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? EditedAt { get; set; }
    public List<ReadReceiptDto> ReadReceipts { get; set; } = [];
}
