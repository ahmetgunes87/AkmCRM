using AkmCRM.Application.Features.Permissions;

namespace AkmCRM.Application.Features.Costs;

/// <summary>Kullanıcı onaylanmamış masrafını düzenler. Reddedilmiş masraf yeniden onaya gönderilir.</summary>
public class UpdateMyCostCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public DateTime? Version { get; set; }
    public int CostType { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int Vat { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal Amount { get; set; }
    public string Explanation { get; set; } = string.Empty;

    /// <summary>Boş bırakılırsa mevcut fiş korunur.</summary>
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [MyCostsOperationClaims.Update];

    public class Validator : AbstractValidator<UpdateMyCostCommand>
    {
        public Validator()
        {
            RuleFor(x => x.CostType).Must(x => Enum.IsDefined((EnumItem.CostType)x)).WithMessage("'Masraf Tipi' Seçiniz.");
            RuleFor(x => x.InvoiceNumber).NotEmpty().Length(1, 30);
            RuleFor(x => x.InvoiceDate).NotEmpty();
            RuleFor(x => x.Vat).Must(x => Enum.IsDefined((EnumItem.VatRate)x)).WithMessage("'Kdv Oranı' Seçiniz.");
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Explanation).NotEmpty().Length(3, 250);
        }
    }

    public class Handler(ICostRepository costs, IFileStorage storage, ICurrentUser currentUser, RequestNotifier notifier, IAuditLogger audit, AuditLabels labels)
        : IRequestHandler<UpdateMyCostCommand>
    {
        public async Task Handle(UpdateMyCostCommand request, CancellationToken cancellationToken)
        {
            Cost cost = (await costs.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Masraf");
            Guard.OwnerCanEdit(cost.RequestUserId == currentUser.Id, cost.Status);
            Guard.SameVersion(cost.UpdatedDate, request.Version);

            string folder = $"{StorageFolders.Costs}/{currentUser.Id}";
            string? oldImage = null;
            if (request.Image is not null)
            {
                oldImage = cost.Image;
                cost.Image = await storage.SaveImageAsync(request.Image, folder, 1600, 1600, cancellationToken);
            }
            bool resubmitted = cost.Status == false;
            cost.CostType = request.CostType;
            cost.InvoiceNumber = request.InvoiceNumber;
            cost.InvoiceDate = request.InvoiceDate;
            cost.Vat = request.Vat;
            cost.Amount = request.Amount;
            cost.Explanation = request.Explanation;
            if (resubmitted)
            {
                cost.Status = null;
                cost.RequestDate = Clock.Today;
                cost.ResponseUserId = null;
                cost.ResponseDate = null;
            }
            await costs.UpdateAsync(cost, cancellationToken);
            storage.Delete(folder, oldImage);
            await audit.AddAsync(LogOperations.Update, LogModules.Costs, $"adlı kullanıcı masrafını {await labels.ForAsync(cost, cancellationToken)} güncelledi.", cancellationToken: cancellationToken);
            if (resubmitted)
                await notifier.CreatedAsync(NotificationType.CostRequested, cost.Id, PersonnelCostsOperationClaims.Update, currentUser.Id, "masraf talebi", "/personnel/costs", cancellationToken);
        }
    }
}
