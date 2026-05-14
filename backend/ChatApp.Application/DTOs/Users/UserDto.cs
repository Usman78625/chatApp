namespace ChatApp.Application.DTOs.Users;

public class UserDto
{
    public Guid Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? AvatarColor { get; set; }
    public bool IsOnline { get; set; }
    public DateTime? LastSeen { get; set; }
}
