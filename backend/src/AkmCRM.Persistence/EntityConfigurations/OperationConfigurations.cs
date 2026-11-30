using AkmCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkmCRM.Persistence.EntityConfigurations;

public class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("Cities");
        builder.Property(x => x.CityName).HasMaxLength(30);
    }
}

public class TownConfiguration : IEntityTypeConfiguration<Town>
{
    public void Configure(EntityTypeBuilder<Town> builder)
    {
        builder.ToTable("Towns");
        builder.Property(x => x.TownName).HasMaxLength(50);
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId);
    }
}

public class DistrictConfiguration : IEntityTypeConfiguration<District>
{
    public void Configure(EntityTypeBuilder<District> builder)
    {
        builder.ToTable("Districts");
        builder.Property(x => x.DistrictName).HasMaxLength(100);
        builder.HasOne(x => x.Town).WithMany().HasForeignKey(x => x.TownId);
    }
}

public class MunicipalityConfiguration : IEntityTypeConfiguration<Municipality>
{
    public void Configure(EntityTypeBuilder<Municipality> builder)
    {
        builder.ToTable("Municipality");
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.HasIndex(x => x.TownId).IsUnique().HasFilter("[DeletedDate] IS NULL");
        builder.HasOne(x => x.Town).WithMany().HasForeignKey(x => x.TownId);
    }
}

public class ScanDataConfiguration : IEntityTypeConfiguration<ScanData>
{
    public void Configure(EntityTypeBuilder<ScanData> builder)
    {
        builder.ToTable("ScanDatas");
        builder.Property(x => x.Street).HasMaxLength(150);
        builder.Property(x => x.BuildingNumber).HasMaxLength(20);
        builder.Property(x => x.BuildingName).HasMaxLength(100);
        builder.Property(x => x.MaintenanceFirm).HasMaxLength(100);
        builder.Property(x => x.ManagerFullName).HasMaxLength(50);
        builder.Property(x => x.TagDate).IsDate();
        builder.HasIndex(x => x.CreatedDate);
        builder.HasOne(x => x.City).WithMany().HasForeignKey(x => x.CityId);
        builder.HasOne(x => x.Town).WithMany().HasForeignKey(x => x.TownId);
        builder.HasOne(x => x.District).WithMany().HasForeignKey(x => x.DistrictId);
        builder.HasOne(x => x.CreateUser).WithMany().HasForeignKey(x => x.CreateUserId);
        builder.HasUser(nameof(ScanData.UpdateUserId));
    }
}

public class TicketConfiguration : IEntityTypeConfiguration<Ticket>
{
    public void Configure(EntityTypeBuilder<Ticket> builder)
    {
        builder.ToTable("Tickets");
        builder.Property(x => x.Subject).HasMaxLength(100);
        builder.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId);
        builder.HasOne(x => x.AppointedUser).WithMany().HasForeignKey(x => x.AppointedUserId);
        builder.HasOne(x => x.RequestUser).WithMany().HasForeignKey(x => x.RequestUserId);
    }
}

public class TicketMessageConfiguration : IEntityTypeConfiguration<TicketMessage>
{
    public void Configure(EntityTypeBuilder<TicketMessage> builder)
    {
        builder.ToTable("TicketMessages");
        builder.HasOne(x => x.Ticket).WithMany(x => x.TicketMessages).HasForeignKey(x => x.TicketId);
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
    }
}
