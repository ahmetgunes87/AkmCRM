namespace AkmCRM.Application.Features.Lookups;

/// <summary>Hizmet verilen iller: sabit listedekiler ve belediyesi tanımlı olanlar. <see cref="All"/> ile tüm iller.</summary>
public class GetCitiesQuery : IRequest<List<LookupItem>>, ISecuredRequest
{
    public bool All { get; set; }
    string[] ISecuredRequest.Roles => [];

    public class Handler(ICityRepository cities, IMunicipalityRepository municipalities) : IRequestHandler<GetCitiesQuery, List<LookupItem>>
    {
        public Task<List<LookupItem>> Handle(GetCitiesQuery request, CancellationToken cancellationToken)
        {
            List<int> ids = EnumItem.CityIds.List;
            return cities.Query()
                .Where(x => request.All || ids.Contains(x.Id) || municipalities.Query().Any(m => m.Town.CityId == x.Id))
                .OrderBy(x => x.CityName)
                .Select(x => new LookupItem(x.Id, x.CityName)).ToListAsync(cancellationToken);
        }
    }
}
