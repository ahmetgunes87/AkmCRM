using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

/// <summary>Avans talep kuralı; tek satırdır (Id 1) ve yalnızca Admin değiştirir.</summary>
public class AdvanceSetting : Entity<int>
{
    public const int SingletonId = 1;

    /// <summary>Talebin yapılabileceği son gün (1–31). 31 her gün talep yapılabileceği anlamına gelir.</summary>
    public byte LastRequestDay { get; set; }

    /// <summary>Talep edilebilecek en yüksek tutarın maaşa oranı, yüzde olarak (1–100).</summary>
    public byte MaxSalaryPercent { get; set; }

    public int? UpdateUserId { get; set; }
    public User? UpdateUser { get; set; }
}
