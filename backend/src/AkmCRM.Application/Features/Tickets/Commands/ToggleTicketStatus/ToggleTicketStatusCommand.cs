namespace AkmCRM.Application.Features.Tickets;

public class ToggleTicketStatusCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [TicketsOperationClaims.Update, AllTicketsOperationClaims.Update];

    public class Handler(ITicketRepository tickets, TicketBusinessRules rules) : IRequestHandler<ToggleTicketStatusCommand>
    {
        public async Task Handle(ToggleTicketStatusCommand request, CancellationToken cancellationToken)
        {
            Ticket ticket = (await tickets.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Destek talebi");
            rules.CurrentUserIsOwnerOrHas(ticket, AllTicketsOperationClaims.Update);
            ticket.Status = (byte)(ticket.Status == (byte)EnumItem.TicketStatus.Acik ? EnumItem.TicketStatus.Tamamlandi : EnumItem.TicketStatus.Acik);
            await tickets.UpdateAsync(ticket, cancellationToken);
        }
    }
}
