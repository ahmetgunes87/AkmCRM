namespace AkmCRM.Application.Features.Costs;

public class GetPersonnelCostsQuery : CostFilterQuery, IRequest<GetListResponse<CostDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PersonnelCostsOperationClaims.Read];

    public class Handler(ICostRepository costs) : IRequestHandler<GetPersonnelCostsQuery, GetListResponse<CostDto>>
    {
        public Task<GetListResponse<CostDto>> Handle(GetPersonnelCostsQuery request, CancellationToken cancellationToken) =>
            request.Apply(costs.Query()).ToListResponseAsync(request, cancellationToken);
    }
}
