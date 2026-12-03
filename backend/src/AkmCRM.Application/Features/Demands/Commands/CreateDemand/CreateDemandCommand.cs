using AkmCRM.Application.Features.Permissions;
namespace AkmCRM.Application.Features.Demands;

public class CreateDemandCommand : IRequest<int>, ISecuredRequest
{
    public int ProductId { get; set; }
    public int Amount { get; set; }
    public string Explanation { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [MyDemandsOperationClaims.Create];

    public class Validator : AbstractValidator<CreateDemandCommand>
    {
        public Validator()
        {
            RuleFor(x => x.ProductId).NotEmpty().WithMessage("'Ürün' Seçiniz.");
            RuleFor(x => x.Amount).InclusiveBetween(1, 99999);
            RuleFor(x => x.Explanation).NotEmpty().Length(3, 250);
        }
    }

    public class Handler(IDemandRepository demands, IProductRepository products, ICurrentUser currentUser, RequestNotifier notifier, IAuditLogger audit, AuditLabels labels)
        : IRequestHandler<CreateDemandCommand, int>
    {
        public async Task<int> Handle(CreateDemandCommand request, CancellationToken cancellationToken)
        {
            if (!await products.AnyAsync(x => x.Id == request.ProductId && x.Status && x.DeletedDate == null, cancellationToken: cancellationToken))
                throw new BusinessException("Seçilen ürün talep edilemez.");
            Demand demand = new()
            {
                ProductId = request.ProductId,
                Amount = request.Amount,
                Explanation = request.Explanation,
                RequestUserId = currentUser.Id,
                RequestDate = Clock.Today,
            };
            await demands.AddAsync(demand, cancellationToken);
            await audit.AddAsync(LogOperations.Create, LogModules.Demands, $"adlı kullanıcı tarafından talep {await labels.ForAsync(demand, cancellationToken)} girildi.", cancellationToken: cancellationToken);
            await notifier.CreatedAsync(NotificationType.DemandRequested, demand.Id, PersonnelDemandsOperationClaims.Update, currentUser.Id, "ürün talebi", "/personnel/demands", cancellationToken);
            return demand.Id;
        }
    }
}
