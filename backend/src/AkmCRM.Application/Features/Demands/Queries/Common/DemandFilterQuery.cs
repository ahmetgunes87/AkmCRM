namespace AkmCRM.Application.Features.Demands;

public abstract class DemandFilterQuery : PersonnelQuery
{
    public int[]? ProductIds { get; set; }

    internal IQueryable<DemandDto> Apply(IQueryable<Demand> query)
    {
        (DateTime start, DateTime end) = DateRange();
        query = query.AsNoTracking().Where(x => x.RequestDate >= start && x.RequestDate < end);
        if (ProductIds is { Length: > 0 } products)
            query = query.Where(x => products.Contains(x.ProductId));
        if (UserIds is { Length: > 0 } ids)
            query = query.Where(x => ids.Contains(x.RequestUserId));
        if (PagingExtensions.TryParseStatus(Status, out bool? status))
            query = query.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(x => x.RequestUser.FullName.Contains(Search) || x.Product.ProductName.Contains(Search) || x.Explanation.Contains(Search));
        return query.OrderByDescending(x => x.Id).Select(DemandDto.Projection);
    }
}
