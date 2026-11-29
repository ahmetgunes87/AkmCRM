namespace AkmCRM.Application.Features.Permits;

public class GetPersonnelPermitsQuery : PermitFilterQuery, IRequest<GetListResponse<PermitDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PersonnelPermitsOperationClaims.Read];

    public class Handler(IPermitRepository permits) : IRequestHandler<GetPersonnelPermitsQuery, GetListResponse<PermitDto>>
    {
        public Task<GetListResponse<PermitDto>> Handle(GetPersonnelPermitsQuery request, CancellationToken cancellationToken) =>
            request.Apply(permits.Query()).ToListResponseAsync(request, cancellationToken);
    }
}
