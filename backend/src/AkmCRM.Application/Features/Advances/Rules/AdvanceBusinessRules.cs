namespace AkmCRM.Application.Features.Advances;

public class AdvanceBusinessRules(IAdvanceRepository advances, IUserDetailRepository details, IAdvanceSettingRepository settings) : BaseBusinessRules
{
    public const byte DefaultLastRequestDay = 15;
    public const byte DefaultMaxSalaryPercent = 30;

    public static void MustBeWithinRequestPeriod(DateTime now, int lastRequestDay)
    {
        if (now.Day > lastRequestDay)
            throw new BusinessException(lastRequestDay == 1
                ? "Avans talebi yalnızca ayın 1. günü yapılabilir!"
                : $"Avans talebi her ayın 1-{lastRequestDay}. günleri arasında yapılabilir!");
    }

    public static void MustNotExceedSalaryLimit(decimal salary, decimal amount, int maxSalaryPercent)
    {
        decimal maxAllowed = Math.Ceiling(salary * maxSalaryPercent / 100m);
        if (amount > maxAllowed)
            throw new BusinessException($"Maaşınızın %{maxSalaryPercent} oranı olan {maxAllowed} TL'den fazlasını talep edemezsiniz.");
    }

    /// <summary>Kayıt yoksa varsayılan kural (ayın 15'i, %30) geçerlidir.</summary>
    public async Task<AdvanceSetting> GetSettingsAsync(CancellationToken cancellationToken) =>
        await settings.GetAsync(x => x.Id == AdvanceSetting.SingletonId, enableTracking: false, cancellationToken: cancellationToken)
        ?? new AdvanceSetting { Id = AdvanceSetting.SingletonId, LastRequestDay = DefaultLastRequestDay, MaxSalaryPercent = DefaultMaxSalaryPercent };

    public async Task MustNotExceedSalaryLimit(int userId, decimal amount, int maxSalaryPercent, CancellationToken cancellationToken)
    {
        UserDetail detail =
            await details.GetAsync(x => x.Id == userId, enableTracking: false, cancellationToken: cancellationToken)
            ?? throw new BusinessException("Maaş bilginiz tanımlı değil. İnsan Kaynakları ile iletişime geçin.");
        MustNotExceedSalaryLimit(detail.Salary, amount, maxSalaryPercent);
    }

    public async Task MustBeFirstRequestOfMonth(int userId, DateTime now, CancellationToken cancellationToken, int exceptId = 0)
    {
        DateTime start = new(now.Year, now.Month, 1);
        DateTime end = start.AddMonths(1);
        if (await advances.AnyAsync(x => x.Id != exceptId && x.RequestUserId == userId && x.RequestDate >= start && x.RequestDate < end, cancellationToken: cancellationToken))
            throw new BusinessException("Ayda 1 defa avans talebinde bulunabilirsiniz!");
    }
}
