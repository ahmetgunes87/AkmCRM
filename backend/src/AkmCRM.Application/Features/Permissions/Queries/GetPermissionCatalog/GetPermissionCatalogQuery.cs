namespace AkmCRM.Application.Features.Permissions;

public class GetPermissionCatalogQuery : IRequest<IReadOnlyList<PermissionModule>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Handler : IRequestHandler<GetPermissionCatalogQuery, IReadOnlyList<PermissionModule>>
    {
        public Task<IReadOnlyList<PermissionModule>> Handle(GetPermissionCatalogQuery request, CancellationToken cancellationToken) =>
            Task.FromResult(PermissionCatalog.Modules);
    }
}
