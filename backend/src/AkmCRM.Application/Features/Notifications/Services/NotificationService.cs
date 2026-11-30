namespace AkmCRM.Application.Features.Notifications;

/// <summary>Olayları ilgili kullanıcının bildirim ekranına yazar.</summary>
public class NotificationService(INotificationRepository notifications, IProductRepository products, IUserRepository users)
{
    public Task PermitDecidedAsync(Permit x, bool? previous, CancellationToken cancellationToken) =>
        DecidedAsync(x.RequestUserId, NotificationType.Permit, x.Id, x.Status, previous, "İzin talebiniz", "onaylandı",
            $"{EnumNames.Of<EnumItem.PermitType>(x.PermitType)}, {x.StartDate:dd.MM.yyyy HH:mm} - {x.EndDate:dd.MM.yyyy HH:mm}", x.ResponseMessage, "/permits", cancellationToken);

    public Task CostDecidedAsync(Cost x, bool? previous, CancellationToken cancellationToken) =>
        DecidedAsync(x.RequestUserId, NotificationType.Cost, x.Id, x.Status, previous, "Masrafınız", "onaylandı",
            AuditLabels.Money(x.Amount), null, "/costs", cancellationToken);

    public Task AdvanceDecidedAsync(Advance x, bool? previous, CancellationToken cancellationToken) =>
        DecidedAsync(x.RequestUserId, NotificationType.Advance, x.Id, x.Status, previous, "Avansınız", "ödendi",
            AuditLabels.Money(x.Amount), x.ResponseMessage, "/advances", cancellationToken);

    public async Task DemandDecidedAsync(Demand x, bool? previous, CancellationToken cancellationToken)
    {
        string? product = await products.Query().Where(p => p.Id == x.ProductId).Select(p => p.ProductName).FirstOrDefaultAsync(cancellationToken);
        await DecidedAsync(x.RequestUserId, NotificationType.Demand, x.Id, x.Status, previous, "Talebiniz", "onaylandı",
            $"{product}, {x.Amount} adet", x.ResponseMessage, "/demands", cancellationToken);
    }

    /// <summary>Atanan kullanıcıya; departmana açıldıysa o roldeki aktif kullanıcıların hepsine (talebi açan hariç) bildirir.</summary>
    public async Task TicketAssignedAsync(Ticket x, string requester, CancellationToken cancellationToken)
    {
        List<int> userIds = x.AppointedUserId is { } appointed
            ? [appointed]
            : await users.Query()
                .Where(u => u.IsActive && u.DeletedDate == null && u.Id != x.RequestUserId && u.UserRoles.Any(r => r.RoleId == x.RoleId))
                .Select(u => u.Id)
                .ToListAsync(cancellationToken);
        string title = x.AppointedUserId is null ? "Departmanınıza destek talebi açıldı" : "Size destek talebi atandı";
        if (userIds.Count > 0)
            await notifications.AddRangeAsync(
                [.. userIds.Select(id => Create(id, NotificationType.TicketAssigned, x.Id, title, $"{requester}: {x.Subject}", $"/tickets/{x.Id}"))],
                cancellationToken
            );
    }

    public Task EmployeeSelectedAsync(EmployeeOfTheMonth x, CancellationToken cancellationToken) =>
        AddAsync(x.UserId, NotificationType.EmployeeOfTheMonth, x.Id, "Ayın elemanı seçildiniz",
            $"Tebrikler! {EnumNames.Of<EnumItem.Months>(x.Month)} {x.Year} döneminin ayın elemanı seçildiniz.", "/", cancellationToken);

    /// <summary>Konusu kalmayan (kaydı silinen veya başkasına geçen) bildirimi kaldırır.</summary>
    public async Task WithdrawAsync(NotificationType type, int relatedId, CancellationToken cancellationToken)
    {
        DateTime now = Clock.Now;
        await notifications.Query().Where(x => x.Type == type && x.RelatedId == relatedId)
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeletedDate, now), cancellationToken);
    }

    // Durum değişmediyse (örneğin yalnızca açıklama düzeltildiyse) yeniden bildirilmez.
    private Task DecidedAsync(int userId, NotificationType type, int id, bool? status, bool? previous, string subject, string approved,
        string detail, string? response, string path, CancellationToken cancellationToken)
    {
        if (status is null || status == previous)
            return Task.CompletedTask;
        string message = string.IsNullOrWhiteSpace(response) ? detail : $"{detail}. Yanıt: {response.Trim()}";
        return AddAsync(userId, type, id, $"{subject} {(status.Value ? approved : "reddedildi")}", message, path, cancellationToken);
    }

    private Task AddAsync(int userId, NotificationType type, int relatedId, string title, string message, string path, CancellationToken cancellationToken) =>
        notifications.AddAsync(Create(userId, type, relatedId, title, message, path), cancellationToken);

    private static Notification Create(int userId, NotificationType type, int relatedId, string title, string message, string path) =>
        new() { UserId = userId, Type = type, RelatedId = relatedId, Title = title, Message = message.Length > 500 ? message[..499] + "…" : message, Path = path };
}
