namespace AkmCRM.Application.Features.Products;

public class CreateProductCommand : IRequest<int>, ISecuredRequest
{
    public string ProductName { get; set; } = string.Empty;
    public int Stock { get; set; }
    public bool Status { get; set; } = true;
    string[] ISecuredRequest.Roles => [ProductsOperationClaims.Create];

    public class Validator : AbstractValidator<CreateProductCommand>
    {
        public Validator()
        {
            RuleFor(x => x.ProductName).NotEmpty().Length(3, 100);
            RuleFor(x => x.Stock).InclusiveBetween(0, 99999);
        }
    }

    public class Handler(IProductRepository products, IAuditLogger audit) : IRequestHandler<CreateProductCommand, int>
    {
        public async Task<int> Handle(CreateProductCommand request, CancellationToken cancellationToken)
        {
            int lastOrder = await products.Query().MaxAsync(x => (int?)x.Order, cancellationToken) ?? 0;
            Product product = new()
            {
                ProductName = request.ProductName.Trim(),
                Stock = request.Stock,
                Status = request.Status,
                Order = lastOrder + 1,
            };
            await products.AddAsync(product, cancellationToken);
            await audit.AddAsync(LogOperations.Create, LogModules.Products, "adlı kullanıcı tarafından ürün eklendi.", cancellationToken: cancellationToken);
            return product.Id;
        }
    }
}
