using System.Security.Cryptography;
using System.Text;
using AkmCRM.Application.Features.Permissions;
using NArchitecture.Core.Security.Entities;
using NArchitecture.Core.Security.JWT;
using User = AkmCRM.Domain.Entities.User;

namespace AkmCRM.Application.Features.Auth;

public record AuthUserDto(int Id, string FullName, string Email, string? ProfilePhoto, bool IsAdmin, bool OtpEnabled, IList<string> Roles, IList<string> Permissions);

public record AuthResult(AccessToken AccessToken, AuthUserDto User, string RefreshToken, DateTime RefreshTokenExpiration, bool IsPersistent);

public class AuthTokenService(
    IUserRoleRepository userRoleRepository,
    IRefreshTokenRepository refreshTokenRepository,
    PermissionService permissionService,
    AkmJwtHelper jwtHelper,
    IHttpContextAccessor httpContextAccessor
)
{
    private static readonly TimeSpan RememberedSession = TimeSpan.FromDays(30);
    private static readonly TimeSpan BrowserSession = TimeSpan.FromHours(12);

    public string IpAddress => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "?";

    public static string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public async Task<AuthUserDto> CreateUserDtoAsync(User user, CancellationToken cancellationToken)
    {
        EffectivePermissions permissions = await permissionService.GetAsync(user.Id, cancellationToken);
        List<string> roles = await userRoleRepository.Query().Where(x => x.UserId == user.Id).Select(x => x.Role.Name).ToListAsync(cancellationToken);
        return new AuthUserDto(user.Id, user.FullName, user.Email, user.ProfilePhoto, permissions.IsAdmin, OtpService.IsEnabled(user), roles, permissions.Claims.Order().ToList());
    }

    /// <param name="persistent">"Beni hatırla" seçildi mi?</param>
    public async Task<AuthResult> CreateAsync(User user, bool persistent, CancellationToken cancellationToken)
    {
        AuthUserDto dto = await CreateUserDtoAsync(user, cancellationToken);
        if (!dto.IsAdmin && dto.Permissions.Count == 0)
            throw new BusinessException("Hesabınıza henüz yetki tanımlanmamış! Sistem yöneticinizle iletişime geçin.");

        AccessToken accessToken = jwtHelper.CreateToken(user, []);
        RefreshToken<Guid, int> refresh = jwtHelper.CreateRefreshToken(user, IpAddress);
        refresh.ExpirationDate = DateTime.UtcNow + (persistent ? RememberedSession : BrowserSession);
        await refreshTokenRepository.AddAsync(
            new RefreshToken
            {
                Id = Guid.NewGuid(),
                UserId = user.Id,
                Token = HashToken(refresh.Token),
                ExpirationDate = refresh.ExpirationDate,
                CreatedByIp = refresh.CreatedByIp,
                IsPersistent = persistent,
            },
            cancellationToken
        );
        return new AuthResult(accessToken, dto, refresh.Token, refresh.ExpirationDate, persistent);
    }

    public Task RevokeAllAsync(int userId, string reason, CancellationToken cancellationToken) =>
        refreshTokenRepository
            .Query()
            .Where(x => x.UserId == userId && x.RevokedDate == null)
            .ExecuteUpdateAsync(
                s => s.SetProperty(x => x.RevokedDate, DateTime.UtcNow)
                    .SetProperty(x => x.RevokedByIp, IpAddress)
                    .SetProperty(x => x.ReasonRevoked, reason),
                cancellationToken
            );
}
