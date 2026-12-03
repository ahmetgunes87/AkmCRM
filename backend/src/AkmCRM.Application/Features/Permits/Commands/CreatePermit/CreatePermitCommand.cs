using AkmCRM.Application.Features.Permissions;
namespace AkmCRM.Application.Features.Permits;

public class CreatePermitCommand : IRequest<int>, ISecuredRequest
{
    public int PermitType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? RequestMessage { get; set; }
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [MyPermitsOperationClaims.Create];

    public class Validator : AbstractValidator<CreatePermitCommand>
    {
        public Validator()
        {
            RuleFor(x => x.PermitType).Must(x => Enum.IsDefined((EnumItem.PermitType)x)).WithMessage("'İzin Tipi' Seçiniz.");
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).NotEmpty();
            RuleFor(x => x.RequestMessage).MaximumLength(1000);
            RuleFor(x => x.Image).NotNull().When(x => x.PermitType == (int)EnumItem.PermitType.Raporlu).WithMessage("Rapor dosyasını yükleyiniz.");
        }
    }

    public class Handler(IPermitRepository permits, PermitBusinessRules rules, IFileStorage storage, ICurrentUser currentUser, RequestNotifier notifier, IAuditLogger audit, AuditLabels labels)
        : IRequestHandler<CreatePermitCommand, int>
    {
        public async Task<int> Handle(CreatePermitCommand request, CancellationToken cancellationToken)
        {
            EnumItem.PermitType type = (EnumItem.PermitType)request.PermitType;
            PermitBusinessRules.DatesMustBeValid(request.StartDate, request.EndDate);
            PermitBusinessRules.DurationMustBeAllowed(type, request.StartDate, request.EndDate);
            if (type == EnumItem.PermitType.YillikIzin)
                PermitBusinessRules.AnnualLeaveMustBeEnough(
                    await rules.GetRemainingAnnualLeaveDays(currentUser.Id, cancellationToken),
                    PermitBusinessRules.TotalDays(request.StartDate, request.EndDate)
                );

            Permit permit = new()
            {
                PermitType = request.PermitType,
                RequestUserId = currentUser.Id,
                RequestDate = Clock.Now,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                RequestMessage = request.RequestMessage,
            };
            if (type == EnumItem.PermitType.Raporlu)
                permit.Image = await storage.SaveDocumentAsync(request.Image!, $"{StorageFolders.Reports}/{currentUser.Id}", cancellationToken);
            await permits.AddAsync(permit, cancellationToken);
            await audit.AddAsync(LogOperations.Create, LogModules.Permits, $"adlı kullanıcı tarafından izin {await labels.ForAsync(permit, cancellationToken)} talep edildi.", cancellationToken: cancellationToken);
            await notifier.CreatedAsync(NotificationType.PermitRequested, permit.Id, PersonnelPermitsOperationClaims.Update, currentUser.Id, "izin talebi", "/personnel/permits", cancellationToken);
            return permit.Id;
        }
    }
}
