namespace AkmCRM.Application.Features.Permissions;

/// <summary>
/// Yeni (veya yeniden onaya gönderilen) talebi onaylayabilecek kişilere uygulama içi bildirim gönderir. E-posta gönderilmez;
/// talebin sonucu talep sahibine <see cref="Notifications.NotificationService"/> ile bildirilir. Tutar ve kişisel bilgi içermez.
/// </summary>
public class RequestNotifier(IUserRepository users, IUserRoleRepository userRoles, PermissionService permissions, INotificationRepository notifications)
{
    private readonly Dictionary<string, List<int>> _holders = [];

    public async Task CreatedAsync(NotificationType type, int requestId, string approverClaim, int requestUserId, string kind, string path,
        CancellationToken cancellationToken)
    {
        string requester = await users.Query().Where(x => x.Id == requestUserId).Select(x => x.FullName).FirstAsync(cancellationToken);
        List<int> to = (await HoldersAsync(approverClaim, cancellationToken)).Where(x => x != requestUserId).ToList();
        if (to.Count == 0)
            return;
        await notifications.AddRangeAsync(to.Select(userId => new Notification
        {
            UserId = userId,
            Type = type,
            RelatedId = requestId,
            Title = $"Onay bekleyen {kind}",
            Message = $"{requester} onayınızı bekleyen bir {kind} gönderdi.",
            Path = path,
        }).ToList(), cancellationToken);
    }

    /// <summary>Yetkiyi fiilen taşıyan aktif kullanıcılar; kimse yoksa Admin'ler.</summary>
    public async Task<List<int>> HoldersAsync(string claim, CancellationToken cancellationToken)
    {
        if (_holders.TryGetValue(claim, out List<int>? cached))
            return cached;
        List<int> candidates = await users.Query()
            .Where(x => x.IsActive && x.DeletedDate == null)
            .Where(x => x.UserRoles.Any(r => r.Role.RoleOperationClaims.Any(c => c.OperationClaim.Name == claim))
                || x.UserOperationClaims.Any(c => c.IsGranted && c.OperationClaim.Name == claim))
            .Select(x => x.Id).ToListAsync(cancellationToken);
        List<int> result = [];
        foreach (int id in candidates)
            if ((await permissions.GetAsync(id, cancellationToken)).Claims.Contains(claim))
                result.Add(id);
        if (result.Count == 0)
            result = await userRoles.Query().Where(x => x.Role.Name == RoleNames.Admin && x.User.IsActive && x.User.DeletedDate == null)
                .Select(x => x.UserId).Distinct().ToListAsync(cancellationToken);
        return _holders[claim] = result;
    }
}
