using AkmCRM.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkmCRM.Persistence.EntityConfigurations;

public class PersonnelDocumentConfiguration : IEntityTypeConfiguration<PersonnelDocument>
{
    public void Configure(EntityTypeBuilder<PersonnelDocument> builder)
    {
        builder.ToTable("PersonnelDocuments");
        builder.Property(x => x.Title).HasMaxLength(100);
        builder.Property(x => x.FileName).HasMaxLength(100);
        builder.Property(x => x.OriginalName).HasMaxLength(200);
        builder.Property(x => x.Explanation).HasMaxLength(500);
        builder.Property(x => x.ExpirationDate).IsDate();
        builder.HasIndex(x => new { x.UserId, x.DocumentType }).HasFilter("[DeletedDate] IS NULL");
        builder.HasIndex(x => x.ExpirationDate).HasFilter("[DeletedDate] IS NULL AND [ExpirationDate] IS NOT NULL");
        builder.HasOne(x => x.User).WithMany(x => x.PersonnelDocuments).HasForeignKey(x => x.UserId);
        builder.HasOne(x => x.CreateUser).WithMany().HasForeignKey(x => x.CreateUserId);
        builder.HasOne(x => x.UpdateUser).WithMany().HasForeignKey(x => x.UpdateUserId);
    }
}
