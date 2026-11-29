namespace AkmCRM.Application.Features.Permits;

public abstract class PermitFilterQuery : PersonnelQuery
{
    public int[]? PermitTypes { get; set; }

    internal IQueryable<PermitDto> Apply(IQueryable<Permit> query)
    {
        (DateTime start, DateTime end) = DateRange();
        query = query.AsNoTracking();
        // Tarih filtresi izin başlangıcına, varsayılan aralık talep tarihine uygulanır (eski davranış).
        query = StartDate is null && EndDate is null
            ? query.Where(x => x.RequestDate >= start && x.RequestDate < end)
            : query.Where(x => x.StartDate >= start && x.StartDate < end);
        if (PermitTypes is { Length: > 0 } types)
            query = query.Where(x => types.Contains(x.PermitType));
        if (UserIds is { Length: > 0 } ids)
            query = query.Where(x => ids.Contains(x.RequestUserId));
        if (PagingExtensions.TryParseStatus(Status, out bool? status))
            query = query.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(x => x.RequestUser.FullName.Contains(Search) || x.RequestMessage!.Contains(Search));
        return query.OrderByDescending(x => x.Id).Select(PermitDto.Projection);
    }
}
