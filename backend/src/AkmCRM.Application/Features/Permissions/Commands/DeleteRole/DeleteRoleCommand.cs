namespace AkmCRM.Application.Features.Permissions;

public class DeleteRoleCommand : IRequest, ISecuredRequest, ITransactionalRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Handler(IRoleRepository roles, IRoleOperationClaimRepository roleClaims, PermissionBusinessRules rules, PermissionService permissions, IAuditLogger audit)
        : IRequestHandler<DeleteRoleCommand>
    {
        public async Task Handle(DeleteRoleCommand request, CancellationToken cancellationToken)
        {
            Role role = (await roles.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Rol");
            PermissionBusinessRules.RoleMustBeEditable(role);
            await rules.RoleMustBeUnused(role.Id, cancellationToken);
            await roleClaims.Query().IgnoreQueryFilters().Where(x => x.RoleId == role.Id).ExecuteDeleteAsync(cancellationToken);
            await roles.DeleteAsync(role, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Permissions, $"adlı kullanıcı tarafından {role.Name} rolü silindi.", cancellationToken: cancellationToken);
            permissions.Invalidate();
        }
    }
}
