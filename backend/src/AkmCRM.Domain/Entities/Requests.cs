using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

public class Advance : Entity<int>
{
    public int RequestUserId { get; set; }
    public DateTime RequestDate { get; set; }
    public decimal Amount { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public int? ResponseUserId { get; set; }
    public DateTime? ResponseDate { get; set; }
    public string? ResponseMessage { get; set; }
    public bool? Status { get; set; }

    public User RequestUser { get; set; } = null!;
    public User? ResponseUser { get; set; }
}

public class Cost : Entity<int>
{
    public int CostType { get; set; }
    public int RequestUserId { get; set; }
    public string Image { get; set; } = string.Empty;
    public DateTime RequestDate { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int Vat { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal Amount { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public int? ResponseUserId { get; set; }
    public DateTime? ResponseDate { get; set; }
    public bool? Status { get; set; }

    public User RequestUser { get; set; } = null!;
    public User? ResponseUser { get; set; }
}

public class Demand : Entity<int>
{
    public int ProductId { get; set; }
    public int RequestUserId { get; set; }
    public DateTime RequestDate { get; set; }
    public int Amount { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public int? ResponseUserId { get; set; }
    public string? ResponseMessage { get; set; }
    public DateTime? ResponseDate { get; set; }
    public bool? Status { get; set; }

    public User RequestUser { get; set; } = null!;
    public User? ResponseUser { get; set; }
    public Product Product { get; set; } = null!;
}

public class Permit : Entity<int>
{
    public int PermitType { get; set; }
    public string? Image { get; set; }
    public int RequestUserId { get; set; }
    public DateTime RequestDate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? RequestMessage { get; set; }
    public int? ResponseUserId { get; set; }
    public DateTime? ResponseDate { get; set; }
    public DateTime? TaskDate { get; set; }
    public string? ResponseMessage { get; set; }
    public bool? Status { get; set; }

    public User RequestUser { get; set; } = null!;
    public User? ResponseUser { get; set; }
}

public class Product : Entity<int>
{
    /// <summary>Stok takibi yapılmayan ürün (eski sistemde sabit Id).</summary>
    public const int StocklessProductId = 20;

    public string ProductName { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int Order { get; set; }
    public bool Status { get; set; }
}
