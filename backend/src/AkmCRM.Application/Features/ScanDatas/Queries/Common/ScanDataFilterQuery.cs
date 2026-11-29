namespace AkmCRM.Application.Features.ScanDatas;

public abstract class ScanDataFilterQuery : PagedQuery
{
    public int[]? TownIds { get; set; }
    public int[]? UserIds { get; set; }
    public int[]? TagColors { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    /// <summary>Tüm kayıtları görme yetkisi olmayan kullanıcı yalnızca bugün girdiği kayıtları görür.</summary>
    internal IQueryable<ScanData> Apply(IQueryable<ScanData> query, ICurrentUser user)
    {
        query = query.AsNoTracking();
        if (!user.Has(AllScanDatasOperationClaims.Read))
        {
            DateTime today = Clock.Today;
            query = query.Where(x => x.CreateUserId == user.Id && x.CreatedDate >= today && x.CreatedDate < today.AddDays(1));
        }
        if (TownIds is { Length: > 0 } towns)
            query = query.Where(x => towns.Contains(x.TownId));
        if (UserIds is { Length: > 0 } users)
            query = query.Where(x => users.Contains(x.CreateUserId));
        if (TagColors is { Length: > 0 } colors)
            query = query.Where(x => x.TagColor != null && colors.Contains(x.TagColor.Value));
        if (StartDate is { } start)
            query = query.Where(x => x.CreatedDate >= start.Date);
        if (EndDate is { } end)
            query = query.Where(x => x.CreatedDate < end.Date.AddDays(1));
        if (!string.IsNullOrWhiteSpace(Search))
            query = query.Where(x =>
                x.BuildingName.Contains(Search) || x.Street.Contains(Search) || x.MaintenanceFirm.Contains(Search)
                || x.ManagerFullName.Contains(Search) || x.District.DistrictName.Contains(Search));
        return query.OrderByDescending(x => x.Id);
    }
}
