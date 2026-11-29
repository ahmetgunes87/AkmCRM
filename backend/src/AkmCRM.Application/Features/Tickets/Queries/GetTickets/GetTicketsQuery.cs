namespace AkmCRM.Application.Features.Tickets;

public class GetTicketsQuery : PagedQuery, IRequest<GetListResponse<TicketDto>>, ISecuredRequest
{
    public TicketScope Scope { get; set; }
    string[] ISecuredRequest.Roles => [TicketsOperationClaims.Read, AllTicketsOperationClaims.Read];

    public class Handler(ITicketRepository tickets, IUserRoleRepository userRoles, ICurrentUser currentUser) : IRequestHandler<GetTicketsQuery, GetListResponse<TicketDto>>
    {
        public Task<GetListResponse<TicketDto>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
        {
            int userId = currentUser.Id;
            IQueryable<Ticket> query = tickets.Query().AsNoTracking();
            switch (request.Scope)
            {
                case TicketScope.Appointed:
                    query = query.Where(x => x.AppointedUserId == userId);
                    break;
                case TicketScope.Department:
                    IQueryable<int> roleIds = userRoles.Query().Where(r => r.UserId == userId).Select(r => r.RoleId);
                    query = query.Where(x => x.RoleId != null && x.RequestUserId != userId && roleIds.Contains(x.RoleId.Value));
                    break;
                case TicketScope.All:
                    Guard.Authorize(currentUser.Has(AllTicketsOperationClaims.Read));
                    query = query.Where(x => x.RequestUserId != userId);
                    break;
                default:
                    query = query.Where(x => x.RequestUserId == userId);
                    break;
            }
            if (!string.IsNullOrWhiteSpace(request.Search))
                query = query.Where(x => x.Subject.Contains(request.Search) || x.RequestUser.FullName.Contains(request.Search));
            return query.OrderBy(x => x.Status).ThenByDescending(x => x.Id).Select(TicketDto.Projection).ToListResponseAsync(request, cancellationToken);
        }
    }
}
