using AkmCRM.Domain.Entities;
using AkmCRM.Persistence.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkmCRM.Persistence.EntityConfigurations;

public class OtpAuthenticatorConfiguration : IEntityTypeConfiguration<OtpAuthenticator>
{
    public void Configure(EntityTypeBuilder<OtpAuthenticator> builder)
    {
        builder.ToTable("OtpAuthenticators");
        builder.Property(x => x.SecretKey).HasMaxLength(128).HasConversion(FieldEncryption.Bytes);
        builder.HasIndex(x => x.UserId).IsUnique();
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
    }
}

public class LogArchiveConfiguration : IEntityTypeConfiguration<LogArchive>
{
    public void Configure(EntityTypeBuilder<LogArchive> builder)
    {
        builder.ToTable("LogArchives");
        builder.Property(x => x.Ip).HasMaxLength(64);
        builder.Property(x => x.Operation).HasMaxLength(20);
        builder.Property(x => x.Module).HasMaxLength(50);
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.HasIndex(x => x.Date);
    }
}
