namespace AkmCRM.Application.Features.Tickets;

public class AddTicketMessageCommand : IRequest<long>, ISecuredRequest
{
    public int TicketId { get; set; }
    public string Message { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [TicketsOperationClaims.Update, AllTicketsOperationClaims.Update];

    public class Validator : AbstractValidator<AddTicketMessageCommand>
    {
        public Validator() => RuleFor(x => x.Message).NotEmpty().MaximumLength(4000);
    }

    public class Handler(ITicketMessageRepository messages, TicketBusinessRules rules, ICurrentUser currentUser) : IRequestHandler<AddTicketMessageCommand, long>
    {
        public async Task<long> Handle(AddTicketMessageCommand request, CancellationToken cancellationToken)
        {
            Ticket ticket = await rules.CurrentUserIsParticipant(request.TicketId, AllTicketsOperationClaims.Update, cancellationToken);
            if (ticket.Status != (byte)EnumItem.TicketStatus.Acik)
                throw new BusinessException("Tamamlanmış destek talebine mesaj yazılamaz.");
            TicketMessage message = new()
            {
                TicketId = ticket.Id,
                UserId = currentUser.Id,
                Message = request.Message,
                MessageDate = Clock.Now,
            };
            await messages.AddAsync(message, cancellationToken);
            return message.Id;
        }
    }
}
