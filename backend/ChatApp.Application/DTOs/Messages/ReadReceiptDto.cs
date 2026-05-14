namespace ChatApp.Application.DTOs.Messages;

public class ReadReceiptDto
{
    public Guid UserId { get; set; }
    public string Username { get; set; } = string.Empty;
    public DateTime ReadAt { get; set; }
}
