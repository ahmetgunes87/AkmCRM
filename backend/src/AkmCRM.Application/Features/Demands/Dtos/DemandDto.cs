using System.Linq.Expressions;

namespace AkmCRM.Application.Features.Demands;

public class DemandDto
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = "";
    public int RequestUserId { get; set; }
    public string RequestUserFullName { get; set; } = "";
    public DateTime RequestDate { get; set; }
    public int Amount { get; set; }
    public string Explanation { get; set; } = "";
    public string? ResponseUserFullName { get; set; }
    public string? ResponseMessage { get; set; }
    public DateTime? ResponseDate { get; set; }
    public bool? Status { get; set; }

    /// <summary>Kaydın sürümü; düzenleme ve karar isteklerinde geri gönderilir.</summary>
    public DateTime? Version { get; set; }

    internal static readonly Expression<Func<Demand, DemandDto>> Projection = x => new DemandDto
    {
        Id = x.Id,
        ProductId = x.ProductId,
        ProductName = x.Product.ProductName,
        RequestUserId = x.RequestUserId,
        RequestUserFullName = x.RequestUser.FullName,
        RequestDate = x.RequestDate,
        Amount = x.Amount,
        Explanation = x.Explanation,
        ResponseUserFullName = x.ResponseUser!.FullName,
        ResponseMessage = x.ResponseMessage,
        ResponseDate = x.ResponseDate,
        Status = x.Status,
        Version = x.UpdatedDate,
    };
}
