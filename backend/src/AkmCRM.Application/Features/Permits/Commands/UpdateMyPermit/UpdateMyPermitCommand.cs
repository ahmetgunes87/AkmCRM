using AkmCRM.Application.Features.Permissions;

namespace AkmCRM.Application.Features.Permits;

/// <summary>Kullanıcı onaylanmamış izin talebini düzenler. Reddedilmiş talep yeniden onaya gönderilir.</summary>
public class UpdateMyPermitCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public DateTime? Version { get; set; }
    public int PermitType { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public string? RequestMessage { get; set; }

    /// <summary>Boş bırakılırsa mevcut rapor korunur.</summary>
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [MyPermitsOperationClaims.Update];

    public class Validator : AbstractValidator<UpdateMyPermitCommand>
    {
        public Validator()
        {
            RuleFor(x => x.PermitType).Must(x => Enum.IsDefined((EnumItem.PermitType)x)).WithMessage("'İzin Tipi' Seçiniz.");
            RuleFor(x => x.StartDate).NotEmpty();
            RuleFor(x => x.EndDate).NotEmpty();
            RuleFor(x => x.RequestMessage).MaximumLength(1000);
        }
    }

    public class Handler(
        IPermitRepository permits,
        PermitBusinessRules rules,
        IFileStorage storage,
        ICurrentUser currentUser,
        RequestNotifier notifier,
        IAuditLogger audit,
        AuditLabels labels
    ) : IRequestHandler<UpdateMyPermitCommand>
    {
        public async Task Handle(UpdateMyPermitCommand request, CancellationToken cancellationToken)
        {
            Permit permit = (await permits.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("İzin");
            Guard.OwnerCanEdit(permit.RequestUserId == currentUser.Id, permit.Status);
            Guard.SameVersion(permit.UpdatedDate, request.Version);

            EnumItem.PermitType type = (EnumItem.PermitType)request.PermitType;
            PermitBusinessRules.DatesMustBeValid(request.StartDate, request.EndDate);
            PermitBusinessRules.DurationMustBeAllowed(type, request.StartDate, request.EndDate);
            if (type == EnumItem.PermitType.YillikIzin)
                PermitBusinessRules.AnnualLeaveMustBeEnough(
                    await rules.GetRemainingAnnualLeaveDays(currentUser.Id, cancellationToken),
                    PermitBusinessRules.TotalDays(request.StartDate, request.EndDate)
                );

            string folder = $"{StorageFolders.Reports}/{currentUser.Id}";
            string? oldImage = permit.Image;
            if (type != EnumItem.PermitType.Raporlu)
                permit.Image = null;
            else if (request.Image is not null)
                permit.Image = await storage.SaveDocumentAsync(request.Image, folder, cancellationToken);
            else if (string.IsNullOrEmpty(permit.Image))
                throw new BusinessException("Rapor dosyasını yükleyiniz.");

            bool resubmitted = permit.Status == false;
            permit.PermitType = request.PermitType;
            permit.StartDate = request.StartDate;
            permit.EndDate = request.EndDate;
            permit.RequestMessage = request.RequestMessage;
            if (resubmitted)
            {
                permit.Status = null;
                permit.RequestDate = Clock.Now;
                permit.ResponseUserId = null;
                permit.ResponseDate = null;
                permit.ResponseMessage = null;
                permit.TaskDate = null;
            }
            await permits.UpdateAsync(permit, cancellationToken);
            if (oldImage != permit.Image)
                storage.Delete(folder, oldImage);
            await audit.AddAsync(LogOperations.Update, LogModules.Permits, $"adlı kullanıcı izin talebini {await labels.ForAsync(permit, cancellationToken)} güncelledi.", cancellationToken: cancellationToken);
            if (resubmitted)
                await notifier.CreatedAsync(NotificationType.PermitRequested, permit.Id, PersonnelPermitsOperationClaims.Update, currentUser.Id, "izin talebi", "/personnel/permits", cancellationToken);
        }
    }
}
