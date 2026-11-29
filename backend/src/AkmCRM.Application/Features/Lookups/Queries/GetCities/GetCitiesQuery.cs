namespace AkmCRM.Application.Features.Lookups;

/// <summary>Hizmet verilen iller.</summary>
public class GetCitiesQuery : CachedLocationQuery
{
    protected override string Key => "Locations.Cities";

    public class Handler(ICityRepository cities) : IRequestHandler<GetCitiesQuery, List<LookupItem>>
    {
        public Task<List<LookupItem>> Handle(GetCitiesQuery request, CancellationToken cancellationToken)
        {
            List<int> ids = EnumItem.CityIds.List;
            return cities.Query().Where(x => ids.Contains(x.Id)).OrderBy(x => x.CityName)
                .Select(x => new LookupItem(x.Id, x.CityName)).ToListAsync(cancellationToken);
        }
    }
}
