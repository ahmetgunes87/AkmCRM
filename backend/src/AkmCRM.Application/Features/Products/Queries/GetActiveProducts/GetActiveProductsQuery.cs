namespace AkmCRM.Application.Features.Products;

public class GetActiveProductsQuery : IRequest<List<Lookups.LookupItem>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(IProductRepository products) : IRequestHandler<GetActiveProductsQuery, List<Lookups.LookupItem>>
    {
        public Task<List<Lookups.LookupItem>> Handle(GetActiveProductsQuery request, CancellationToken cancellationToken) =>
            products.Query().Where(x => x.Status && x.DeletedDate == null).OrderBy(x => x.Order)
                .Select(x => new Lookups.LookupItem(x.Id, x.ProductName)).ToListAsync(cancellationToken);
    }
}
