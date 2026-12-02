namespace AkmCRM.Application.Features.Advances;

public class DeleteAdvanceCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [MyAdvancesOperationClaims.Delete, PersonnelAdvancesOperationClaims.Delete];

    public class Handler(IAdvanceRepository advances, ICurrentUser currentUser, IAuditLogger audit, AuditLabels labels) : IRequestHandler<DeleteAdvanceCommand>
    {
        public async Task Handle(DeleteAdvanceCommand request, CancellationToken cancellationToken)
        {
            Advance advance = (await advances.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Avans");
            Guard.Authorize(
                currentUser.Has(PersonnelAdvancesOperationClaims.Delete)
                || (advance.RequestUserId == currentUser.Id && advance.Status is null && currentUser.Has(MyAdvancesOperationClaims.Delete))
            );
            await advances.DeleteAsync(advance, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Advances, $"adlı kullanıcı tarafından avans {await labels.ForAsync(advance, cancellationToken)} silindi.", cancellationToken: cancellationToken);
        }
    }
}
