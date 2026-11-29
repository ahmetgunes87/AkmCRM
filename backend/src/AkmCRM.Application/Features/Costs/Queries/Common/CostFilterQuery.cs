namespace AkmCRM.Application.Features.Costs;

public abstract class CostFilterQuery : PersonnelQuery
{
    public int[]? CostTypes { get; set; }

    internal IQueryable<CostDto> Apply(IQueryable<Cost> query)
    {
        (DateTime start, DateTime end) = DateRange();
        query = query.AsNoTracking().Where(x => x.RequestDate >= start && x.RequestDate < end);
        if (CostTypes is { Length: > 0 } types)
            query = query.Where(x => types.Contains(x.CostType));
        if (UserIds is { Length: > 0 } ids)
            query = query.Where(x => ids.Contains(x.RequestUserId));
        if (PagingExtensions.TryParseStatus(Status, out bool? status))
            query = query.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(x => x.RequestUser.FullName.Contains(Search) || x.InvoiceNumber.Contains(Search) || x.Explanation.Contains(Search));
        return query.OrderByDescending(x => x.Id).Select(CostDto.Projection);
    }
}
