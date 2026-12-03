namespace AkmCRM.Application.Features.Products;

public class GetProductsQuery : IRequest<List<ProductDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [ProductsOperationClaims.Read];

    public class Handler(IProductRepository products) : IRequestHandler<GetProductsQuery, List<ProductDto>>
    {
        public Task<List<ProductDto>> Handle(GetProductsQuery request, CancellationToken cancellationToken) =>
            products.Query().Where(x => x.DeletedDate == null).OrderBy(x => x.Order).ThenBy(x => x.Id)
                .Select(x => new ProductDto(x.Id, x.ProductName, x.Stock, x.Order, x.Status)).ToListAsync(cancellationToken);
    }
}
