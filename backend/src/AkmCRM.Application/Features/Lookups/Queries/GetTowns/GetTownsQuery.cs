namespace AkmCRM.Application.Features.Lookups;

public class GetTownsQuery : CachedLocationQuery
{
    public int CityId { get; set; }
    protected override string Key => $"Locations.Towns.{CityId}";

    public class Handler(ITownRepository towns) : IRequestHandler<GetTownsQuery, List<LookupItem>>
    {
        public Task<List<LookupItem>> Handle(GetTownsQuery request, CancellationToken cancellationToken) =>
            towns.Query().Where(x => x.CityId == request.CityId).OrderBy(x => x.TownName)
                .Select(x => new LookupItem(x.Id, x.TownName)).ToListAsync(cancellationToken);
    }
}
