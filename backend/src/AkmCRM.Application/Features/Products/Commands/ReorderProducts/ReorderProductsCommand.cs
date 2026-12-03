namespace AkmCRM.Application.Features.Products;

/// <summary>
/// Ürün sıralamasını kaydeder: Ids listedeki yeni sırayla tüm ürünleri içerir. Liste bu arada değişmişse
/// (ürün eklenmiş/silinmiş) kaydedilmez; kullanıcı güncel listeyle yeniden sıralar.
/// </summary>
public class ReorderProductsCommand : IRequest<int>, ISecuredRequest, ITransactionalRequest
{
    public List<int> Ids { get; set; } = [];
    string[] ISecuredRequest.Roles => [ProductsOperationClaims.Update];

    public class Validator : AbstractValidator<ReorderProductsCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Ids).NotEmpty().Must(x => x.Distinct().Count() == x.Count).WithMessage("Sıralamada aynı ürün birden fazla kez yer alamaz.");
        }
    }

    public class Handler(IProductRepository products, IAuditLogger audit) : IRequestHandler<ReorderProductsCommand, int>
    {
        public async Task<int> Handle(ReorderProductsCommand request, CancellationToken cancellationToken)
        {
            List<Product> items = await products.Query().Where(x => x.DeletedDate == null).ToListAsync(cancellationToken);
            if (items.Count != request.Ids.Count || items.Any(x => !request.Ids.Contains(x.Id)))
                throw new ConflictException("Ürün listesi siz sıralarken değişti. Liste yenilendi; lütfen sıralamayı yeniden yapın.");

            Dictionary<int, int> position = request.Ids.Select((id, i) => (id, i)).ToDictionary(x => x.id, x => x.i + 1);
            List<Product> changed = items.Where(x => x.Order != position[x.Id]).ToList();
            if (changed.Count == 0)
                return 0;
            foreach (Product item in changed)
                item.Order = position[item.Id];
            await products.UpdateRangeAsync(changed, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Products, "adlı kullanıcı tarafından ürün sıralaması güncellendi.", cancellationToken: cancellationToken);
            return changed.Count;
        }
    }
}
