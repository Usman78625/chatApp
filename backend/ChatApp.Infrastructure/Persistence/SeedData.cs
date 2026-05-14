using ChatApp.Domain.Entities;
using ChatApp.Domain.Enums;
using ChatApp.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Infrastructure.Persistence;

public static class SeedData
{
    public static async Task SeedAsync(AppDbContext context)
    {
        if (await context.Users.AnyAsync())
            return;

        var passwordService = new PasswordService();

        var alice = new User
        {
            Id = Guid.NewGuid(),
            Username = "alice",
            Email = "alice@chatapp.com",
            PasswordHash = passwordService.HashPassword("Password123!"),
            AvatarColor = "#6366f1",
            IsOnline = false,
            CreatedAt = DateTime.UtcNow
        };

        var bob = new User
        {
            Id = Guid.NewGuid(),
            Username = "bob",
            Email = "bob@chatapp.com",
            PasswordHash = passwordService.HashPassword("Password123!"),
            AvatarColor = "#f59e0b",
            IsOnline = false,
            CreatedAt = DateTime.UtcNow
        };

        var carol = new User
        {
            Id = Guid.NewGuid(),
            Username = "carol",
            Email = "carol@chatapp.com",
            PasswordHash = passwordService.HashPassword("Password123!"),
            AvatarColor = "#10b981",
            IsOnline = false,
            CreatedAt = DateTime.UtcNow
        };

        context.Users.AddRange(alice, bob, carol);

        var devTeamGroup = new Group
        {
            Id = Guid.NewGuid(),
            Name = "Dev Team",
            Description = "Welcome to Dev Team! 🚀",
            CreatedBy = alice.Id,
            CreatedAt = DateTime.UtcNow
        };

        context.Groups.Add(devTeamGroup);

        var members = new[]
        {
            new GroupMember { GroupId = devTeamGroup.Id, UserId = alice.Id, Role = GroupRole.Admin, JoinedAt = DateTime.UtcNow },
            new GroupMember { GroupId = devTeamGroup.Id, UserId = bob.Id, Role = GroupRole.Member, JoinedAt = DateTime.UtcNow },
            new GroupMember { GroupId = devTeamGroup.Id, UserId = carol.Id, Role = GroupRole.Member, JoinedAt = DateTime.UtcNow }
        };

        context.GroupMembers.AddRange(members);

        var seedMessages = new[]
        {
            new Message
            {
                Id = Guid.NewGuid(),
                SenderId = alice.Id,
                GroupId = devTeamGroup.Id,
                Content = "Welcome to the Dev Team chat! 👋",
                Type = MessageType.Text,
                CreatedAt = DateTime.UtcNow.AddHours(-2)
            },
            new Message
            {
                Id = Guid.NewGuid(),
                SenderId = bob.Id,
                GroupId = devTeamGroup.Id,
                Content = "Thanks for creating this, Alice!",
                Type = MessageType.Text,
                CreatedAt = DateTime.UtcNow.AddHours(-1).AddMinutes(-30)
            },
            new Message
            {
                Id = Guid.NewGuid(),
                SenderId = carol.Id,
                GroupId = devTeamGroup.Id,
                Content = "Excited to collaborate with you all!",
                Type = MessageType.Text,
                CreatedAt = DateTime.UtcNow.AddHours(-1)
            }
        };

        context.Messages.AddRange(seedMessages);

        await context.SaveChangesAsync();
    }
}
