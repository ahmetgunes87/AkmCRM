using AkmCRM.Application.Features.Permissions;
namespace AkmCRM.Application.Features.Advances;

public class DecideAdvanceCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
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

    public class Handler(IAdvanceRepository advances, ICurrentUser currentUser, RequestNotifier notifier, IAuditLogger audit) : IRequestHandler<DecideAdvanceCommand>
    {
        public async Task Handle(DecideAdvanceCommand request, CancellationToken cancellationToken)
        {
            Advance advance = (await advances.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Avans");
            if (advance.Status == true)
                throw new BusinessException("Ödenmiş avans düzenlenemez.");
            advance.Amount = request.Amount;
            advance.ResponseMessage = request.ResponseMessage;
            advance.Status = request.Status;
            advance.ResponseUserId = currentUser.Id;
            advance.ResponseDate = Clock.Now;
            await advances.UpdateAsync(advance, cancellationToken);
            await audit.AddAsync($"adlı kullanıcı tarafından avans #{advance.Id} düzenlendi.", cancellationToken: cancellationToken);
            await notifier.DecidedAsync(advance.RequestUserId, advance.Status, "avans talebi", "/advances", cancellationToken);
        }
    }
}
