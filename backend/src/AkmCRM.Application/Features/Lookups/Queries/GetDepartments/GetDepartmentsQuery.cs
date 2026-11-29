namespace AkmCRM.Application.Features.Lookups;

/// <summary>Destek taleplerinde seçilebilen departmanlar (Admin hariç roller).</summary>
public class GetDepartmentsQuery : IRequest<List<LookupItem>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(IRoleRepository roles) : IRequestHandler<GetDepartmentsQuery, List<LookupItem>>
    {
        public Task<List<LookupItem>> Handle(GetDepartmentsQuery request, CancellationToken cancellationToken) =>
            roles.Query().Where(x => x.Name != RoleNames.Admin).OrderBy(x => x.Name)
                .Select(x => new LookupItem(x.Id, x.Name)).ToListAsync(cancellationToken);
    }
}
