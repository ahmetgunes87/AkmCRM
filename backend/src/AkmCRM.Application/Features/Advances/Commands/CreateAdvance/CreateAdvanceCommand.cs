using AkmCRM.Application.Features.Permissions;
namespace AkmCRM.Application.Features.Advances;

public class CreateAdvanceCommand : IRequest<int>, ISecuredRequest
{
    public decimal Amount { get; set; }
    public string Explanation { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [MyAdvancesOperationClaims.Create];

    public class Validator : AbstractValidator<CreateAdvanceCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Explanation).NotEmpty().Length(3, 50);
        }
    }

    public class Handler(IAdvanceRepository advances, AdvanceBusinessRules rules, ICurrentUser currentUser, RequestNotifier notifier, IAuditLogger audit, AuditLabels labels)
        : IRequestHandler<CreateAdvanceCommand, int>
    {
        public async Task<int> Handle(CreateAdvanceCommand request, CancellationToken cancellationToken)
        {
            DateTime now = Clock.Now;
            AdvanceSetting setting = await rules.GetSettingsAsync(cancellationToken);
            AdvanceBusinessRules.MustBeWithinRequestPeriod(now, setting.LastRequestDay);
            await rules.MustNotExceedSalaryLimit(currentUser.Id, request.Amount, setting.MaxSalaryPercent, cancellationToken);
            await rules.MustBeFirstRequestOfMonth(currentUser.Id, now, cancellationToken);
            Advance advance = new()
            {
                RequestUserId = currentUser.Id,
                RequestDate = now.Date,
                Amount = request.Amount,
                Explanation = request.Explanation,
            };
            await advances.AddAsync(advance, cancellationToken);
            await audit.AddAsync(LogOperations.Create, LogModules.Advances, $"adlı kullanıcı tarafından avans {await labels.ForAsync(advance, cancellationToken)} talep edildi.", cancellationToken: cancellationToken);
            await notifier.CreatedAsync(NotificationType.AdvanceRequested, advance.Id, PersonnelAdvancesOperationClaims.Update, currentUser.Id, "avans talebi", "/personnel/advances", cancellationToken);
            return advance.Id;
        }
    }
}
