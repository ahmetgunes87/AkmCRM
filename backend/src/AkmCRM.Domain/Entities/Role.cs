using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

/// <summary>"Costs.Read" gibi tek bir modül işlemi.</summary>
public class OperationClaim : NArchitecture.Core.Security.Entities.OperationClaim<int>
{
    public OperationClaim() { }

    public OperationClaim(int id, string name)
        : base(id, name) { }
}

/// <summary>Standart yetki şablonu.</summary>
public class Role : Entity<int>
{
    public string Name { get; set; } = string.Empty;

    /// <summary>Roldekilerin neler yapabildiğinin kısa özeti; yetkileri etkilemez.</summary>
    public string Description { get; set; } = string.Empty;
    public ICollection<RoleOperationClaim> RoleOperationClaims { get; set; } = [];
    public ICollection<UserRole> UserRoles { get; set; } = [];
}

public class RoleOperationClaim : Entity<int>
{
    public int RoleId { get; set; }
    public int OperationClaimId { get; set; }

    public Role Role { get; set; } = null!;
    public OperationClaim OperationClaim { get; set; } = null!;
}

public class UserRole : Entity<int>
{
    public int RoleId { get; set; }
    public int UserId { get; set; }

    public Role Role { get; set; } = null!;
    public User User { get; set; } = null!;
}

/// <summary>Rol şablonundan farklılaşan, kullanıcıya özel yetki.</summary>
public class UserOperationClaim : NArchitecture.Core.Security.Entities.UserOperationClaim<int, int, int>
{
    /// <summary>true: şablona ek olarak verildi, false: şablondaki yetki kaldırıldı.</summary>
    public bool IsGranted { get; set; }

    public User User { get; set; } = null!;
    public OperationClaim OperationClaim { get; set; } = null!;
}

/// <summary>Token alanında ham değer değil SHA-256 özeti saklanır.</summary>
public class RefreshToken : NArchitecture.Core.Security.Entities.RefreshToken<Guid, int>
{
    /// <summary>"Beni hatırla": çerez tarayıcı kapandığında da kalır.</summary>
    public bool IsPersistent { get; set; }

    /// <summary>Oturum kimliği: girişte oluşur, token yenilendikçe yeni kayda taşınır. Erişim jetonunda "sid" olarak bulunur.</summary>
    public Guid SessionId { get; set; }

    /// <summary>Oturumun açıldığı an (Türkiye saati); yenilemelerde korunur.</summary>
    public DateTime? SessionStartedDate { get; set; }

    /// <summary>Tarayıcının User-Agent bilgisi (oturum listesinde cihaz adı için).</summary>
    public string? UserAgent { get; set; }
}
