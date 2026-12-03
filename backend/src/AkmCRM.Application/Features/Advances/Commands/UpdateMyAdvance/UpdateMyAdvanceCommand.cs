using AkmCRM.Application.Features.Permissions;

namespace AkmCRM.Application.Features.Advances;

/// <summary>Kullanıcı ödenmemiş avans talebini düzenler. Reddedilmiş talep, yeni talep kurallarıyla yeniden onaya gönderilir.</summary>
public class UpdateMyAdvanceCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public DateTime? Version { get; set; }
    public decimal Amount { get; set; }
    public string Explanation { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [MyAdvancesOperationClaims.Update];

    public class Validator : AbstractValidator<UpdateMyAdvanceCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Explanation).NotEmpty().Length(3, 50);
        }
    }

    public class Handler(IAdvanceRepository advances, AdvanceBusinessRules rules, ICurrentUser currentUser, RequestNotifier notifier, IAuditLogger audit, AuditLabels labels)
        : IRequestHandler<UpdateMyAdvanceCommand>
    {
        public async Task Handle(UpdateMyAdvanceCommand request, CancellationToken cancellationToken)
        {
            Advance advance = (await advances.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Avans");
            Guard.OwnerCanEdit(advance.RequestUserId == currentUser.Id, advance.Status);
            Guard.SameVersion(advance.UpdatedDate, request.Version);
            AdvanceSetting setting = await rules.GetSettingsAsync(cancellationToken);
            await rules.MustNotExceedSalaryLimit(currentUser.Id, request.Amount, setting.MaxSalaryPercent, cancellationToken);

            bool resubmitted = advance.Status == false;
            if (resubmitted)
            {
                DateTime now = Clock.Now;
                AdvanceBusinessRules.MustBeWithinRequestPeriod(now, setting.LastRequestDay);
                await rules.MustBeFirstRequestOfMonth(currentUser.Id, now, cancellationToken, exceptId: advance.Id);
                advance.Status = null;
                advance.RequestDate = now.Date;
                advance.ResponseUserId = null;
                advance.ResponseDate = null;
                advance.ResponseMessage = null;
            }
            advance.Amount = request.Amount;
            advance.Explanation = request.Explanation;
            await advances.UpdateAsync(advance, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Advances, $"adlı kullanıcı avans talebini {await labels.ForAsync(advance, cancellationToken)} güncelledi.", cancellationToken: cancellationToken);
            if (resubmitted)
                await notifier.CreatedAsync(NotificationType.AdvanceRequested, advance.Id, PersonnelAdvancesOperationClaims.Update, currentUser.Id, "avans talebi", "/personnel/advances", cancellationToken);
        }
    }
}
