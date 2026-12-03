using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

/// <summary>Personelin özlük dosyasındaki tek belge (kimlik, diploma, sözleşme vb.).</summary>
public class PersonnelDocument : Entity<int>
{
    public int UserId { get; set; }

    /// <summary><see cref="Enums.EnumItem.PersonnelDocumentType"/></summary>
    public byte DocumentType { get; set; }

    /// <summary>"Diğer" türünde zorunlu belge adı; diğer türlerde isteğe bağlı ek ad.</summary>
    public string? Title { get; set; }

    /// <summary>personnel/{UserId} klasöründeki dosya adı.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Yüklenen dosyanın kullanıcı bilgisayarındaki adı; indirirken kullanılır.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Sağlık raporu, ehliyet, sertifika gibi süreli belgelerin geçerlilik sonu.</summary>
    public DateTime? ExpirationDate { get; set; }

    public string? Explanation { get; set; }

    /// <summary>Gönderilmiş süre hatırlatması (<see cref="PersonnelDocumentReminder"/>). Geçerlilik tarihi değişince sıfırlanır.</summary>
    public byte ReminderStage { get; set; }

    public int CreateUserId { get; set; }
    public int? UpdateUserId { get; set; }

    public User User { get; set; } = null!;
    public User CreateUser { get; set; } = null!;
    public User? UpdateUser { get; set; }
}

public static class PersonnelDocumentReminder
{
    public const byte None = 0, Expiring = 1, Expired = 2;
}
