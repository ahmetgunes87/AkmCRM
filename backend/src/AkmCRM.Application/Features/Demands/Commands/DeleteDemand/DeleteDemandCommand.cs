namespace AkmCRM.Application.Features.Demands;

public class DeleteDemandCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [MyDemandsOperationClaims.Delete, PersonnelDemandsOperationClaims.Delete];

    public class Handler(IDemandRepository demands, ICurrentUser currentUser, IAuditLogger audit, AuditLabels labels) : IRequestHandler<DeleteDemandCommand>
    {
        public async Task Handle(DeleteDemandCommand request, CancellationToken cancellationToken)
        {
            Demand demand = (await demands.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Talep");
            Guard.Authorize(
                currentUser.Has(PersonnelDemandsOperationClaims.Delete)
                || (demand.RequestUserId == currentUser.Id && demand.Status is null && currentUser.Has(MyDemandsOperationClaims.Delete))
            );
            await demands.DeleteAsync(demand, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Demands, $"adlı kullanıcı tarafından talep {await labels.ForAsync(demand, cancellationToken)} silindi.", cancellationToken: cancellationToken);
        }
    }
}
