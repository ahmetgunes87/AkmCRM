namespace AkmCRM.Application.Features.Advances;

public class GetAdvanceByIdQuery : IRequest<AdvanceDto>, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [MyAdvancesOperationClaims.Read, PersonnelAdvancesOperationClaims.Read];

    public class Handler(IAdvanceRepository advances, ICurrentUser currentUser) : IRequestHandler<GetAdvanceByIdQuery, AdvanceDto>
    {
        public async Task<AdvanceDto> Handle(GetAdvanceByIdQuery request, CancellationToken cancellationToken)
        {
            AdvanceDto dto = (await advances.Query().Where(x => x.Id == request.Id).Select(AdvanceDto.Projection).FirstOrDefaultAsync(cancellationToken)).EnsureFound("Avans");
            Guard.Authorize(
                currentUser.Has(PersonnelAdvancesOperationClaims.Read) || (dto.RequestUserId == currentUser.Id && currentUser.Has(MyAdvancesOperationClaims.Read))
            );
            return dto;
        }
    }
}
