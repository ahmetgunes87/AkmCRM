using AkmCRM.Application.Features.Auth;

namespace AkmCRM.Application.Features.Account.Sessions;

/// <param name="Device">Örn. "Chrome · Windows"</param>
/// <param name="LastActiveDate">Son yenileme (uygulama açıkken jeton birkaç dakikada bir yenilenir).</param>
public record SessionDto(Guid Id, string Device, bool IsMobile, string? Ip, DateTime StartedDate, DateTime LastActiveDate, bool IsPersistent, bool IsCurrent);

public static class Sessions
{
    /// <summary>Açık oturumlar: her oturumun iptal edilmemiş, süresi dolmamış tek bir güncel token'ı vardır.</summary>
    public static async Task<List<SessionDto>> ListAsync(IRefreshTokenRepository tokens, int userId, Guid? currentSessionId, CancellationToken cancellationToken)
    {
        DateTime utcNow = DateTime.UtcNow;
        var rows = await tokens.Query().AsNoTracking()
            .Where(x => x.UserId == userId && x.RevokedDate == null && x.ExpirationDate > utcNow)
            .Select(x => new { x.SessionId, x.UserAgent, x.CreatedByIp, x.SessionStartedDate, x.CreatedDate, x.IsPersistent })
            .ToListAsync(cancellationToken);
        return rows
            .GroupBy(x => x.SessionId)
            .Select(g => g.OrderByDescending(x => x.CreatedDate).First())
            .Select(x =>
            {
                (string device, bool mobile) = DeviceName(x.UserAgent);
                return new SessionDto(x.SessionId, device, mobile, x.CreatedByIp, x.SessionStartedDate ?? x.CreatedDate, x.CreatedDate, x.IsPersistent, x.SessionId == currentSessionId);
            })
            .OrderByDescending(x => x.IsCurrent).ThenByDescending(x => x.LastActiveDate)
            .ToList();
    }

    /// <summary>User-Agent'tan kısa cihaz adı. Bilinmeyenler "Bilinmeyen cihaz" olur.</summary>
    public static (string Name, bool IsMobile) DeviceName(string? userAgent)
    {
        if (string.IsNullOrWhiteSpace(userAgent))
            return ("Bilinmeyen cihaz", false);
        string ua = userAgent;
        bool Has(string x) => ua.Contains(x, StringComparison.OrdinalIgnoreCase);
        string browser =
            Has("Edg/") || Has("EdgA/") || Has("EdgiOS/") ? "Edge"
            : Has("OPR/") || Has("Opera") ? "Opera"
            : Has("SamsungBrowser") ? "Samsung Internet"
            : Has("Firefox/") || Has("FxiOS/") ? "Firefox"
            : Has("Chrome/") || Has("CriOS/") ? "Chrome"
            : Has("Safari/") ? "Safari"
            : "Tarayıcı";
        string os =
            Has("iPhone") ? "iPhone"
            : Has("iPad") ? "iPad"
            : Has("Android") ? "Android"
            : Has("Windows") ? "Windows"
            : Has("Mac OS X") || Has("Macintosh") ? "macOS"
            : Has("CrOS") ? "Chrome OS"
            : Has("Linux") ? "Linux"
            : "";
        bool mobile = Has("Mobi") || Has("iPhone") || Has("Android") || Has("iPad");
        return (os.Length == 0 ? browser : $"{browser} · {os}", mobile);
    }
}

/// <summary>Kendi açık oturumlarım.</summary>
public class GetMySessionsQuery : IRequest<List<SessionDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(IRefreshTokenRepository tokens, ICurrentUser currentUser) : IRequestHandler<GetMySessionsQuery, List<SessionDto>>
    {
        public Task<List<SessionDto>> Handle(GetMySessionsQuery request, CancellationToken cancellationToken) =>
            Sessions.ListAsync(tokens, currentUser.Id, currentUser.SessionId, cancellationToken);
    }
}

/// <summary>Kendi oturumumu kapatır. SessionId boşsa bu cihaz dışındaki tüm oturumlar kapanır.</summary>
public class RevokeMySessionsCommand : IRequest<int>, ISecuredRequest
{
    public Guid? SessionId { get; set; }
    string[] ISecuredRequest.Roles => [];

    public class Handler(IRefreshTokenRepository tokens, AuthTokenService auth, ICurrentUser currentUser, IAuditLogger audit) : IRequestHandler<RevokeMySessionsCommand, int>
    {
        public async Task<int> Handle(RevokeMySessionsCommand request, CancellationToken cancellationToken)
        {
            if (request.SessionId is { } id && id == currentUser.SessionId)
                throw new BusinessException("Bu cihazdaki oturumu kapatmak için çıkış yapın.");
            List<Guid> targets = request.SessionId is { } one
                ? [one]
                : (await Sessions.ListAsync(tokens, currentUser.Id, currentUser.SessionId, cancellationToken)).Where(x => !x.IsCurrent).Select(x => x.Id).ToList();
            if (targets.Count == 0)
                return 0;
            int count = await auth.RevokeSessionsAsync(currentUser.Id, targets, "Kullanıcı oturumu kapattı", cancellationToken);
            if (count > 0)
                await audit.AddAsync(LogOperations.Update, LogModules.Account,
                    request.SessionId is null ? $"adlı kullanıcı diğer {count} oturumunu kapattı." : "adlı kullanıcı bir oturumunu kapattı.", cancellationToken: cancellationToken);
            return count;
        }
    }
}

/// <summary>Bir kullanıcının açık oturumları (yalnızca Admin).</summary>
public class GetUserSessionsQuery : IRequest<List<SessionDto>>, ISecuredRequest
{
    public int UserId { get; set; }
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Handler(IRefreshTokenRepository tokens, IUserRepository users, ICurrentUser currentUser) : IRequestHandler<GetUserSessionsQuery, List<SessionDto>>
    {
        public async Task<List<SessionDto>> Handle(GetUserSessionsQuery request, CancellationToken cancellationToken)
        {
            if (!await users.Query().AnyAsync(x => x.Id == request.UserId && x.DeletedDate == null, cancellationToken))
                throw new NotFoundException("Kullanıcı bulunamadı.");
            return await Sessions.ListAsync(tokens, request.UserId, request.UserId == currentUser.Id ? currentUser.SessionId : null, cancellationToken);
        }
    }
}

/// <summary>Bir kullanıcının oturumunu kapatır (yalnızca Admin). SessionId boşsa tüm oturumları kapanır.</summary>
public class RevokeUserSessionsCommand : IRequest<int>, ISecuredRequest
{
    public int UserId { get; set; }
    public Guid? SessionId { get; set; }
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Handler(IUserRepository users, AuthTokenService auth, IAuditLogger audit) : IRequestHandler<RevokeUserSessionsCommand, int>
    {
        public async Task<int> Handle(RevokeUserSessionsCommand request, CancellationToken cancellationToken)
        {
            string fullName = await users.Query().Where(x => x.Id == request.UserId && x.DeletedDate == null).Select(x => x.FullName).FirstOrDefaultAsync(cancellationToken)
                ?? throw new NotFoundException("Kullanıcı bulunamadı.");
            int count = request.SessionId is { } id
                ? await auth.RevokeSessionsAsync(request.UserId, [id], "Admin oturumu kapattı", cancellationToken)
                : await auth.RevokeAllAsync(request.UserId, "Admin tüm oturumları kapattı", cancellationToken);
            if (count > 0)
                await audit.AddAsync(LogOperations.Update, LogModules.Users,
                    $"adlı kullanıcı tarafından {AuditLabels.Format(request.UserId, fullName)} kullanıcısının {(request.SessionId is null ? $"tüm oturumları ({count})" : "bir oturumu")} kapatıldı.",
                    cancellationToken: cancellationToken);
            return count;
        }
    }
}
