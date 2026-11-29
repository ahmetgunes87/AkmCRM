namespace AkmCRM.Application.Features.Permits;

public class DeletePermitCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [MyPermitsOperationClaims.Delete, PersonnelPermitsOperationClaims.Delete];

    public class Handler(IPermitRepository permits, ICurrentUser currentUser, IAuditLogger audit) : IRequestHandler<DeletePermitCommand>
    {
        public async Task Handle(DeletePermitCommand request, CancellationToken cancellationToken)
        {
            Permit permit = (await permits.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("İzin");
            Guard.Authorize(
                currentUser.Has(PersonnelPermitsOperationClaims.Delete)
                || (permit.RequestUserId == currentUser.Id && permit.Status is null && currentUser.Has(MyPermitsOperationClaims.Delete))
            );
            await permits.DeleteAsync(permit, cancellationToken: cancellationToken);
            await audit.AddAsync($"adlı kullanıcı tarafından izin talebi #{permit.Id} silindi.", cancellationToken: cancellationToken);
        }
    }
}
