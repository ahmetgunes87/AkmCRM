namespace AkmCRM.Application.Features.Costs;

public class GetMyCostsQuery : PagedQuery, IRequest<GetListResponse<CostDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [MyCostsOperationClaims.Read];

    public class Handler(ICostRepository costs, ICurrentUser currentUser) : IRequestHandler<GetMyCostsQuery, GetListResponse<CostDto>>
    {
        public Task<GetListResponse<CostDto>> Handle(GetMyCostsQuery request, CancellationToken cancellationToken) =>
            costs.Query().AsNoTracking().Where(x => x.RequestUserId == currentUser.Id)
                .Where(x => request.Search == null || x.Explanation.Contains(request.Search) || x.InvoiceNumber.Contains(request.Search))
                .OrderByDescending(x => x.Id).Select(CostDto.Projection)
                .ToListResponseAsync(request, cancellationToken);
    }
}
