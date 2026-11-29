using AkmCRM.Domain.Entities;
using AkmCRM.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AkmCRM.Persistence.Security;

/// <summary>Düz metin kalmış hassas alanları şifreler. Tekrar çalıştırılabilir.</summary>
public static class DataEncryptor
{
    public static async Task<int> RunAsync(AkmCrmDbContext context)
    {
        List<int> plain = await context.Database
            .SqlQueryRaw<int>("SELECT UserId AS Value FROM UserDetails WHERE IdentityNumber NOT LIKE 'enc1:%' OR Iban NOT LIKE 'enc1:%' OR Salary NOT LIKE 'enc1:%'")
            .ToListAsync();
        List<UserDetail> details = await context.UserDetails.IgnoreQueryFilters().Where(x => plain.Contains(x.Id)).ToListAsync();
        foreach (UserDetail detail in details)
            foreach (string property in (string[])[nameof(UserDetail.IdentityNumber), nameof(UserDetail.Iban), nameof(UserDetail.Salary)])
                context.Entry(detail).Property(property).IsModified = true;
        await context.SaveChangesAsync();
        return details.Count;
    }
}
