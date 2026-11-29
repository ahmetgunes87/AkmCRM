using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

public class Ticket : Entity<int>
{
    public int? RoleId { get; set; }
    public int? AppointedUserId { get; set; }
    public int RequestUserId { get; set; }
    public DateTime TicketDate { get; set; }
    public byte Priority { get; set; }
    public string Subject { get; set; } = string.Empty;
    public byte Status { get; set; }

    public Role? Role { get; set; }
    public User? AppointedUser { get; set; }
    public User RequestUser { get; set; } = null!;
    public ICollection<TicketMessage> TicketMessages { get; set; } = [];
}

public class TicketMessage : Entity<long>
{
    public int TicketId { get; set; }
    public int UserId { get; set; }
    public string Message { get; set; } = string.Empty;
    public DateTime MessageDate { get; set; }

    public Ticket Ticket { get; set; } = null!;
    public User User { get; set; } = null!;
}
