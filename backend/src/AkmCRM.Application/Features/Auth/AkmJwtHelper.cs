using System.Security.Claims;
using NArchitecture.Core.Security.Entities;
using NArchitecture.Core.Security.Extensions;
using NArchitecture.Core.Security.JWT;

namespace AkmCRM.Application.Features.Auth;

/// <summary>
/// nArchitecture JwtHelper'a ad soyad ve oturum kimliği ekler. Yetkiler jetona yazılmaz; her istekte sunucuda yüklenir
/// (PermissionClaimsTransformation), böylece yetki değişikliği jetonun süresini beklemez.
/// </summary>
public class AkmJwtHelper(TokenOptions options) : JwtHelper<int, int, Guid>(options)
{
    // Kapsamlı (scoped) servis: aynı istekte eşzamanlı jeton üretilmez.
    private Guid? _sessionId;

    public AccessToken CreateToken(Domain.Entities.User user, Guid sessionId)
    {
        _sessionId = sessionId;
        try
        {
            return CreateToken(user, []);
        }
        finally
        {
            _sessionId = null;
        }
    }

    protected override IEnumerable<Claim> SetClaims(User<int> user, IList<OperationClaim<int>> operationClaims)
    {
        List<Claim> claims = [.. base.SetClaims(user, operationClaims)];
        claims.AddName(((Domain.Entities.User)user).FullName);
        if (_sessionId is { } sessionId)
            claims.Add(new Claim(SessionRevocations.ClaimType, sessionId.ToString()));
        return claims;
    }
}
