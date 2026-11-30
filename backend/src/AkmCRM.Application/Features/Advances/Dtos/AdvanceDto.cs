using System.Linq.Expressions;

namespace AkmCRM.Application.Features.Advances;

public class AdvanceDto
{
    public int Id { get; set; }
    public int RequestUserId { get; set; }
    public string RequestUserFullName { get; set; } = "";
    public DateTime RequestDate { get; set; }
    public decimal Amount { get; set; }
    public string Explanation { get; set; } = "";
    public string? ResponseUserFullName { get; set; }
    public DateTime? ResponseDate { get; set; }
    public string? ResponseMessage { get; set; }
    public bool? Status { get; set; }

    /// <summary>Kaydın sürümü; düzenleme ve karar isteklerinde geri gönderilir.</summary>
    public DateTime? Version { get; set; }

    internal static readonly Expression<Func<Advance, AdvanceDto>> Projection = x => new AdvanceDto
    {
        Id = x.Id,
        RequestUserId = x.RequestUserId,
        RequestUserFullName = x.RequestUser.FullName,
        RequestDate = x.RequestDate,
        Amount = x.Amount,
        Explanation = x.Explanation,
        ResponseUserFullName = x.ResponseUser!.FullName,
        ResponseDate = x.ResponseDate,
        ResponseMessage = x.ResponseMessage,
        Status = x.Status,
        Version = x.UpdatedDate,
    };
}
