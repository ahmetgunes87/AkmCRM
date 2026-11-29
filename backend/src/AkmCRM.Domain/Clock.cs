namespace AkmCRM.Domain;

/// <summary>
/// Veritabanındaki tüm tarihler Türkiye saatiyle tutulur. Eski uygulamadaki <c>DateTime.Now.AddHours(10)</c>
/// (ABD'deki sunucuya göre sabit fark) yerine sunucudan bağımsız olarak Türkiye saatini üretir.
/// </summary>
public static class Clock
{
    private static readonly TimeZoneInfo Turkey = TimeZoneInfo.FindSystemTimeZoneById("Europe/Istanbul");

    public static DateTime Now =>
        DateTime.SpecifyKind(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, Turkey), DateTimeKind.Unspecified);

    public static DateTime Today => Now.Date;
}
