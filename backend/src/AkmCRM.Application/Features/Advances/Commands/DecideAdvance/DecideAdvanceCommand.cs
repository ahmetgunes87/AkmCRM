using AkmCRM.Application.Features.Permissions;
namespace AkmCRM.Application.Features.Advances;

public class DecideAdvanceCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public DateTime? Version { get; set; }
    public decimal Amount { get; set; }
    public string? ResponseMessage { get; set; }
    public bool? Status { get; set; }
    string[] ISecuredRequest.Roles => [PersonnelAdvancesOperationClaims.Update];

    public class Validator : AbstractValidator<DecideAdvanceCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.ResponseMessage).MaximumLength(1000);
        }
    }

    public class Handler(IAdvanceRepository advances, ICurrentUser currentUser, RequestNotifier notifier, NotificationService notifications, IAuditLogger audit, AuditLabels labels) : IRequestHandler<DecideAdvanceCommand>
    {
        public async Task Handle(DecideAdvanceCommand request, CancellationToken cancellationToken)
        {
            Advance advance = (await advances.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Avans");
            if (advance.Status == true)
                throw new BusinessException("Ödenmiş avans düzenlenemez.");
            Guard.SameVersion(advance.UpdatedDate, request.Version);
            advance.Amount = request.Amount;
            advance.ResponseMessage = request.ResponseMessage;
            bool? previous = advance.Status;
            advance.Status = request.Status;
            advance.ResponseUserId = currentUser.Id;
            advance.ResponseDate = Clock.Now;
            await advances.UpdateAsync(advance, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Advances, $"adlı kullanıcı tarafından avans {await labels.ForAsync(advance, cancellationToken)} düzenlendi.", cancellationToken: cancellationToken);
            await notifications.AdvanceDecidedAsync(advance, previous, cancellationToken);
            await notifier.DecidedAsync(advance.RequestUserId, advance.Status, "avans talebi", "/advances", cancellationToken);
        }
    }
}
