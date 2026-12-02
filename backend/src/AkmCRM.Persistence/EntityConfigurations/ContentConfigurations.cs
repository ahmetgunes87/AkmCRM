using AkmCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkmCRM.Persistence.EntityConfigurations;

public class AnnouncementConfiguration : IEntityTypeConfiguration<Announcement>
{
    public void Configure(EntityTypeBuilder<Announcement> builder)
    {
        builder.ToTable("Announcements");
        builder.Property(x => x.Title).HasMaxLength(150);
        builder.Property(x => x.Image).HasMaxLength(250);
        builder.Property(x => x.Date).IsDate();
        builder.HasOne(x => x.CreateUser).WithMany().HasForeignKey(x => x.CreateUserId);
        builder.HasOne(x => x.UpdateUser).WithMany().HasForeignKey(x => x.UpdateUserId);
    }
}

public class CollectionDataConfiguration : IEntityTypeConfiguration<CollectionData>
{
    public void Configure(EntityTypeBuilder<CollectionData> builder)
    {
        builder.ToTable("CollectionDatas");
        builder.Property(x => x.Image).HasMaxLength(250);
        builder.HasIndex(x => new { x.DataType, x.Year, x.Month }).IsUnique().HasFilter("[DeletedDate] IS NULL");
        builder.HasOne(x => x.CreateUser).WithMany().HasForeignKey(x => x.CreateUserId);
    }
}

public class EmployeeOfTheMonthConfiguration : IEntityTypeConfiguration<EmployeeOfTheMonth>
{
    public void Configure(EntityTypeBuilder<EmployeeOfTheMonth> builder)
    {
        builder.ToTable("EmployeeOfTheMonths");
        builder.Property(x => x.Image).HasMaxLength(250);
        builder.HasIndex(x => new { x.Year, x.Month });
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
        builder.HasOne(x => x.CreateUser).WithMany().HasForeignKey(x => x.CreateUserId);
    }
}

public class LogConfiguration : IEntityTypeConfiguration<Log>
{
    public void Configure(EntityTypeBuilder<Log> builder)
    {
        builder.ToTable("Logs");
        builder.Property(x => x.Ip).HasMaxLength(64);
        builder.Property(x => x.Operation).HasMaxLength(20);
        builder.Property(x => x.Module).HasMaxLength(50);
        builder.HasIndex(x => x.Date);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
    }
}
