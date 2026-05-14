namespace ChatApp.Domain.Entities;

public class Group
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public Guid CreatedBy { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<GroupMember> Members { get; set; } = [];
    public ICollection<Message> Messages { get; set; } = [];
}
