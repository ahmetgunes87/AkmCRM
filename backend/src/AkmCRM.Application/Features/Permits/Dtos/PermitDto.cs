using System.Linq.Expressions;

namespace AkmCRM.Application.Features.Permits;

public class PermitDto
{
    public int Id { get; set; }
    public int PermitType { get; set; }
    public string? Image { get; set; }
    public int RequestUserId { get; set; }
    public string RequestUserFullName { get; set; } = "";
    public DateTime RequestDate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? RequestMessage { get; set; }
    public string? ResponseUserFullName { get; set; }
    public DateTime? ResponseDate { get; set; }
    public DateTime? TaskDate { get; set; }
    public string? ResponseMessage { get; set; }
    public bool? Status { get; set; }

    /// <summary>Kaydın sürümü; düzenleme ve karar isteklerinde geri gönderilir.</summary>
    public DateTime? Version { get; set; }

    internal static readonly Expression<Func<Permit, PermitDto>> Projection = x => new PermitDto
    {
        Id = x.Id,
        PermitType = x.PermitType,
        Image = x.Image,
        RequestUserId = x.RequestUserId,
        RequestUserFullName = x.RequestUser.FullName,
        RequestDate = x.RequestDate,
        StartDate = x.StartDate,
        EndDate = x.EndDate,
        RequestMessage = x.RequestMessage,
        ResponseUserFullName = x.ResponseUser!.FullName,
        ResponseDate = x.ResponseDate,
        TaskDate = x.TaskDate,
        ResponseMessage = x.ResponseMessage,
        Status = x.Status,
        Version = x.UpdatedDate,
    };
}
