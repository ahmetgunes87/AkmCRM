namespace AkmCRM.Application.Features.Demands;

public class GetDemandByIdQuery : IRequest<DemandDto>, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [MyDemandsOperationClaims.Read, PersonnelDemandsOperationClaims.Read];

    public class Handler(IDemandRepository demands, ICurrentUser currentUser) : IRequestHandler<GetDemandByIdQuery, DemandDto>
    {
        public async Task<DemandDto> Handle(GetDemandByIdQuery request, CancellationToken cancellationToken)
        {
            DemandDto dto = (await demands.Query().Where(x => x.Id == request.Id).Select(DemandDto.Projection).FirstOrDefaultAsync(cancellationToken)).EnsureFound("Talep");
            Guard.Authorize(
                currentUser.Has(PersonnelDemandsOperationClaims.Read) || (dto.RequestUserId == currentUser.Id && currentUser.Has(MyDemandsOperationClaims.Read))
            );
            return dto;
        }
    }
}
