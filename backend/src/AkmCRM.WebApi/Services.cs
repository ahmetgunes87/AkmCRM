using System.Net;
using System.Security.Claims;
using AkmCRM.Application.Common;
using AkmCRM.Application.Features.Auth;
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

    public Guid? SessionId => Guid.TryParse(accessor.HttpContext?.User.FindFirst(SessionRevocations.ClaimType)?.Value, out Guid id) ? id : null;

    public bool Has(string operationClaim) => Claims.Any(x => x == RoleNames.Admin || x == operationClaim);
}

public class AuditLogger(ILogRepository logs, ICurrentUser currentUser, IHttpContextAccessor accessor) : IAuditLogger
{
    public Task AddAsync(string operation, string module, string text, int? userId = null, CancellationToken cancellationToken = default) =>
        logs.AddAsync(Create(operation, module, text, userId ?? currentUser.Id), cancellationToken);

    // İstemci bağlantıyı kesse de deneme kaydedilir.
    public Task AddFailedLoginAsync(string text, int? userId) =>
        logs.AddAsync(Create(LogOperations.FailedLogin, LogModules.Session, text, userId), CancellationToken.None);

    private Log Create(string operation, string module, string text, int? userId)
    {
        IPAddress? ip = accessor.HttpContext?.Connection.RemoteIpAddress;
        return new Log
        {
            UserId = userId,
            Ip = (ip is { IsIPv4MappedToIPv6: true } ? ip.MapToIPv4() : ip)?.ToString() ?? string.Empty,
            Operation = operation,
            Module = module,
            Text = text,
            Date = Clock.Now,
        };
    }
}

/// <summary>
/// Kullanıcının güncel yetkilerini her istekte rol claim'i olarak ekler; nArchitecture AuthorizationBehavior bunları okur.
/// Pasif hesap ve kapatılmış oturum anında oturumsuz sayılır.
/// </summary>
public class PermissionClaimsTransformation(PermissionService permissions, SessionRevocations revocations) : IClaimsTransformation
{
    private const string Marker = "akm.permissions";
    public const string PasswordChangeRequired = "akm.password-change-required";

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        if (principal.Identity?.IsAuthenticated != true || principal.HasClaim(x => x.Type == Marker))
            return principal;
        if (Guid.TryParse(principal.FindFirst(SessionRevocations.ClaimType)?.Value, out Guid sessionId) && revocations.IsRevoked(sessionId))
            return new ClaimsPrincipal(new ClaimsIdentity());
        EffectivePermissions effective = int.TryParse(principal.GetIdClaim(), out int id)
            ? await permissions.GetAsync(id)
            : new EffectivePermissions(false, false, new HashSet<string>());
        if (!effective.IsActive)
            return new ClaimsPrincipal(new ClaimsIdentity());

        // Parola değiştirilene kadar hiçbir yetki verilmez (Program.cs ayrıca diğer istekleri reddeder).
        ClaimsIdentity identity = effective.MustChangePassword
            ? new([new Claim(Marker, "1"), new Claim(PasswordChangeRequired, "1")])
            : new([new Claim(Marker, "1"), .. effective.Claims.Select(x => new Claim(ClaimTypes.Role, x))]);
        if (effective.IsAdmin && !effective.MustChangePassword)
            identity.AddClaim(new Claim(ClaimTypes.Role, RoleNames.Admin));
        ClaimsPrincipal result = principal.Clone();
        result.AddIdentity(identity);
        return result;
    }
}
