using ChatApp.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ChatApp.Infrastructure.Persistence.Configurations;

public class MessageReadReceiptConfiguration : IEntityTypeConfiguration<MessageReadReceipt>
{
    public void Configure(EntityTypeBuilder<MessageReadReceipt> builder)
    {
        builder.HasKey(mrr => new { mrr.MessageId, mrr.UserId });

        builder.HasOne(mrr => mrr.Message)
            .WithMany(m => m.ReadReceipts)
            .HasForeignKey(mrr => mrr.MessageId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(mrr => mrr.User)
            .WithMany()
            .HasForeignKey(mrr => mrr.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(mrr => new { mrr.MessageId, mrr.UserId }).IsUnique();
    }
}
