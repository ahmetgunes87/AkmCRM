namespace AkmCRM.Application.Features.Permits;

public class GetPermitByIdQuery : IRequest<PermitDto>, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [MyPermitsOperationClaims.Read, PersonnelPermitsOperationClaims.Read];

    public class Handler(IPermitRepository permits, ICurrentUser currentUser) : IRequestHandler<GetPermitByIdQuery, PermitDto>
    {
        public async Task<PermitDto> Handle(GetPermitByIdQuery request, CancellationToken cancellationToken)
        {
            PermitDto dto = (await permits.Query().Where(x => x.Id == request.Id).Select(PermitDto.Projection).FirstOrDefaultAsync(cancellationToken)).EnsureFound("İzin");
            Guard.Authorize(
                currentUser.Has(PersonnelPermitsOperationClaims.Read) || (dto.RequestUserId == currentUser.Id && currentUser.Has(MyPermitsOperationClaims.Read))
            );
            return dto;
        }
    }
}
