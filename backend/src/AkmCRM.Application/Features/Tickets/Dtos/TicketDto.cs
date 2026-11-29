using System.Linq.Expressions;

namespace AkmCRM.Application.Features.Tickets;

public class TicketDto
{
    public int Id { get; set; }
    public int? RoleId { get; set; }
    public string? Department { get; set; }
    public int? AppointedUserId { get; set; }
    public string? AppointedUserFullName { get; set; }
    public int RequestUserId { get; set; }
    public string RequestUserFullName { get; set; } = "";
    public DateTime TicketDate { get; set; }
    public byte Priority { get; set; }
    public string Subject { get; set; } = "";
    public byte Status { get; set; }
    public int MessageCount { get; set; }

    /// <summary>Son mesajı yazan kullanıcı; talep sahibinden farklıysa talep yanıtlanmıştır.</summary>
    public int? LastMessageUserId { get; set; }

    internal static readonly Expression<Func<Ticket, TicketDto>> Projection = x => new TicketDto
    {
        Id = x.Id,
        RoleId = x.RoleId,
        Department = x.Role!.Name,
        AppointedUserId = x.AppointedUserId,
        AppointedUserFullName = x.AppointedUser!.FullName,
        RequestUserId = x.RequestUserId,
        RequestUserFullName = x.RequestUser.FullName,
        TicketDate = x.TicketDate,
        Priority = x.Priority,
        Subject = x.Subject,
        Status = x.Status,
        MessageCount = x.TicketMessages.Count,
        LastMessageUserId = x.TicketMessages.OrderByDescending(m => m.Id).Select(m => (int?)m.UserId).FirstOrDefault(),
    };
}
