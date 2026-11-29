namespace AkmCRM.Application.Features.Tickets;

public class GetTicketByIdQuery : IRequest<TicketDetailDto>, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [TicketsOperationClaims.Read, AllTicketsOperationClaims.Read];

    public class Handler(ITicketRepository tickets, ITicketMessageRepository messages, TicketBusinessRules rules) : IRequestHandler<GetTicketByIdQuery, TicketDetailDto>
    {
        public async Task<TicketDetailDto> Handle(GetTicketByIdQuery request, CancellationToken cancellationToken)
        {
            await rules.CurrentUserIsParticipant(request.Id, AllTicketsOperationClaims.Read, cancellationToken);
            TicketDto ticket = await tickets.Query().Where(x => x.Id == request.Id).Select(TicketDto.Projection).FirstAsync(cancellationToken);
            List<TicketMessageDto> items = await messages.Query().Where(x => x.TicketId == request.Id).OrderBy(x => x.Id)
                .Select(x => new TicketMessageDto(x.Id, x.UserId, x.User.FullName, x.User.ProfilePhoto, x.Message, x.MessageDate))
                .ToListAsync(cancellationToken);
            return new TicketDetailDto(ticket, items);
        }
    }
}
