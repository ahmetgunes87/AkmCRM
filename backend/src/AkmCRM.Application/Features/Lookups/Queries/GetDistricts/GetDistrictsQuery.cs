namespace AkmCRM.Application.Features.Lookups;

public class GetDistrictsQuery : CachedLocationQuery
{
    public int TownId { get; set; }
    protected override string Key => $"Locations.Districts.{TownId}";

    public class Handler(IDistrictRepository districts) : IRequestHandler<GetDistrictsQuery, List<LookupItem>>
    {
        public Task<List<LookupItem>> Handle(GetDistrictsQuery request, CancellationToken cancellationToken) =>
            districts.Query().Where(x => x.TownId == request.TownId).OrderBy(x => x.DistrictName)
                .Select(x => new LookupItem(x.Id, x.DistrictName)).ToListAsync(cancellationToken);
    }
}
