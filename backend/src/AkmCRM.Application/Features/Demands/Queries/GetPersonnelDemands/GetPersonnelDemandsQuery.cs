namespace AkmCRM.Application.Features.Demands;

public class GetPersonnelDemandsQuery : DemandFilterQuery, IRequest<GetListResponse<DemandDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PersonnelDemandsOperationClaims.Read];

    public class Handler(IDemandRepository demands) : IRequestHandler<GetPersonnelDemandsQuery, GetListResponse<DemandDto>>
    {
        public Task<GetListResponse<DemandDto>> Handle(GetPersonnelDemandsQuery request, CancellationToken cancellationToken) =>
            request.Apply(demands.Query()).ToListResponseAsync(request, cancellationToken);
    }
}
