namespace AkmCRM.Application.Features.Auth;

/// <summary>
/// Hesap bazında kilitleme: 15 dakika içinde art arda 5 hatalı deneme (parola veya doğrulama kodu) hesabı 15 dakika kilitler.
/// IP bazındaki sınırdan bağımsızdır; farklı yerlerden aynı hesaba yapılan denemeleri de durdurur.
/// </summary>
public class LoginLockout(IUserRepository users, INotificationRepository notifications, IAuditLogger audit)
{
    public const int MaxAttempts = 5;
    public static readonly TimeSpan Window = TimeSpan.FromMinutes(15);
    public static readonly TimeSpan Duration = TimeSpan.FromMinutes(15);

    public static bool IsLocked(User user) => user.LockoutEndDate is { } until && until > Clock.Now;

    public static string LockedMessage(DateTime until) =>
        $"Çok sayıda hatalı giriş denemesi nedeniyle hesabınız {until:HH:mm}'e kadar kilitlendi. "
        + "Daha sonra tekrar deneyin veya \"Şifremi unuttum\" ile parolanızı sıfırlayın.";

    public static void Clear(User user)
    {
        user.FailedLoginCount = 0;
        user.LastFailedLoginDate = null;
        user.LockoutEndDate = null;
    }

    /// <summary>Hatalı denemeyi sayar; sınır aşıldıysa hesabı kilitler ve kilit bitiş zamanını döner.</summary>
    public async Task<DateTime?> RegisterFailureAsync(User user, CancellationToken cancellationToken)
    {
        DateTime now = Clock.Now;
        bool fresh = user.LastFailedLoginDate is not { } last || now - last > Window;
        int count = (fresh ? 0 : user.FailedLoginCount) + 1;
        DateTime? until = count >= MaxAttempts ? now + Duration : null;
        // Takip edilmeyen kayıt: doğrudan yazılır, hesabın sürümü (UpdatedDate) değişmez.
        await users.Query().Where(x => x.Id == user.Id).ExecuteUpdateAsync(
            s => s.SetProperty(x => x.FailedLoginCount, until is null ? count : 0)
                .SetProperty(x => x.LastFailedLoginDate, until is null ? now : null)
                .SetProperty(x => x.LockoutEndDate, until ?? user.LockoutEndDate),
            cancellationToken);
        if (until is { } end)
        {
            await notifications.AddAsync(new Notification
            {
                UserId = user.Id,
                Type = NotificationType.AccountLocked,
                RelatedId = user.Id,
                Title = "Hesabınız geçici olarak kilitlendi",
                Message = $"Hesabınıza art arda {MaxAttempts} hatalı giriş denemesi yapıldı; hesabınız {end:HH:mm}'e kadar kilitlendi. "
                    + "Bu denemeleri siz yapmadıysanız parolanızı değiştirin.",
                Path = "/account/password",
            }, cancellationToken);
            await audit.AddFailedLoginAsync($"adlı kullanıcının hesabı art arda {MaxAttempts} hatalı deneme nedeniyle {end:HH:mm}'e kadar kilitlendi.", user.Id);
        }
        return until;
    }

    public Task ResetAsync(User user, CancellationToken cancellationToken) =>
        user.FailedLoginCount == 0 && user.LockoutEndDate is null
            ? Task.CompletedTask
            : users.Query().Where(x => x.Id == user.Id).ExecuteUpdateAsync(
                s => s.SetProperty(x => x.FailedLoginCount, 0).SetProperty(x => x.LastFailedLoginDate, (DateTime?)null).SetProperty(x => x.LockoutEndDate, (DateTime?)null),
                cancellationToken);
}
