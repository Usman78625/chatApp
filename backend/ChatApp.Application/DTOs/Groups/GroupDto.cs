using ChatApp.Application.DTOs.Users;

namespace ChatApp.Application.DTOs.Groups;

public class GroupDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<UserDto> Members { get; set; } = [];
}
