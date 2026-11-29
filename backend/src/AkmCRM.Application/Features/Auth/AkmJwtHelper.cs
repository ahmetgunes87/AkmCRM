using System.Security.Claims;
using NArchitecture.Core.Security.Entities;
using NArchitecture.Core.Security.Extensions;
using NArchitecture.Core.Security.JWT;

namespace AkmCRM.Application.Features.Auth;

/// <summary>
/// nArchitecture JwtHelper'a ad soyad ekler. Yetkiler jetona yazılmaz; her istekte sunucuda yüklenir
/// (PermissionClaimsTransformation), böylece yetki değişikliği jetonun süresini beklemez.
/// </summary>
public class AkmJwtHelper(TokenOptions options) : JwtHelper<int, int, Guid>(options)
{
    protected override IEnumerable<Claim> SetClaims(User<int> user, IList<OperationClaim<int>> operationClaims)
    {
        List<Claim> claims = [.. base.SetClaims(user, operationClaims)];
        claims.AddName(((Domain.Entities.User)user).FullName);
        return claims;
    }
}
