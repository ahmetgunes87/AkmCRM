using System.Security.Claims;
using AkmCRM.Application.Common;
using AkmCRM.Application.Features.Permissions;
using AkmCRM.Domain;
using AkmCRM.Domain.Constants;
using AkmCRM.Domain.Entities;
using Microsoft.AspNetCore.Authentication;
using NArchitecture.Core.Security.Extensions;

namespace AkmCRM.WebApi;

public class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    private ICollection<string> Claims => accessor.HttpContext?.User.GetRoleClaims() ?? [];

    public int Id => int.TryParse(accessor.HttpContext?.User.GetIdClaim(), out int id) ? id : 0;

    public bool IsAdmin => Claims.Contains(RoleNames.Admin);

    public bool Has(string operationClaim) => Claims.Any(x => x == RoleNames.Admin || x == operationClaim);
}

public class AuditLogger(ILogRepository logs, ICurrentUser currentUser) : IAuditLogger
{
    public Task AddAsync(string text, int? userId = null, CancellationToken cancellationToken = default) =>
        logs.AddAsync(new Log { UserId = userId ?? currentUser.Id, Text = text, Date = Clock.Now }, cancellationToken);
}

/// <summary>
/// Kullanıcının güncel yetkilerini her istekte rol claim'i olarak ekler; nArchitecture AuthorizationBehavior bunları okur.
/// Pasif hesap anında oturumsuz sayılır.
/// </summary>
public class PermissionClaimsTransformation(PermissionService permissions) : IClaimsTransformation
{
    private const string Marker = "akm.permissions";

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true || principal.HasClaim(x => x.Type == Marker))
            return principal;
        EffectivePermissions effective = int.TryParse(principal.GetIdClaim(), out int id)
            ? await permissions.GetAsync(id)
            : new EffectivePermissions(false, false, new HashSet<string>());
        if (!effective.IsActive)
            return new ClaimsPrincipal(new ClaimsIdentity());

        ClaimsIdentity identity = new([new Claim(Marker, "1"), .. effective.Claims.Select(x => new Claim(ClaimTypes.Role, x))]);
        if (effective.IsAdmin)
            identity.AddClaim(new Claim(ClaimTypes.Role, RoleNames.Admin));
        ClaimsPrincipal result = principal.Clone();
        result.AddIdentity(identity);
        return result;
    }
}
