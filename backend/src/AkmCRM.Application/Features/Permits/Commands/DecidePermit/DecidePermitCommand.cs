using AkmCRM.Application.Features.Permissions;
namespace AkmCRM.Application.Features.Permits;

public class DecidePermitCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public DateTime? Version { get; set; }
    public int PermitType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public DateTime? TaskDate { get; set; }
    public string? ResponseMessage { get; set; }
    public bool? Status { get; set; }
    string[] ISecuredRequest.Roles => [PersonnelPermitsOperationClaims.Update];

    public class Validator : AbstractValidator<DecidePermitCommand>
    {
        public Validator()
        {
            RuleFor(x => x.PermitType).Must(x => Enum.IsDefined((EnumItem.PermitType)x)).WithMessage("'İzin Tipi' Seçiniz.");
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).NotEmpty();
            RuleFor(x => x.ResponseMessage).MaximumLength(1000);
        }
    }

    public class Handler(IPermitRepository permits, ICurrentUser currentUser, RequestNotifier notifier, NotificationService notifications, IAuditLogger audit, AuditLabels labels) : IRequestHandler<DecidePermitCommand>
    {
        public async Task Handle(DecidePermitCommand request, CancellationToken cancellationToken)
        {
            Permit permit = (await permits.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("İzin");
            if (permit.Status == true)
                throw new BusinessException("Onaylanmış izin düzenlenemez.");
            Guard.SameVersion(permit.UpdatedDate, request.Version);
            PermitBusinessRules.DatesMustBeValid(request.StartDate, request.EndDate);
            permit.PermitType = request.PermitType;
            permit.StartDate = request.StartDate;
            permit.EndDate = request.EndDate;
            permit.TaskDate = request.TaskDate;
            permit.ResponseMessage = request.ResponseMessage;
            bool? previous = permit.Status;
            permit.Status = request.Status;
            permit.ResponseUserId = currentUser.Id;
            permit.ResponseDate = Clock.Now;
            await permits.UpdateAsync(permit, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Permits, $"adlı kullanıcı tarafından izin {await labels.ForAsync(permit, cancellationToken)} düzenlendi.", cancellationToken: cancellationToken);
            await notifications.PermitDecidedAsync(permit, previous, cancellationToken);
            await notifier.DecidedAsync(permit.RequestUserId, permit.Status, "izin talebi", "/permits", cancellationToken);
        }
    }
}
