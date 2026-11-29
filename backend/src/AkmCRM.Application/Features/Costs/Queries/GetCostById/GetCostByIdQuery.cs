namespace AkmCRM.Application.Features.Costs;

public class GetCostByIdQuery : IRequest<CostDto>, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [MyCostsOperationClaims.Read, PersonnelCostsOperationClaims.Read];

    public class Handler(ICostRepository costs, ICurrentUser currentUser) : IRequestHandler<GetCostByIdQuery, CostDto>
    {
        public async Task<CostDto> Handle(GetCostByIdQuery request, CancellationToken cancellationToken)
        {
            CostDto dto = (await costs.Query().Where(x => x.Id == request.Id).Select(CostDto.Projection).FirstOrDefaultAsync(cancellationToken)).EnsureFound("Masraf");
            Guard.Authorize(
                currentUser.Has(PersonnelCostsOperationClaims.Read) || (dto.RequestUserId == currentUser.Id && currentUser.Has(MyCostsOperationClaims.Read))
            );
            return dto;
        }
    }
}
