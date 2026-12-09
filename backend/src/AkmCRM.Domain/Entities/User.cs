namespace AkmCRM.Domain.Entities;

public class User : NArchitecture.Core.Security.Entities.User<int>
{
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public int? CreateUserId { get; set; }
    public int? UpdateUserId { get; set; }
    public bool IsActive { get; set; }

    /// <summary>Parolayı Admin belirledi (yeni hesap veya parola değişikliği): kullanıcı ilk girişte kendi parolasını belirlemeli.</summary>
    public bool MustChangePassword { get; set; }

    /// <summary>Son hatalı denemeden bu yana art arda yapılan hatalı giriş sayısı (kilitlenince sıfırlanır).</summary>
    public int FailedLoginCount { get; set; }

    public DateTime? LastFailedLoginDate { get; set; }

    /// <summary>Bu ana kadar (Türkiye saati) giriş yapılamaz.</summary>
    public DateTime? LockoutEndDate { get; set; }

    public UserDetail? UserDetail { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = [];
    public ICollection<UserOperationClaim> UserOperationClaims { get; set; } = [];
    public ICollection<PersonnelDocument> PersonnelDocuments { get; set; } = [];
}
