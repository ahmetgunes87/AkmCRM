namespace AkmCRM.Domain.Entities;

public class OtpAuthenticator : NArchitecture.Core.Security.Entities.OtpAuthenticator<int>
{
    /// <summary>Son kullanılan zaman adımı; aynı kod ikinci kez kabul edilmez.</summary>
    public long LastUsedStep { get; set; }

    public User User { get; set; } = null!;
}

/// <summary>Arşivlenmiş kullanıcı hareketi.</summary>
public class LogArchive
{
    public long Id { get; set; }
    public int? UserId { get; set; }
    public string? Ip { get; set; }
    public string? Operation { get; set; }
    public string? Module { get; set; }
    public string Text { get; set; } = string.Empty;
    public DateTime Date { get; set; }
}
