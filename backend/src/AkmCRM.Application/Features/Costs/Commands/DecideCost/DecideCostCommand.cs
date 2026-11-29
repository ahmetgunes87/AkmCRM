using AkmCRM.Application.Features.Permissions;
namespace AkmCRM.Application.Features.Costs;

public class DecideCostCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public bool? Status { get; set; }
    string[] ISecuredRequest.Roles => [PersonnelCostsOperationClaims.Update];

    public class Handler(ICostRepository costs, ICurrentUser currentUser, RequestNotifier notifier, IAuditLogger audit) : IRequestHandler<DecideCostCommand>
    {
        public async Task Handle(DecideCostCommand request, CancellationToken cancellationToken)
        {
            Cost cost = (await costs.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Masraf");
            if (cost.Status == true)
                throw new BusinessException("Onaylanmış masraf düzenlenemez.");
            cost.Status = request.Status;
            cost.ResponseUserId = currentUser.Id;
            cost.ResponseDate = Clock.Now;
            await costs.UpdateAsync(cost, cancellationToken);
            await audit.AddAsync($"adlı kullanıcı tarafından masraf #{cost.Id} düzenlendi.", cancellationToken: cancellationToken);
            await notifier.DecidedAsync(cost.RequestUserId, cost.Status, "masraf talebi", "/costs", cancellationToken);
        }
    }
}
