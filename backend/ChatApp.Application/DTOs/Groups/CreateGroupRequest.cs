namespace ChatApp.Application.DTOs.Groups;

public class CreateGroupRequest
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<Guid> MemberIds { get; set; } = [];
}
