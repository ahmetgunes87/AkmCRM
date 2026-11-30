using System.Linq.Expressions;

namespace AkmCRM.Application.Features.Costs;

public class CostDto
{
    public int Id { get; set; }
    public int CostType { get; set; }
    public int RequestUserId { get; set; }
    public string RequestUserFullName { get; set; } = "";
    public string Image { get; set; } = "";
    public DateTime RequestDate { get; set; }
    public string InvoiceNumber { get; set; } = "";
    public int Vat { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal Amount { get; set; }
    public string Explanation { get; set; } = "";
    public string? ResponseUserFullName { get; set; }
    public DateTime? ResponseDate { get; set; }
    public bool? Status { get; set; }

    /// <summary>Kaydın sürümü; düzenleme ve karar isteklerinde geri gönderilir.</summary>
    public DateTime? Version { get; set; }

    internal static readonly Expression<Func<Cost, CostDto>> Projection = x => new CostDto
    {
        Id = x.Id,
        CostType = x.CostType,
        RequestUserId = x.RequestUserId,
        RequestUserFullName = x.RequestUser.FullName,
        Image = x.Image,
        RequestDate = x.RequestDate,
        InvoiceNumber = x.InvoiceNumber,
        Vat = x.Vat,
        InvoiceDate = x.InvoiceDate,
        Amount = x.Amount,
        Explanation = x.Explanation,
        ResponseUserFullName = x.ResponseUser!.FullName,
        ResponseDate = x.ResponseDate,
        Status = x.Status,
        Version = x.UpdatedDate,
    };
}
