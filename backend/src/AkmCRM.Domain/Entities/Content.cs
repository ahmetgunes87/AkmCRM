using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

public class Announcement : Entity<int>
{
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Explanation { get; set; }
    public string? Image { get; set; }
    public int CreateUserId { get; set; }
    public int? UpdateUserId { get; set; }
    public bool Status { get; set; }

    public User CreateUser { get; set; } = null!;
    public User? UpdateUser { get; set; }
}

public class CollectionData : Entity<int>
{
    public byte DataType { get; set; }
    public int Year { get; set; }
    public byte Month { get; set; }
    public string Image { get; set; } = string.Empty;
    public int CreateUserId { get; set; }

    public User CreateUser { get; set; } = null!;
}

public class EmployeeOfTheMonth : Entity<int>
{
    public int UserId { get; set; }
    public int Year { get; set; }
    public byte Month { get; set; }
    public string Image { get; set; } = string.Empty;
    public int CreateUserId { get; set; }

    public User User { get; set; } = null!;
    public User CreateUser { get; set; } = null!;
}

public class Log : Entity<long>
{
    /// <summary>Boşsa hareket kayıtlı bir kullanıcıya ait değildir (bilinmeyen e-postayla giriş denemesi).</summary>
    public int? UserId { get; set; }
    public string Ip { get; set; } = string.Empty;
    public string Operation { get; set; } = string.Empty;
    public string Module { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public DateTime Date { get; set; }

    public User? User { get; set; }
}
