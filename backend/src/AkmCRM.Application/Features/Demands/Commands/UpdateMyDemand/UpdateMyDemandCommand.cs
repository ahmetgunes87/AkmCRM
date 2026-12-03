using AkmCRM.Application.Features.Permissions;

namespace AkmCRM.Application.Features.Demands;

/// <summary>Kullanıcı onaylanmamış ürün talebini düzenler. Reddedilmiş talep yeniden onaya gönderilir.</summary>
public class UpdateMyDemandCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public DateTime? Version { get; set; }
    public int ProductId { get; set; }
    public int Amount { get; set; }
    public string Explanation { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [MyDemandsOperationClaims.Update];

    public class Validator : AbstractValidator<UpdateMyDemandCommand>
    {
        public Validator()
        {
            RuleFor(x => x.ProductId).NotEmpty().WithMessage("'Ürün' Seçiniz.");
            RuleFor(x => x.Amount).InclusiveBetween(1, 99999);
            RuleFor(x => x.Explanation).NotEmpty().Length(3, 250);
        }
    }

    public class Handler(IDemandRepository demands, IProductRepository products, ICurrentUser currentUser, RequestNotifier notifier, IAuditLogger audit, AuditLabels labels)
        : IRequestHandler<UpdateMyDemandCommand>
    {
        public async Task Handle(UpdateMyDemandCommand request, CancellationToken cancellationToken)
        {
            Demand demand = (await demands.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Talep");
            Guard.OwnerCanEdit(demand.RequestUserId == currentUser.Id, demand.Status);
            Guard.SameVersion(demand.UpdatedDate, request.Version);

            bool resubmitted = demand.Status == false;
            if ((resubmitted || demand.ProductId != request.ProductId)
                && !await products.AnyAsync(x => x.Id == request.ProductId && x.Status && x.DeletedDate == null, cancellationToken: cancellationToken))
                throw new BusinessException("Seçilen ürün talep edilemez.");

            demand.ProductId = request.ProductId;
            demand.Amount = request.Amount;
            demand.Explanation = request.Explanation;
            if (resubmitted)
            {
                demand.Status = null;
                demand.RequestDate = Clock.Today;
                demand.ResponseUserId = null;
                demand.ResponseDate = null;
                demand.ResponseMessage = null;
            }
            await demands.UpdateAsync(demand, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Demands, $"adlı kullanıcı ürün talebini {await labels.ForAsync(demand, cancellationToken)} güncelledi.", cancellationToken: cancellationToken);
            if (resubmitted)
                await notifier.CreatedAsync(NotificationType.DemandRequested, demand.Id, PersonnelDemandsOperationClaims.Update, currentUser.Id, "ürün talebi", "/personnel/demands", cancellationToken);
        }
    }
}
