using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

/// <summary>Birincil anahtar (Id) UserId kolonuna eşlenir.</summary>
public class UserDetail : Entity<int>
{
    public string IdentityNumber { get; set; } = string.Empty;
    public string School { get; set; } = string.Empty;
    public string Job { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public byte Experience { get; set; }
    public string Phone { get; set; } = string.Empty;
    public string Iban { get; set; } = string.Empty;
    public decimal Salary { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime StartDateOfWork { get; set; }
    public DateTime? EndDateOfWork { get; set; }
    public int? UpdateUserId { get; set; }

    public User User { get; set; } = null!;
}
