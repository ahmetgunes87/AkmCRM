using AkmCRM.Application.Features.Permissions;
using AkmCRM.Domain.Entities;
using AkmCRM.Persistence.Security;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkmCRM.Persistence.EntityConfigurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");
        builder.Property(x => x.Email).HasMaxLength(50);
        builder.Property(x => x.PasswordHash).HasMaxLength(64);
        builder.Property(x => x.PasswordSalt).HasMaxLength(128);
        builder.Property(x => x.FullName).HasMaxLength(50);
        builder.Property(x => x.ProfilePhoto).HasMaxLength(250);
        builder.HasIndex(x => x.Email).IsUnique().HasFilter("[DeletedDate] IS NULL");
        builder.HasUser(nameof(User.CreateUserId));
        builder.HasUser(nameof(User.UpdateUserId));
    }
}

public class UserDetailConfiguration : IEntityTypeConfiguration<UserDetail>
{
    public void Configure(EntityTypeBuilder<UserDetail> builder)
    {
        builder.ToTable("UserDetails");
        builder.Property(x => x.Id).HasColumnName("UserId").ValueGeneratedNever();
        builder.Property(x => x.IdentityNumber).HasMaxLength(200).HasConversion(FieldEncryption.Text);
        builder.Property(x => x.School).HasMaxLength(100);
        builder.Property(x => x.Job).HasMaxLength(100);
        builder.Property(x => x.Position).HasMaxLength(100);
        builder.Property(x => x.Phone).HasMaxLength(20);
        builder.Property(x => x.Iban).HasMaxLength(200).HasConversion(FieldEncryption.Text);
        builder.Property(x => x.Salary).HasColumnType("nvarchar(200)").HasConversion(FieldEncryption.Money);
        builder.Property(x => x.DateOfBirth).IsDate();
        builder.Property(x => x.StartDateOfWork).IsDate();
        builder.Property(x => x.EndDateOfWork).IsDate();
        builder.HasOne(x => x.User).WithOne(x => x.UserDetail).HasForeignKey<UserDetail>(x => x.Id);
        builder.HasUser(nameof(UserDetail.UpdateUserId));
    }
}

public class OperationClaimConfiguration : IEntityTypeConfiguration<OperationClaim>
{
    public void Configure(EntityTypeBuilder<OperationClaim> builder)
    {
        builder.ToTable("OperationClaims");
        builder.Property(x => x.Name).HasMaxLength(100);
        builder.HasIndex(x => x.Name).IsUnique();
        builder.HasData(PermissionCatalog.Claims.Select((name, i) => new OperationClaim(i + 1, name) { CreatedDate = Seed.Date }));
    }
}

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.ToTable("Roles");
        builder.Property(x => x.Name).HasMaxLength(30);
        builder.Property(x => x.Description).HasMaxLength(300);
        builder.HasIndex(x => x.Name).IsUnique().HasFilter("[DeletedDate] IS NULL");
        builder.HasData(PermissionCatalog.RoleSeed.Select((name, i) =>
            new Role { Id = i + 1, Name = name, Description = PermissionCatalog.DefaultDescription(name), CreatedDate = Seed.Date }));
    }
}

public class RoleOperationClaimConfiguration : IEntityTypeConfiguration<RoleOperationClaim>
{
    public void Configure(EntityTypeBuilder<RoleOperationClaim> builder)
    {
        builder.ToTable("RoleOperationClaims");
        builder.HasIndex(x => new { x.RoleId, x.OperationClaimId }).IsUnique();
        builder.HasOne(x => x.Role).WithMany(x => x.RoleOperationClaims).HasForeignKey(x => x.RoleId);
        builder.HasOne(x => x.OperationClaim).WithMany().HasForeignKey(x => x.OperationClaimId);

        List<string> claims = [.. PermissionCatalog.Claims];
        int id = 0;
        builder.HasData(
            PermissionCatalog.RoleSeed
                .SelectMany((role, i) => PermissionCatalog.DefaultClaims(role).Select(claim => (RoleId: i + 1, ClaimId: claims.IndexOf(claim) + 1)))
                .Select(x => new RoleOperationClaim { Id = ++id, RoleId = x.RoleId, OperationClaimId = x.ClaimId, CreatedDate = Seed.Date })
                .ToList()
        );
    }
}

public class UserRoleConfiguration : IEntityTypeConfiguration<UserRole>
{
    public void Configure(EntityTypeBuilder<UserRole> builder)
    {
        builder.ToTable("UserRoles");
        builder.HasIndex(x => new { x.UserId, x.RoleId }).IsUnique();
        builder.HasOne(x => x.Role).WithMany(x => x.UserRoles).HasForeignKey(x => x.RoleId);
        builder.HasOne(x => x.User).WithMany(x => x.UserRoles).HasForeignKey(x => x.UserId);
    }
}

public class UserOperationClaimConfiguration : IEntityTypeConfiguration<UserOperationClaim>
{
    public void Configure(EntityTypeBuilder<UserOperationClaim> builder)
    {
        builder.ToTable("UserOperationClaims");
        builder.HasIndex(x => new { x.UserId, x.OperationClaimId }).IsUnique();
        builder.HasOne(x => x.User).WithMany(x => x.UserOperationClaims).HasForeignKey(x => x.UserId);
        builder.HasOne(x => x.OperationClaim).WithMany().HasForeignKey(x => x.OperationClaimId);
    }
}

public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
{
    public void Configure(EntityTypeBuilder<RefreshToken> builder)
    {
        builder.ToTable("RefreshTokens");
        builder.Property(x => x.Token).HasMaxLength(64);
        builder.Property(x => x.CreatedByIp).HasMaxLength(64);
        builder.Property(x => x.RevokedByIp).HasMaxLength(64);
        builder.Property(x => x.ReplacedByToken).HasMaxLength(64);
        builder.Property(x => x.ReasonRevoked).HasMaxLength(100);
        builder.HasIndex(x => x.Token).IsUnique();
        builder.HasUser(nameof(RefreshToken.UserId));
        // Bu alan eklenmeden önce açılmış oturumlar kalıcıydı.
        builder.Property(x => x.IsPersistent).HasDefaultValue(true).HasSentinel(true);
        // Bu alan eklenmeden önce açılmış her oturum ayrı sayılır.
        builder.Property(x => x.SessionId).HasDefaultValueSql("NEWID()");
        builder.Property(x => x.UserAgent).HasMaxLength(300);
        builder.HasIndex(x => x.SessionId);
    }
}

public class PasswordResetTokenConfiguration : IEntityTypeConfiguration<PasswordResetToken>
{
    public void Configure(EntityTypeBuilder<PasswordResetToken> builder)
    {
        builder.ToTable("PasswordResetTokens");
        builder.Property(x => x.Token).HasMaxLength(64);
        builder.Property(x => x.CreatedByIp).HasMaxLength(64);
        builder.HasIndex(x => x.Token).IsUnique();
        builder.HasOne(x => x.User).WithMany().HasForeignKey(x => x.UserId);
    }
}

internal static class Seed
{
    public static readonly DateTime Date = new(2026, 11, 30);
}
