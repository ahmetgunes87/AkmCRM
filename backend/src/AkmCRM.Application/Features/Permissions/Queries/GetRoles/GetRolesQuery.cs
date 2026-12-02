namespace AkmCRM.Application.Features.Permissions;

public class GetRolesQuery : IRequest<List<RoleDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Handler(IRoleRepository roles) : IRequestHandler<GetRolesQuery, List<RoleDto>>
    {
        public Task<List<RoleDto>> Handle(GetRolesQuery request, CancellationToken cancellationToken) =>
            roles.Query().OrderBy(x => x.Id)
                .Select(x => new RoleDto(
                    x.Id, x.Name, x.Description, x.Name == RoleNames.Admin, x.UserRoles.Count(u => u.User.IsActive),
                    x.RoleOperationClaims.Select(c => c.OperationClaim.Name).ToList()))
                .ToListAsync(cancellationToken);
    }
}
