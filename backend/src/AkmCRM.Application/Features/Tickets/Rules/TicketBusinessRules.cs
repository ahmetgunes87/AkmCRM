namespace AkmCRM.Application.Features.Tickets;

public class TicketBusinessRules(ITicketRepository tickets, IUserRoleRepository userRoles, ICurrentUser currentUser) : BaseBusinessRules
{
    /// <summary>Talep sahibi, atanan kullanıcı, departman üyesi veya tüm destekler için yetkili.</summary>
    public async Task<Ticket> CurrentUserIsParticipant(int ticketId, string allClaim, CancellationToken cancellationToken)
    {
        Ticket ticket = (await tickets.GetAsync(x => x.Id == ticketId, cancellationToken: cancellationToken)).EnsureFound("Destek talebi");
        bool participant =
            currentUser.Has(allClaim)
            || ticket.RequestUserId == currentUser.Id
            || ticket.AppointedUserId == currentUser.Id
            || (ticket.RoleId is { } roleId
                && await userRoles.AnyAsync(x => x.UserId == currentUser.Id && x.RoleId == roleId, cancellationToken: cancellationToken));
        Guard.Authorize(participant);
        return ticket;
    }

    public void CurrentUserIsOwnerOrHas(Ticket ticket, string allClaim) =>
        Guard.Authorize(ticket.RequestUserId == currentUser.Id || currentUser.Has(allClaim));
}
