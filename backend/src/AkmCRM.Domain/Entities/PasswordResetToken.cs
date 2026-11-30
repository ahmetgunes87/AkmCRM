using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

/// <summary>Şifremi unuttum bağlantısı. Token alanında ham değer değil SHA-256 özeti saklanır.</summary>
public class PasswordResetToken : Entity<Guid>
{
    public int UserId { get; set; }
    public string Token { get; set; } = string.Empty;
    public DateTime ExpirationDate { get; set; }
    public DateTime? UsedDate { get; set; }
    public string CreatedByIp { get; set; } = string.Empty;

    public User User { get; set; } = null!;
}
