namespace AkmCRM.Application.Features.Advances;

public class AdvanceBusinessRules(IAdvanceRepository advances, IUserDetailRepository details) : BaseBusinessRules
{
    public const int LastRequestDay = 15;
    public const decimal MaxSalaryRatio = 0.30m;

    public static void MustBeWithinRequestPeriod(DateTime now)
    {
        if (now.Day > LastRequestDay)
            throw new BusinessException($"Ayın {LastRequestDay}'inden sonra avans talebinde bulunamazsınız!");
    }

    public static void MustNotExceedSalaryLimit(decimal salary, decimal amount)
    {
        decimal maxAllowed = Math.Ceiling(salary * MaxSalaryRatio);
        if (amount > maxAllowed)
            throw new BusinessException($"Maaşınızın %30'u olan {maxAllowed} TL'den fazlasını talep edemezsiniz.");
    }

    public async Task MustNotExceedSalaryLimit(int userId, decimal amount, CancellationToken cancellationToken)
    {
        UserDetail detail =
            await details.GetAsync(x => x.Id == userId, enableTracking: false, cancellationToken: cancellationToken)
            ?? throw new BusinessException("Maaş bilginiz tanımlı değil. İnsan Kaynakları ile iletişime geçin.");
        MustNotExceedSalaryLimit(detail.Salary, amount);
    }

    public async Task MustBeFirstRequestOfMonth(int userId, DateTime now, CancellationToken cancellationToken, int exceptId = 0)
    {
        DateTime start = new(now.Year, now.Month, 1);
        DateTime end = start.AddMonths(1);
        if (await advances.AnyAsync(x => x.Id != exceptId && x.RequestUserId == userId && x.RequestDate >= start && x.RequestDate < end, cancellationToken: cancellationToken))
            throw new BusinessException("Ayda 1 defa avans talebinde bulunabilirsiniz!");
    }
}
