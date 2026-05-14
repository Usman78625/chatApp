using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ChatApp.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Group> Groups { get; }
    DbSet<GroupMember> GroupMembers { get; }
    DbSet<Message> Messages { get; }
    DbSet<MessageReadReceipt> MessageReadReceipts { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
