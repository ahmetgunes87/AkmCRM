namespace AkmCRM.Application.Features.Products;

/// <summary>Ürün listelerden kalkar; geçmiş taleplerde adı görünmeye devam eder.</summary>
public class DeleteProductCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [ProductsOperationClaims.Delete];

    public class Handler(IProductRepository products, IDemandRepository demands, IAuditLogger audit) : IRequestHandler<DeleteProductCommand>
    {
        public async Task Handle(DeleteProductCommand request, CancellationToken cancellationToken)
        {
            Product product = (
                await products.GetAsync(x => x.Id == request.Id && x.DeletedDate == null, cancellationToken: cancellationToken)
            ).EnsureFound("Ürün");
            if (product.Id == Product.StocklessProductId)
                throw new BusinessException("Stok takibi yapılmayan genel ürün silinemez.");
            if (await demands.AnyAsync(x => x.ProductId == product.Id && x.Status == null, cancellationToken: cancellationToken))
                throw new BusinessException("Onay bekleyen talebi olan ürün silinemez. Önce talepleri sonuçlandırın.");
            product.Status = false;
            await products.DeleteAsync(product, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Products, $"adlı kullanıcı tarafından {product.ProductName} ürünü silindi.", cancellationToken: cancellationToken);
        }
    }
}
