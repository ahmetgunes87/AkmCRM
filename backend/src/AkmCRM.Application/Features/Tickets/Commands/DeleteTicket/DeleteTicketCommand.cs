namespace AkmCRM.Application.Features.Tickets;

public class DeleteTicketCommand : IRequest, ISecuredRequest, ITransactionalRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [TicketsOperationClaims.Delete, AllTicketsOperationClaims.Delete];

    public class Handler(ITicketRepository tickets, ITicketMessageRepository messages, TicketBusinessRules rules, NotificationService notifications, IAuditLogger audit)
        : IRequestHandler<DeleteTicketCommand>
    {
        public async Task Handle(DeleteTicketCommand request, CancellationToken cancellationToken)
        {
            Ticket ticket = (await tickets.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Destek talebi");
            rules.CurrentUserIsOwnerOrHas(ticket, AllTicketsOperationClaims.Delete);
            if (await messages.AnyAsync(x => x.TicketId == ticket.Id && x.UserId != ticket.RequestUserId, cancellationToken: cancellationToken))
                throw new BusinessException("Yanıtlanmış destek talebi silinemez.");
            List<TicketMessage> items = await messages.Query().Where(x => x.TicketId == ticket.Id).ToListAsync(cancellationToken);
            await messages.DeleteRangeAsync(items, cancellationToken: cancellationToken);
            await tickets.DeleteAsync(ticket, cancellationToken: cancellationToken);
            await notifications.WithdrawAsync(NotificationType.TicketAssigned, ticket.Id, cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Tickets, $"adlı kullanıcı tarafından #{ticket.Subject} konu başlıklı destek talebi silindi.", cancellationToken: cancellationToken);
        }
    }
}
