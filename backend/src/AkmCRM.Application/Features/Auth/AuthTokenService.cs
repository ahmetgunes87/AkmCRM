using System.Security.Cryptography;
using System.Text;
using AkmCRM.Application.Features.Permissions;
using NArchitecture.Core.Security.Entities;
using NArchitecture.Core.Security.JWT;
using User = AkmCRM.Domain.Entities.User;

namespace AkmCRM.Application.Features.Auth;

public record AuthUserDto(int Id, string FullName, string Email, string? ProfilePhoto, bool IsAdmin, bool OtpEnabled, IList<string> Roles, IList<string> Permissions, bool MustChangePassword);

public record AuthResult(AccessToken AccessToken, AuthUserDto User, string RefreshToken, DateTime RefreshTokenExpiration, bool IsPersistent);

public class AuthTokenService(
    IUserRoleRepository userRoleRepository,
    IRefreshTokenRepository refreshTokenRepository,
    PermissionService permissionService,
    AkmJwtHelper jwtHelper,
    SessionRevocations revocations,
    IHttpContextAccessor httpContextAccessor
)
{
    private static readonly TimeSpan RememberedSession = TimeSpan.FromDays(30);
    private static readonly TimeSpan BrowserSession = TimeSpan.FromHours(12);

    public string IpAddress => httpContextAccessor.HttpContext?.Connection.RemoteIpAddress?.ToString() ?? "?";

    private string? UserAgent => httpContextAccessor.HttpContext?.Request.Headers.UserAgent.ToString() is { Length: > 0 } ua ? ua[..Math.Min(ua.Length, 300)] : null;

    public static string HashToken(string token) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(token)));

    public async Task<AuthUserDto> CreateUserDtoAsync(User user, CancellationToken cancellationToken)
    {
        EffectivePermissions permissions = await permissionService.GetAsync(user.Id, cancellationToken);
        List<string> roles = await userRoleRepository.Query().Where(x => x.UserId == user.Id).Select(x => x.Role.Name).ToListAsync(cancellationToken);
        return new AuthUserDto(user.Id, user.FullName, user.Email, user.ProfilePhoto, permissions.IsAdmin, OtpService.IsEnabled(user), roles, permissions.Claims.Order().ToList(), user.MustChangePassword);
    }

    /// <param name="persistent">"Beni hatırla" seçildi mi?</param>
    /// <param name="previous">Yenilenen token: oturum kimliği ve açılış zamanı yeni kayda taşınır.</param>
    public async Task<AuthResult> CreateAsync(User user, bool persistent, CancellationToken cancellationToken, RefreshToken? previous = null)
    {
        AuthUserDto dto = await CreateUserDtoAsync(user, cancellationToken);
        if (!dto.IsAdmin && dto.Permissions.Count == 0)
            throw new BusinessException("Hesabınıza henüz yetki tanımlanmamış! Sistem yöneticinizle iletişime geçin.");

        Guid sessionId = previous?.SessionId ?? Guid.NewGuid();
        AccessToken accessToken = jwtHelper.CreateToken(user, sessionId);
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
                SessionId = sessionId,
                SessionStartedDate = previous is null ? Clock.Now : previous.SessionStartedDate ?? previous.CreatedDate,
                UserAgent = UserAgent ?? previous?.UserAgent,
            },
            cancellationToken
        );
        return new AuthResult(accessToken, dto, refresh.Token, refresh.ExpirationDate, persistent);
    }

    /// <summary>Kullanıcının tüm oturumlarını kapatır (parola değişikliği, pasif yapma vb.).</summary>
    public Task<int> RevokeAllAsync(int userId, string reason, CancellationToken cancellationToken) =>
        RevokeAsync(refreshTokenRepository.Query().Where(x => x.UserId == userId), reason, cancellationToken);

    /// <summary>Belirli oturumları kapatır; kapatılan oturum sayısını döner.</summary>
    public Task<int> RevokeSessionsAsync(int userId, IReadOnlyCollection<Guid> sessionIds, string reason, CancellationToken cancellationToken) =>
        RevokeAsync(refreshTokenRepository.Query().Where(x => x.UserId == userId && sessionIds.Contains(x.SessionId)), reason, cancellationToken);

    /// <summary>Çıkış yapılan veya kapatılan oturumun erişim jetonu da hemen geçersiz olur.</summary>
    public void MarkRevoked(Guid sessionId) => revocations.Revoke([sessionId]);

    private async Task<int> RevokeAsync(IQueryable<RefreshToken> tokens, string reason, CancellationToken cancellationToken)
    {
        tokens = tokens.Where(x => x.RevokedDate == null);
        List<Guid> sessions = await tokens.Select(x => x.SessionId).Distinct().ToListAsync(cancellationToken);
        if (sessions.Count == 0)
            return 0;
        await tokens.ExecuteUpdateAsync(
            s => s.SetProperty(x => x.RevokedDate, DateTime.UtcNow)
                .SetProperty(x => x.RevokedByIp, IpAddress)
                .SetProperty(x => x.ReasonRevoked, reason),
            cancellationToken
        );
        revocations.Revoke(sessions);
        return sessions.Count;
    }
}
