namespace AkmCRM.Application.Features.Permissions;

/// <summary>Yeni talebi onaylayabilecek kişilere, sonucu da talep sahibine bildirir. Tutar ve kişisel bilgi içermez.</summary>
public class RequestNotifier(IUserRepository users, IUserRoleRepository userRoles, PermissionService permissions, IEmailQueue queue)
{
    public async Task CreatedAsync(string approverClaim, int requestUserId, string kind, string path, CancellationToken cancellationToken)
    {
        if (!queue.IsEnabled)
            return;
        string requester = await users.Query().Where(x => x.Id == requestUserId).Select(x => x.FullName).FirstAsync(cancellationToken);

        var candidates = await users.Query()
            .Where(x => x.IsActive && x.Id != requestUserId)
            .Where(x => x.UserRoles.Any(r => r.Role.RoleOperationClaims.Any(c => c.OperationClaim.Name == approverClaim))
                || x.UserOperationClaims.Any(c => c.IsGranted && c.OperationClaim.Name == approverClaim))
            .Select(x => new { x.Id, x.FullName, x.Email })
            .ToListAsync(cancellationToken);
        List<(string, string)> to = [];
        foreach (var candidate in candidates)
            if ((await permissions.GetAsync(candidate.Id, cancellationToken)).Claims.Contains(approverClaim))
                to.Add((candidate.FullName, candidate.Email));
        if (to.Count == 0)
            to = (await userRoles.Query().Where(x => x.Role.Name == RoleNames.Admin && x.User.IsActive)
                .Select(x => new { x.User.FullName, x.User.Email }).ToListAsync(cancellationToken))
                .Select(x => (x.FullName, x.Email)).ToList();
        Send(to, $"Onay bekleyen {kind}", $"{requester} yeni bir {kind} oluşturdu.", path);
    }

    public async Task DecidedAsync(int requestUserId, bool? status, string kind, string path, CancellationToken cancellationToken)
    {
        if (!queue.IsEnabled || status is null)
            return;
        var user = await users.Query().Where(x => x.Id == requestUserId && x.IsActive).Select(x => new { x.FullName, x.Email }).FirstOrDefaultAsync(cancellationToken);
        if (user is not null)
            Send([(user.FullName, user.Email)], $"{Capitalize(kind)} sonuçlandı", $"Oluşturduğunuz {kind} {(status.Value ? "onaylandı" : "reddedildi")}.", path);
    }

    private void Send(List<(string, string)> to, string subject, string text, string path)
    {
        // Alıcılar birbirinin adresini görmesin.
        foreach (var recipient in to)
            queue.Enqueue(new EmailMessage([recipient], subject, $"Merhaba {recipient.Item1},\n\n{text}\n\n{{url}}{path}\n\nAKM CRM"));
    }

    private static string Capitalize(string value) => char.ToUpper(value[0], new System.Globalization.CultureInfo("tr-TR")) + value[1..];
}
