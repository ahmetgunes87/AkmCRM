using AkmCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkmCRM.Persistence.EntityConfigurations;

public class AdvanceConfiguration : IEntityTypeConfiguration<Advance>
{
    public void Configure(EntityTypeBuilder<Advance> builder)
    {
        builder.ToTable("Advances");
        // Sahibi düzenlerken onaylanması gibi eşzamanlı değişiklikler birbirini ezmesin.
        builder.Property(x => x.UpdatedDate).IsConcurrencyToken();
        builder.Property(x => x.Status).IsConcurrencyToken();
        builder.Property(x => x.RequestDate).IsDate();
        builder.Property(x => x.Explanation).HasMaxLength(100);
        builder.HasIndex(x => x.RequestDate);
        builder.HasOne(x => x.RequestUser).WithMany().HasForeignKey(x => x.RequestUserId);
        builder.HasOne(x => x.ResponseUser).WithMany().HasForeignKey(x => x.ResponseUserId);
    }
}

public class AdvanceSettingConfiguration : IEntityTypeConfiguration<AdvanceSetting>
{
    public void Configure(EntityTypeBuilder<AdvanceSetting> builder)
    {
        builder.ToTable("AdvanceSettings");
        builder.Property(x => x.Id).ValueGeneratedNever();
        builder.Property(x => x.UpdatedDate).IsConcurrencyToken();
        builder.HasOne(x => x.UpdateUser).WithMany().HasForeignKey(x => x.UpdateUserId);
        builder.HasData(new AdvanceSetting { Id = AdvanceSetting.SingletonId, LastRequestDay = 15, MaxSalaryPercent = 30, CreatedDate = Seed.Date });
    }
}

public class CostConfiguration : IEntityTypeConfiguration<Cost>
{
    public void Configure(EntityTypeBuilder<Cost> builder)
    {
        builder.ToTable("Costs");
        // Sahibi düzenlerken onaylanması gibi eşzamanlı değişiklikler birbirini ezmesin.
        builder.Property(x => x.UpdatedDate).IsConcurrencyToken();
        builder.Property(x => x.Status).IsConcurrencyToken();
        builder.Property(x => x.RequestDate).IsDate();
        builder.Property(x => x.Image).HasMaxLength(250);
        builder.Property(x => x.InvoiceNumber).HasMaxLength(30);
        builder.Property(x => x.Explanation).HasMaxLength(250);
        builder.HasIndex(x => x.RequestDate);
        builder.HasOne(x => x.RequestUser).WithMany().HasForeignKey(x => x.RequestUserId);
        builder.HasOne(x => x.ResponseUser).WithMany().HasForeignKey(x => x.ResponseUserId);
    }
}

public class DemandConfiguration : IEntityTypeConfiguration<Demand>
{
    public void Configure(EntityTypeBuilder<Demand> builder)
    {
        builder.ToTable("Demands");
        // Sahibi düzenlerken onaylanması gibi eşzamanlı değişiklikler birbirini ezmesin.
        builder.Property(x => x.UpdatedDate).IsConcurrencyToken();
        builder.Property(x => x.Status).IsConcurrencyToken();
        builder.Property(x => x.RequestDate).IsDate();
        builder.Property(x => x.Explanation).HasMaxLength(250);
        builder.HasIndex(x => x.RequestDate);
        builder.HasOne(x => x.Product).WithMany().HasForeignKey(x => x.ProductId);
        builder.HasOne(x => x.RequestUser).WithMany().HasForeignKey(x => x.RequestUserId);
        builder.HasOne(x => x.ResponseUser).WithMany().HasForeignKey(x => x.ResponseUserId);
    }
}

public class PermitConfiguration : IEntityTypeConfiguration<Permit>
{
    public void Configure(EntityTypeBuilder<Permit> builder)
    {
        builder.ToTable("Permits");
        // Sahibi düzenlerken onaylanması gibi eşzamanlı değişiklikler birbirini ezmesin.
        builder.Property(x => x.UpdatedDate).IsConcurrencyToken();
        builder.Property(x => x.Status).IsConcurrencyToken();
        builder.Property(x => x.Image).HasMaxLength(250);
        builder.HasIndex(x => x.RequestDate);
        builder.HasIndex(x => x.EndDate);
        builder.HasOne(x => x.RequestUser).WithMany().HasForeignKey(x => x.RequestUserId);
        builder.HasOne(x => x.ResponseUser).WithMany().HasForeignKey(x => x.ResponseUserId);
    }
}

public class ProductConfiguration : IEntityTypeConfiguration<Product>
{
    public void Configure(EntityTypeBuilder<Product> builder)
    {
        builder.ToTable("Products");
        builder.Property(x => x.ProductName).HasMaxLength(100);
    }
}
