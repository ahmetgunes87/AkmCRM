using AkmCRM.Application.Features.Advances;
using AkmCRM.Application.Features.Permissions;
using AkmCRM.Application.Features.PersonnelFiles;

namespace AkmCRM.Application.Features.Notifications;

/// <summary>
/// Günlük hatırlatmalar (yalnızca uygulama içi bildirim, e-posta gönderilmez):
/// süresi dolan/dolmak üzere olan özlük belgeleri, onay bekleyen izin/masraf/avanslar, doğum günleri ve iş yıldönümleri.
/// Aynı gün birden fazla çalışsa da aynı hatırlatmayı tekrar göndermez; kullanıcının sildiği bildirim de yeniden gönderilmez.
/// </summary>
public class ReminderService(
    INotificationRepository notifications,
    IUserDetailRepository details,
    IPersonnelDocumentRepository documents,
    IPermitRepository permits,
    ICostRepository costs,
    IAdvanceRepository advances,
    RequestNotifier requests
)
{
    public const int ExpiringDays = PersonnelDocumentTypes.ExpiringDays;

    /// <summary>Oluşturulan bildirim sayısını döner.</summary>
    public async Task<int> RunAsync(DateTime now, CancellationToken cancellationToken)
    {
        DateTime today = now.Date;
        int count = await DocumentsAsync(today, cancellationToken);
        count += await PendingAsync(today, cancellationToken);
        count += await SpecialDaysAsync(today, cancellationToken);
        return count;
    }

    private async Task<int> DocumentsAsync(DateTime today, CancellationToken cancellationToken)
    {
        DateTime limit = today.AddDays(ExpiringDays);
        var due = await documents.Query().AsNoTracking()
            .Where(x => x.ExpirationDate != null && x.ExpirationDate <= limit && x.User.IsActive && x.User.DeletedDate == null)
            .Where(x => x.ReminderStage < (x.ExpirationDate < today ? PersonnelDocumentReminder.Expired : PersonnelDocumentReminder.Expiring))
            .Select(x => new { x.Id, x.UserId, x.User.FullName, x.DocumentType, x.Title, Date = x.ExpirationDate!.Value })
            .ToListAsync(cancellationToken);
        if (due.Count == 0)
            return 0;

        List<int> to = await requests.HoldersAsync(PersonnelFilesOperationClaims.Read, cancellationToken);
        List<Notification> created = [];
        foreach (var doc in due)
        {
            int days = (doc.Date - today).Days;
            bool expired = days < 0;
            string name = PersonnelDocumentTypes.Name(doc.DocumentType, doc.Title);
            string when = expired ? $"{doc.Date:dd.MM.yyyy} tarihinde doldu" : days == 0 ? "bugün doluyor" : $"{days} gün sonra ({doc.Date:dd.MM.yyyy}) doluyor";
            created.AddRange(to.Select(userId => Create(userId,
                expired ? NotificationType.DocumentExpired : NotificationType.DocumentExpiring, doc.Id,
                expired ? "Belge süresi doldu" : "Belge süresi doluyor",
                $"{doc.FullName} – {name}: geçerlilik süresi {when}.",
                $"/personnel/files/{doc.UserId}")));
        }
        if (created.Count > 0)
            await notifications.AddRangeAsync(created, cancellationToken);
        // Aşama doğrudan yazılır: belgenin sürümü (UpdatedDate) değişmez, açık düzenleme formları çakışmaz.
        List<int> expiredIds = due.Where(x => x.Date < today).Select(x => x.Id).ToList(), expiringIds = due.Where(x => x.Date >= today).Select(x => x.Id).ToList();
        if (expiredIds.Count > 0)
            await documents.Query().Where(x => expiredIds.Contains(x.Id)).ExecuteUpdateAsync(s => s.SetProperty(x => x.ReminderStage, PersonnelDocumentReminder.Expired), cancellationToken);
        if (expiringIds.Count > 0)
            await documents.Query().Where(x => expiringIds.Contains(x.Id)).ExecuteUpdateAsync(s => s.SetProperty(x => x.ReminderStage, PersonnelDocumentReminder.Expiring), cancellationToken);
        return created.Count;
    }

    private async Task<int> PendingAsync(DateTime today, CancellationToken cancellationToken)
    {
        int dateKey = DateKey(today);
        int count = 0;
        count += await PendingAsync(NotificationType.PendingPermits, PersonnelPermitsOperationClaims.Update, "izin talebi", "/personnel/permits",
            permits.Query().Where(x => x.Status == null).Select(x => x.RequestUserId), dateKey, cancellationToken);
        count += await PendingAsync(NotificationType.PendingCosts, PersonnelCostsOperationClaims.Update, "masraf", "/personnel/costs",
            costs.Query().Where(x => x.Status == null).Select(x => x.RequestUserId), dateKey, cancellationToken);
        count += await PendingAsync(NotificationType.PendingAdvances, PersonnelAdvancesOperationClaims.Update, "avans talebi", "/personnel/advances",
            advances.Query().Where(x => x.Status == null).Select(x => x.RequestUserId), dateKey, cancellationToken);
        return count;
    }

    /// <summary>Onaylayabilecek her kişiye günde bir özet; dünkü okunmamış özet yenisiyle değiştirilir. Kişinin kendi talebi sayılmaz.</summary>
    private async Task<int> PendingAsync(NotificationType type, string claim, string kind, string path, IQueryable<int> requesters, int dateKey,
        CancellationToken cancellationToken)
    {
        Dictionary<int, int> byRequester = await requesters.GroupBy(x => x).Select(g => new { g.Key, Count = g.Count() })
            .ToDictionaryAsync(x => x.Key, x => x.Count, cancellationToken);
        if (byRequester.Count == 0)
            return 0;
        int total = byRequester.Values.Sum();
        List<int> to = await requests.HoldersAsync(claim, cancellationToken);
        HashSet<int> done = (await notifications.Query().IgnoreQueryFilters()
            .Where(x => x.Type == type && x.RelatedId == dateKey && to.Contains(x.UserId)).Select(x => x.UserId).ToListAsync(cancellationToken)).ToHashSet();

        List<Notification> created = [];
        foreach (int userId in to.Where(x => !done.Contains(x)))
        {
            int count = total - byRequester.GetValueOrDefault(userId);
            if (count > 0)
                created.Add(Create(userId, type, dateKey, $"Onay bekleyen {kind}", $"Onayınızı bekleyen {count} {kind} var.", path));
        }
        if (created.Count == 0)
            return 0;
        List<int> recipients = created.Select(x => x.UserId).ToList();
        DateTime now = Clock.Now;
        await notifications.Query().Where(x => x.Type == type && x.ReadDate == null && x.RelatedId != dateKey && recipients.Contains(x.UserId))
            .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeletedDate, now), cancellationToken);
        await notifications.AddRangeAsync(created, cancellationToken);
        return created.Count;
    }

    /// <summary>Doğum günü ve iş yıldönümü: yalnızca kişinin kendisine kutlama mesajı gider.</summary>
    private async Task<int> SpecialDaysAsync(DateTime today, CancellationToken cancellationToken)
    {
        var people = await details.Query().AsNoTracking()
            .Where(x => x.User.IsActive && x.User.DeletedDate == null && x.EndDateOfWork == null)
            .Where(x => x.DateOfBirth.Month == today.Month || x.StartDateOfWork.Month == today.Month)
            .Select(x => new { x.Id, x.User.FullName, x.DateOfBirth, x.StartDateOfWork })
            .ToListAsync(cancellationToken);
        var birthdays = people.Where(x => IsAnniversary(x.DateOfBirth, today)).ToList();
        var anniversaries = people.Where(x => x.StartDateOfWork.Year < today.Year && IsAnniversary(x.StartDateOfWork, today)).ToList();
        if (birthdays.Count == 0 && anniversaries.Count == 0)
            return 0;

        List<int> celebrantIds = [.. birthdays.Select(x => x.Id), .. anniversaries.Select(x => x.Id)];
        var done = (await notifications.Query().IgnoreQueryFilters()
            .Where(x => (x.Type == NotificationType.Birthday || x.Type == NotificationType.WorkAnniversary) && celebrantIds.Contains(x.RelatedId) && x.CreatedDate >= today)
            .Select(x => new { x.Type, x.RelatedId }).Distinct().ToListAsync(cancellationToken))
            .Select(x => (x.Type, x.RelatedId)).ToHashSet();

        List<Notification> created = [];
        foreach (var x in birthdays.Where(x => !done.Contains((NotificationType.Birthday, x.Id))))
            created.Add(Create(x.Id, NotificationType.Birthday, x.Id, "Doğum gününüz kutlu olsun!", $"İyi ki doğdunuz {FirstName(x.FullName)}! Nice mutlu, sağlıklı yıllara.", "/"));
        foreach (var x in anniversaries.Where(x => !done.Contains((NotificationType.WorkAnniversary, x.Id))))
        {
            int years = today.Year - x.StartDateOfWork.Year;
            created.Add(Create(x.Id, NotificationType.WorkAnniversary, x.Id, "İş yıldönümünüz kutlu olsun!",
                $"Aramızdaki {years}. yılınız kutlu olsun {FirstName(x.FullName)}! Emekleriniz için teşekkür ederiz.", "/"));
        }
        if (created.Count > 0)
            await notifications.AddRangeAsync(created, cancellationToken);
        return created.Count;
    }

    /// <summary>29 Şubat doğumlular artık yıl olmayan yıllarda 28 Şubat'ta kutlanır.</summary>
    public static bool IsAnniversary(DateTime date, DateTime today) =>
        date.Month == today.Month && (date.Day == today.Day || (date.Month == 2 && date.Day == 29 && today.Day == 28 && !DateTime.IsLeapYear(today.Year)));

    public static int DateKey(DateTime day) => day.Year * 10000 + day.Month * 100 + day.Day;

    private static string FirstName(string fullName) => fullName.Split(' ', StringSplitOptions.RemoveEmptyEntries).FirstOrDefault() ?? fullName;

    private static Notification Create(int userId, NotificationType type, int relatedId, string title, string message, string path) =>
        new() { UserId = userId, Type = type, RelatedId = relatedId, Title = title, Message = message.Length > 500 ? message[..499] + "…" : message, Path = path };
}
