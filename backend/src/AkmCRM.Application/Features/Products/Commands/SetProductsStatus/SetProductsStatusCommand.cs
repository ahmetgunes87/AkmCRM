namespace AkmCRM.Application.Features.Products;

public class SetProductsStatusCommand : BulkStatusCommand, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [ProductsOperationClaims.Update];

    public class Validator : BaseValidator<SetProductsStatusCommand>;

    public class Handler(IProductRepository products, IAuditLogger audit) : IRequestHandler<SetProductsStatusCommand, int>
    {
        public async Task<int> Handle(SetProductsStatusCommand request, CancellationToken cancellationToken)
        {
            List<Product> items = await products.Query()
                .Where(x => request.Ids.Contains(x.Id) && x.DeletedDate == null && x.Status != request.Status).ToListAsync(cancellationToken);
            if (items.Count == 0)
                return 0;
            foreach (Product item in items)
                item.Status = request.Status;
            await products.UpdateRangeAsync(items, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Products,
                BulkStatus.LogText("ürün", request.Status, items.Select(x => AuditLabels.Format(x.Id, x.ProductName)).ToList()), cancellationToken: cancellationToken);
            return items.Count;
        }
    }
}
