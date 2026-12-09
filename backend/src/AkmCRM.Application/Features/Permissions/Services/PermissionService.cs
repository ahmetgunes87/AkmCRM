using Microsoft.Extensions.Caching.Memory;

namespace AkmCRM.Application.Features.Permissions;

/// <summary>
/// Geçerli yetki = rol şablonları + kullanıcıya eklenenler - kullanıcıdan kaldırılanlar.
/// Kısa süre önbelleklenir; yetki değişince önbellek temizlendiği için değişiklik hemen etkili olur.
/// </summary>
public class PermissionService(IUserRepository users, IMemoryCache cache)
{
    private static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(1);
    private static int _version;

    public async Task<EffectivePermissions> GetAsync(int userId, CancellationToken cancellationToken = default)
    {
        string key = $"permissions.{Volatile.Read(ref _version)}.{userId}";
        if (cache.TryGetValue(key, out EffectivePermissions? cached))
            return cached!;

        var data = await users
            .Query()
            .AsNoTracking()
            .Where(x => x.Id == userId)
            .Select(x => new
            {
                x.IsActive,
                x.MustChangePassword,
                Roles = x.UserRoles.Select(r => r.Role.Name).ToList(),
                Template = x.UserRoles.SelectMany(r => r.Role.RoleOperationClaims.Select(c => c.OperationClaim.Name)).ToList(),
                Overrides = x.UserOperationClaims.Select(c => new { c.OperationClaim.Name, c.IsGranted }).ToList(),
            })
            .AsSplitQuery()
            .FirstOrDefaultAsync(cancellationToken);

        EffectivePermissions result = data is null
            ? new EffectivePermissions(false, false, new HashSet<string>())
            : new EffectivePermissions(
                data.IsActive,
                data.Roles.Contains(RoleNames.Admin),
                Combine(data.Template, data.Overrides.Select(x => (x.Name, x.IsGranted))),
                data.MustChangePassword
            );
        cache.Set(key, result, Lifetime);
        return result;
    }

    public static HashSet<string> Combine(IEnumerable<string> template, IEnumerable<(string Claim, bool IsGranted)> overrides)
    {
        HashSet<string> result = [.. template];
        foreach ((string claim, bool granted) in overrides)
            if (granted)
                result.Add(claim);
            else
                result.Remove(claim);
        return result;
    }

    /// <summary>İstenen yetkilerin şablondan farkı.</summary>
    public static List<(string Claim, bool IsGranted)> Diff(IReadOnlySet<string> template, IReadOnlySet<string> desired) =>
        [
            .. desired.Where(x => !template.Contains(x)).Select(x => (x, true)),
            .. template.Where(x => !desired.Contains(x)).Select(x => (x, false)),
        ];

    public void Invalidate() => Interlocked.Increment(ref _version);
}
