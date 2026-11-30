namespace AkmCRM.Application.Features.Municipalities;

public class GetMunicipalitiesQuery : IRequest<List<MunicipalityDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [MunicipalitiesOperationClaims.Read];

    public class Handler(IMunicipalityRepository municipalities) : IRequestHandler<GetMunicipalitiesQuery, List<MunicipalityDto>>
    {
        public Task<List<MunicipalityDto>> Handle(GetMunicipalitiesQuery request, CancellationToken cancellationToken) =>
            municipalities.Query().OrderBy(x => x.Name)
                .Select(x => new MunicipalityDto(x.Id, x.Name, x.Town.CityId, x.Town.City.CityName, x.TownId, x.Town.TownName, x.Status))
                .ToListAsync(cancellationToken);
    }
}
