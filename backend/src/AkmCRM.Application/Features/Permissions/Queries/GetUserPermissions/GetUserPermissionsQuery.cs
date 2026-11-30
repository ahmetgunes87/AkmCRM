namespace AkmCRM.Application.Features.Permissions;

public class GetUserPermissionsQuery : IRequest<UserPermissionsDto>, ISecuredRequest
{
    public int UserId { get; set; }
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Handler(IUserRepository users) : IRequestHandler<GetUserPermissionsQuery, UserPermissionsDto>
    {
        public async Task<UserPermissionsDto> Handle(GetUserPermissionsQuery request, CancellationToken cancellationToken) =>
            (
                await users.Query().Where(x => x.Id == request.UserId && x.DeletedDate == null)
                    .Select(x => new UserPermissionsDto(
                        x.UserRoles.Select(r => r.RoleId).ToList(),
                        x.UserOperationClaims.Select(c => new PermissionOverrideDto(c.OperationClaim.Name, c.IsGranted)).ToList()))
                    .FirstOrDefaultAsync(cancellationToken)
            ).EnsureFound("Kullanıcı");
    }
}
