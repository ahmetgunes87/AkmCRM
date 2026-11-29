using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace AkmCRM.Persistence.EntityConfigurations;

internal static class ConfigurationExtensions
{
    public static PropertyBuilder<T> IsDate<T>(this PropertyBuilder<T> property) => property.HasColumnType("date");

    /// <summary>İlişkili kullanıcı; navigation gerekmeyen denetim alanları için.</summary>
    public static void HasUser<T>(this EntityTypeBuilder<T> builder, string foreignKey)
        where T : class => builder.HasOne(typeof(Domain.Entities.User)).WithMany().HasForeignKey(foreignKey);
}
