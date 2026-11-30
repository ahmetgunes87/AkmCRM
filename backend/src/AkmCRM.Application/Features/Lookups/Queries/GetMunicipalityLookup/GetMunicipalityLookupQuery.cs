namespace AkmCRM.Application.Features.Lookups;

public class GetMunicipalityLookupQuery : IRequest<List<MunicipalityLookupDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(IMunicipalityRepository municipalities) : IRequestHandler<GetMunicipalityLookupQuery, List<MunicipalityLookupDto>>
    {
        public Task<List<MunicipalityLookupDto>> Handle(GetMunicipalityLookupQuery request, CancellationToken cancellationToken) =>
            municipalities.Query().OrderBy(x => x.Name)
                .Select(x => new MunicipalityLookupDto(x.TownId, x.Name, x.Status)).ToListAsync(cancellationToken);
    }
}
