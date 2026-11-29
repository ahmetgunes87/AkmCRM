namespace AkmCRM.Application.Features.Permits;

public class PermitBusinessRules(IPermitRepository permits, IUserDetailRepository details) : BaseBusinessRules
{
    private static readonly Dictionary<EnumItem.PermitType, (int Days, string Message)> Limits = new()
    {
        [EnumItem.PermitType.BabalikIzni] = (10, "Babalık izni 10 günü geçemez."),
        [EnumItem.PermitType.DogumIzni] = (56, "Doğum izni doğumdan önce 8 hafta, doğumdan sonra 8 haftayı geçemez."),
        [EnumItem.PermitType.DogumSonrasiIzni] = (180, "Doğum sonrası izni 6 ayı geçemez."),
        [EnumItem.PermitType.EvlilikIzni] = (3, "Evlilik izni 3 günü geçemez."),
        [EnumItem.PermitType.HastalıkIzni] = (40, "Hastalık izni 40 günü geçemez."),
        [EnumItem.PermitType.MazeretIzni] = (5, "Mazeret izni 5 günü geçemez."),
        [EnumItem.PermitType.VefatIzni] = (3, "Vefat izni 3 günü geçemez."),
    };

    public static int TotalDays(DateTime start, DateTime end) => (int)(end.Date - start.Date).TotalDays + 1;

    public static void DatesMustBeValid(DateTime start, DateTime end)
    {
        if (end < start)
            throw new BusinessException("İzin bitiş tarihi, izin başlangıç tarihinden önce olamaz.");
    }

    public static void DurationMustBeAllowed(EnumItem.PermitType type, DateTime start, DateTime end)
    {
        int days = TotalDays(start, end);
        if (type == EnumItem.PermitType.AskerlikIzni && days != 21)
            throw new BusinessException("Askerlik izni toplamda 21 gün olarak kullanılmalıdır.");
        if (Limits.TryGetValue(type, out var limit) && days > limit.Days)
            throw new BusinessException(limit.Message);
    }

    public static void AnnualLeaveMustBeEnough(int remainingDays, int requestedDays)
    {
        if (remainingDays < requestedDays)
            throw new BusinessException(
                $"Toplam {remainingDays} gün yıllık izin hakkınız bulunmaktadır. {requestedDays} gün izin hakkınızı aşan fazladan izin kullanamazsınız."
            );
    }

    public async Task<int> GetRemainingAnnualLeaveDays(int userId, CancellationToken cancellationToken)
    {
        Dictionary<int, int> result = await GetRemainingAnnualLeaveDays([userId], cancellationToken);
        return result.GetValueOrDefault(userId);
    }

    public async Task<Dictionary<int, int>> GetRemainingAnnualLeaveDays(IReadOnlyCollection<int> userIds, CancellationToken cancellationToken)
    {
        DateTime now = Clock.Now;
        var starts = await details
            .Query()
            .Where(x => userIds.Contains(x.Id))
            .Select(x => new { x.Id, x.StartDateOfWork })
            .ToListAsync(cancellationToken);
        var used = await permits
            .Query()
            .Where(x => userIds.Contains(x.RequestUserId) && x.PermitType == (int)EnumItem.PermitType.YillikIzin && x.Status == true && x.EndDate < now)
            .Select(x => new { x.RequestUserId, x.StartDate, x.EndDate })
            .ToListAsync(cancellationToken);

        return starts.ToDictionary(
            x => x.Id,
            x => AnnualLeaveCalculator.RemainingDays(
                x.StartDateOfWork,
                used.Where(p => p.RequestUserId == x.Id && p.StartDate.Date >= x.StartDateOfWork.Date)
                    .Select(p => new LeavePeriod(p.StartDate, p.EndDate))
                    .ToList(),
                now.Date
            )
        );
    }
}
