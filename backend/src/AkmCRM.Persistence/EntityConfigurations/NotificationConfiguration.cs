using AkmCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkmCRM.Persistence.EntityConfigurations;

public class NotificationConfiguration : IEntityTypeConfiguration<Notification>
{
    public void Configure(EntityTypeBuilder<Notification> builder)
    {
        builder.ToTable("Notifications");
        builder.Property(x => x.Title).HasMaxLength(100);
        builder.Property(x => x.Message).HasMaxLength(500);
        builder.Property(x => x.Path).HasMaxLength(100);
        builder.HasIndex(x => new { x.UserId, x.ReadDate });
        builder.HasIndex(x => new { x.Type, x.RelatedId });
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
    }
}
