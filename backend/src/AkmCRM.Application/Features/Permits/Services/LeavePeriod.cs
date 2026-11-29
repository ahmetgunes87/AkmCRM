namespace AkmCRM.Application.Features.Permits;

public readonly record struct LeavePeriod(DateTime Start, DateTime End);

/// <summary>Yıllık izin hesabı (eski AnnualLeaveCalculator ve PermitManager ile aynı kurallar).</summary>
public static class AnnualLeaveCalculator
{
    public static int DaysForYear(DateTime startOfWork, int year, DateTime today)
    {
        if (startOfWork == default)
            return 0;
        // Hak, o yılki işe giriş yıl dönümünde doğar.
        if (today.Date < startOfWork.Date.AddYears(year - startOfWork.Year))
            return 0;
        return (year - startOfWork.Year) switch
        {
            < 1 => 0,
            <= 5 => 14,
            < 15 => 20,
            _ => 26,
        };
    }

    /// <summary>Yıl içine düşen izin günleri; Pazar günleri sayılmaz.</summary>
    public static int UsedDays(IEnumerable<LeavePeriod> permits, int year)
    {
        int total = 0;
        foreach (LeavePeriod permit in permits)
        {
            DateTime start = permit.Start.Year < year ? new DateTime(year, 1, 1) : permit.Start.Date;
            DateTime end = permit.End.Year > year ? new DateTime(year, 12, 31) : permit.End.Date;
            for (DateTime day = start; day <= end; day = day.AddDays(1))
                if (day.DayOfWeek != DayOfWeek.Sunday)
                    total++;
        }
        return total;
    }

    /// <summary>Önceki yıllardan devreden (pozitif veya negatif) + bu yılın hakkı - kullanılan.</summary>
    public static int RemainingDays(DateTime startOfWork, IReadOnlyCollection<LeavePeriod> approvedPastPermits, DateTime today)
    {
        int remaining = 0;
        for (int year = startOfWork.Year; year <= today.Year; year++)
            remaining += DaysForYear(startOfWork, year, today) - UsedDays(approvedPastPermits, year);
        return remaining;
    }
}
