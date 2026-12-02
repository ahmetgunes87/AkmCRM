using AkmCRM.Application.Features.Permissions;
namespace AkmCRM.Application.Features.Demands;

/// <summary>Talebi yanıtlar; onaylanırsa ürün stoğunu aynı transaction içinde düşer.</summary>
public class DecideDemandCommand : IRequest, ISecuredRequest, ITransactionalRequest
{
    public int Id { get; set; }
    public DateTime? Version { get; set; }
    public int ProductId { get; set; }
    public int Amount { get; set; }
    public string? ResponseMessage { get; set; }
    public bool? Status { get; set; }
    string[] ISecuredRequest.Roles => [PersonnelDemandsOperationClaims.Update];

    public class Validator : AbstractValidator<DecideDemandCommand>
    {
        public Validator()
        {
            RuleFor(x => x.ProductId).NotEmpty().WithMessage("'Ürün' Seçiniz.");
            RuleFor(x => x.Amount).InclusiveBetween(1, 99999);
            RuleFor(x => x.ResponseMessage).MaximumLength(1000);
        }
    }

    public class Handler(IDemandRepository demands, IProductRepository products, ICurrentUser currentUser, RequestNotifier notifier, NotificationService notifications, IAuditLogger audit, AuditLabels labels)
        : IRequestHandler<DecideDemandCommand>
    {
        public async Task Handle(DecideDemandCommand request, CancellationToken cancellationToken)
        {
            Demand demand = (await demands.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Talep");
            if (demand.Status == true)
                throw new BusinessException("Onaylanmış talep düzenlenemez.");
            Guard.SameVersion(demand.UpdatedDate, request.Version);
            Product product = (
                await products.GetAsync(x => x.Id == request.ProductId && x.DeletedDate == null, enableTracking: false, cancellationToken: cancellationToken)
            ).EnsureFound("Ürün");

            if (request.Status == true && product.Id != Product.StocklessProductId)
            {
                int updated = await products
                    .Query()
                    .Where(x => x.Id == product.Id && x.Stock >= request.Amount)
                    .ExecuteUpdateAsync(s => s.SetProperty(x => x.Stock, x => x.Stock - request.Amount), cancellationToken);
                if (updated == 0)
                    throw new BusinessException($"{product.ProductName} adlı ürünü onaylamanız için yeterli stok miktarı mevcut değil!");
            }

            demand.ProductId = request.ProductId;
            demand.Amount = request.Amount;
            demand.ResponseMessage = request.ResponseMessage;
            bool? previous = demand.Status;
            demand.Status = request.Status;
            demand.ResponseUserId = currentUser.Id;
            demand.ResponseDate = Clock.Now;
            await demands.UpdateAsync(demand, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Demands, $"adlı kullanıcı tarafından talep {await labels.ForAsync(demand, cancellationToken)} düzenlendi.", cancellationToken: cancellationToken);
            await notifications.DemandDecidedAsync(demand, previous, cancellationToken);
            await notifier.DecidedAsync(demand.RequestUserId, demand.Status, "ürün talebi", "/demands", cancellationToken);
        }
    }
}
