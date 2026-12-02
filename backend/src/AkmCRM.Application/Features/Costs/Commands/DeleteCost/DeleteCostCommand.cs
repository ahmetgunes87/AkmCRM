namespace AkmCRM.Application.Features.Costs;

public class DeleteCostCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [MyCostsOperationClaims.Delete, PersonnelCostsOperationClaims.Delete];

    public class Handler(ICostRepository costs, ICurrentUser currentUser, IAuditLogger audit, AuditLabels labels) : IRequestHandler<DeleteCostCommand>
    {
        public async Task Handle(DeleteCostCommand request, CancellationToken cancellationToken)
        {
            Cost cost = (await costs.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Masraf");
            Guard.Authorize(
                currentUser.Has(PersonnelCostsOperationClaims.Delete)
                || (cost.RequestUserId == currentUser.Id && cost.Status is null && currentUser.Has(MyCostsOperationClaims.Delete))
            );
            await costs.DeleteAsync(cost, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Costs, $"adlı kullanıcı tarafından masraf {await labels.ForAsync(cost, cancellationToken)} silindi.", cancellationToken: cancellationToken);
        }
    }
}
