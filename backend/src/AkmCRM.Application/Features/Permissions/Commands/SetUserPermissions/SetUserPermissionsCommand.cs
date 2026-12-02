namespace AkmCRM.Application.Features.Permissions;

/// <summary>Kullanıcının rollerini ve geçerli yetkilerini belirler; şablondan farklar kullanıcıya özel kaydedilir.</summary>
public class SetUserPermissionsCommand : IRequest, ISecuredRequest, ITransactionalRequest
{
    public int UserId { get; set; }
    public List<int> RoleIds { get; set; } = [];

    /// <summary>Kullanıcının sahip olması istenen tüm yetkiler.</summary>
    public List<string> Claims { get; set; } = [];
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Validator : AbstractValidator<SetUserPermissionsCommand>
    {
        public Validator() => RuleFor(x => x.RoleIds).NotEmpty().WithMessage("En az 1 adet rol seçimi yapmalısınız.");
    }

    public class Handler(
        IUserRepository users,
        IUserRoleRepository userRoles,
        IUserOperationClaimRepository userClaims,
        IOperationClaimRepository claims,
        PermissionBusinessRules rules,
        PermissionService permissions,
        IAuditLogger audit
    ) : IRequestHandler<SetUserPermissionsCommand>
    {
        public async Task Handle(SetUserPermissionsCommand request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == request.UserId && x.DeletedDate == null, enableTracking: false, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            PermissionBusinessRules.ClaimsMustExist(request.Claims);
            List<int> roleIds = request.RoleIds.Distinct().ToList();
            List<Role> selected = await rules.RolesMustExist(roleIds, cancellationToken);
            rules.AdminCannotDemoteSelf(user.Id, selected);

            // Admin her şeye yetkili olduğundan kullanıcıya özel kayıt tutulmaz.
            bool isAdmin = selected.Any(x => x.Name == RoleNames.Admin);
            HashSet<string> template = [.. selected.SelectMany(x => x.RoleOperationClaims.Select(c => c.OperationClaim.Name))];
            var overrides = isAdmin ? [] : PermissionService.Diff(template, request.Claims.ToHashSet());
            Dictionary<string, int> ids = await claims.Query().ToDictionaryAsync(x => x.Name, x => x.Id, cancellationToken);

            await userRoles.Query().IgnoreQueryFilters().Where(x => x.UserId == user.Id).ExecuteDeleteAsync(cancellationToken);
            await userClaims.Query().IgnoreQueryFilters().Where(x => x.UserId == user.Id).ExecuteDeleteAsync(cancellationToken);
            await userRoles.AddRangeAsync(roleIds.Select(id => new UserRole { UserId = user.Id, RoleId = id }).ToList(), cancellationToken);
            if (overrides.Count > 0)
                await userClaims.AddRangeAsync(
                    overrides.Select(x => new UserOperationClaim { UserId = user.Id, OperationClaimId = ids[x.Claim], IsGranted = x.IsGranted }).ToList(),
                    cancellationToken
                );
            string detail = string.Join(", ", overrides.Select(x => (x.IsGranted ? "+" : "-") + x.Claim));
            await audit.AddAsync(
                LogOperations.Update,
                LogModules.Permissions,
                $"adlı kullanıcı tarafından #{user.Id} {user.FullName} yetkileri güncellendi. Roller: {string.Join(", ", selected.Select(x => x.Name))}."
                    + (detail.Length > 0 ? $" Özel: {detail}" : ""),
                cancellationToken: cancellationToken
            );
            permissions.Invalidate();
        }
    }
}
