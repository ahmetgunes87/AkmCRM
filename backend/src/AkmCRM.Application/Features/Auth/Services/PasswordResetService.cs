using System.Security.Cryptography;
using Microsoft.AspNetCore.WebUtilities;

namespace AkmCRM.Application.Features.Auth;

public class PasswordResetService(IPasswordResetTokenRepository tokens, AuthTokenService auth)
{
    public static readonly TimeSpan Lifetime = TimeSpan.FromMinutes(30);
    private static readonly TimeSpan MinInterval = TimeSpan.FromMinutes(2);
    private const int MaxPerDay = 5;

    /// <summary>Yeni bağlantı üretir; çok sık istenirse null döner. Önceki bağlantılar geçersiz olur.</summary>
    public async Task<string?> CreateAsync(int userId, CancellationToken cancellationToken)
    {
        DateTime now = DateTime.UtcNow;
        // Expiration üzerinden üretim zamanı bulunur; böylece tek saat (UTC) kullanılır.
        List<DateTime> recent = await tokens.Query().IgnoreQueryFilters()
            .Where(x => x.UserId == userId && x.ExpirationDate > now.AddDays(-1))
            .Select(x => x.ExpirationDate).ToListAsync(cancellationToken);
        if (recent.Count >= MaxPerDay || recent.Any(x => x - Lifetime > now - MinInterval))
            return null;

        await tokens.Query().IgnoreQueryFilters().Where(x => x.UserId == userId && x.ExpirationDate <= now.AddDays(-1)).ExecuteDeleteAsync(cancellationToken);
        await InvalidateAsync(userId, cancellationToken);
        string token = WebEncoders.Base64UrlEncode(RandomNumberGenerator.GetBytes(32));
        await tokens.AddAsync(
            new PasswordResetToken
            {
                Id = Guid.NewGuid(),
                UserId = userId,
                Token = AuthTokenService.HashToken(token),
                ExpirationDate = now + Lifetime,
                CreatedByIp = auth.IpAddress,
            },
            cancellationToken
        );
        return token;
    }

    public Task<PasswordResetToken?> FindValidAsync(string? token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(token) || token.Length > 100)
            return Task.FromResult<PasswordResetToken?>(null);
        string hash = AuthTokenService.HashToken(token);
        DateTime now = DateTime.UtcNow;
        return tokens.GetAsync(
            x => x.Token == hash && x.UsedDate == null && x.ExpirationDate > now && x.User.IsActive,
            enableTracking: false,
            cancellationToken: cancellationToken
        );
    }

    /// <summary>
    /// Bağlantıyı tüketir ve kullanıcıyı döner; yalnızca bir kez başarılı olur. Önce okuyup sonra yazmak
    /// eşzamanlı isteklerde kilitlenmeye yol açtığından doğrudan güncellenir.
    /// </summary>
    public async Task<int?> ConsumeAsync(string? token, CancellationToken cancellationToken)
    {
        if (string.IsNullOrEmpty(token) || token.Length > 100)
            return null;
        string hash = AuthTokenService.HashToken(token);
        DateTime now = DateTime.UtcNow;
        int updated = await tokens.Query().Where(x => x.Token == hash && x.UsedDate == null && x.ExpirationDate > now)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.UsedDate, now), cancellationToken);
        return updated == 1
            ? await tokens.Query().Where(x => x.Token == hash).Select(x => (int?)x.UserId).FirstAsync(cancellationToken)
            : null;
    }

    public Task InvalidateAsync(int userId, CancellationToken cancellationToken) =>
        tokens.Query().Where(x => x.UserId == userId && x.UsedDate == null)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.UsedDate, DateTime.UtcNow), cancellationToken);
}
