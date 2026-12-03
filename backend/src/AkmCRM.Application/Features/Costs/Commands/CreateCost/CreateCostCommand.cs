using AkmCRM.Application.Features.Permissions;
namespace AkmCRM.Application.Features.Costs;

public class CreateCostCommand : IRequest<int>, ISecuredRequest
{
    public int CostType { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public int Vat { get; set; }
    public DateTime InvoiceDate { get; set; }
    public decimal Amount { get; set; }
    public string Explanation { get; set; } = string.Empty;
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [MyCostsOperationClaims.Create];

    public class Validator : AbstractValidator<CreateCostCommand>
    {
        public Validator()
        {
            RuleFor(x => x.CostType).Must(x => Enum.IsDefined((EnumItem.CostType)x)).WithMessage("'Masraf Tipi' Seçiniz.");
            RuleFor(x => x.InvoiceNumber).NotEmpty().Length(1, 30);
            RuleFor(x => x.Image).NotNull().WithMessage("'Fatura / Fiş Resmi' yükleyiniz.");
            RuleFor(x => x.InvoiceDate).NotEmpty();
            RuleFor(x => x.Vat).Must(x => Enum.IsDefined((EnumItem.VatRate)x)).WithMessage("'Kdv Oranı' Seçiniz.");
            RuleFor(x => x.Amount).GreaterThan(0);
            RuleFor(x => x.Explanation).NotEmpty().Length(3, 250);
        }
    }

    public class Handler(ICostRepository costs, IFileStorage storage, ICurrentUser currentUser, RequestNotifier notifier, IAuditLogger audit, AuditLabels labels)
        : IRequestHandler<CreateCostCommand, int>
    {
        public async Task<int> Handle(CreateCostCommand request, CancellationToken cancellationToken)
        {
            string folder = $"{StorageFolders.Costs}/{currentUser.Id}";
            Cost cost = new()
            {
                CostType = request.CostType,
                RequestUserId = currentUser.Id,
                RequestDate = Clock.Today,
                InvoiceNumber = request.InvoiceNumber,
                InvoiceDate = request.InvoiceDate,
                Vat = request.Vat,
                Amount = request.Amount,
                Explanation = request.Explanation,
                Image = await storage.SaveImageAsync(request.Image!, folder, 1600, 1600, cancellationToken),
            };
            await costs.AddAsync(cost, cancellationToken);
            await audit.AddAsync(LogOperations.Create, LogModules.Costs, $"adlı kullanıcı tarafından masraf {await labels.ForAsync(cost, cancellationToken)} eklendi.", cancellationToken: cancellationToken);
            await notifier.CreatedAsync(NotificationType.CostRequested, cost.Id, PersonnelCostsOperationClaims.Update, currentUser.Id, "masraf talebi", "/personnel/costs", cancellationToken);
            return cost.Id;
        }
    }
}
