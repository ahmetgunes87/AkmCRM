using AkmCRM.Domain.Enums;
using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

/// <summary>Tek bir kullanıcıya gösterilen bildirim.</summary>
public class Notification : Entity<int>
{
    public int UserId { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    /// <summary>Tıklanınca açılacak uygulama içi adres.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Bildirime konu olan kaydın numarası; tablosunu Type belirler.</summary>
    public int RelatedId { get; set; }

    /// <summary>Boşsa okunmamıştır.</summary>
    public DateTime? ReadDate { get; set; }

    public User User { get; set; } = null!;
}
