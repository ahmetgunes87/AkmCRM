namespace AkmCRM.Application.Features.Products;

public class UpdateProductCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public int Stock { get; set; }
    public int Order { get; set; }
    public bool Status { get; set; }
    string[] ISecuredRequest.Roles => [ProductsOperationClaims.Update];

    public class Validator : AbstractValidator<UpdateProductCommand>
    {
        public Validator()
        {
            RuleFor(x => x.ProductName).NotEmpty().Length(3, 100);
            RuleFor(x => x.Order).InclusiveBetween(1, 999);
            RuleFor(x => x.Stock).InclusiveBetween(0, 99999);
        }
    }

    public class Handler(IProductRepository products, IAuditLogger audit) : IRequestHandler<UpdateProductCommand>
    {
        public async Task Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            Product product = (await products.GetAsync(x => x.Id == request.Id && x.DeletedDate == null, cancellationToken: cancellationToken)).EnsureFound("Ürün");
            product.ProductName = request.ProductName.Trim();
            product.Stock = request.Stock;
            product.Order = request.Order;
            product.Status = request.Status;
            await products.UpdateAsync(product, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Products, $"adlı kullanıcı tarafından {product.ProductName} ürünü güncellendi.", cancellationToken: cancellationToken);
        }
    }
}
