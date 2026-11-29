namespace AkmCRM.Application.Features.Permits;

public class GetMyPermitsQuery : PagedQuery, IRequest<GetListResponse<PermitDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [MyPermitsOperationClaims.Read];

    public class Handler(IPermitRepository permits, ICurrentUser currentUser) : IRequestHandler<GetMyPermitsQuery, GetListResponse<PermitDto>>
    {
        public Task<GetListResponse<PermitDto>> Handle(GetMyPermitsQuery request, CancellationToken cancellationToken) =>
            permits.Query().AsNoTracking().Where(x => x.RequestUserId == currentUser.Id)
                .Where(x => request.Search == null || x.RequestMessage!.Contains(request.Search))
                .OrderByDescending(x => x.Id).Select(PermitDto.Projection)
                .ToListResponseAsync(request, cancellationToken);
    }
}
