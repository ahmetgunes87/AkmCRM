namespace AkmCRM.Application.Features.Demands;

public class GetMyDemandsQuery : PagedQuery, IRequest<GetListResponse<DemandDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [MyDemandsOperationClaims.Read];

    public class Handler(IDemandRepository demands, ICurrentUser currentUser) : IRequestHandler<GetMyDemandsQuery, GetListResponse<DemandDto>>
    {
        public Task<GetListResponse<DemandDto>> Handle(GetMyDemandsQuery request, CancellationToken cancellationToken) =>
            demands.Query().AsNoTracking().Where(x => x.RequestUserId == currentUser.Id)
                .Where(x => request.Search == null || x.Explanation.Contains(request.Search) || x.Product.ProductName.Contains(request.Search))
                .OrderByDescending(x => x.Id).Select(DemandDto.Projection)
                .ToListResponseAsync(request, cancellationToken);
    }
}
