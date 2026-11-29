namespace AkmCRM.Application.Features.Advances;

public class GetMyAdvancesQuery : PagedQuery, IRequest<GetListResponse<AdvanceDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [MyAdvancesOperationClaims.Read];

    public class Handler(IAdvanceRepository advances, ICurrentUser currentUser) : IRequestHandler<GetMyAdvancesQuery, GetListResponse<AdvanceDto>>
    {
        public Task<GetListResponse<AdvanceDto>> Handle(GetMyAdvancesQuery request, CancellationToken cancellationToken) =>
            advances.Query().AsNoTracking().Where(x => x.RequestUserId == currentUser.Id)
                .Where(x => request.Search == null || x.Explanation.Contains(request.Search))
                .OrderByDescending(x => x.Id).Select(AdvanceDto.Projection)
                .ToListResponseAsync(request, cancellationToken);
    }
}
