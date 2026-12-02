namespace AkmCRM.Application.Features.Permissions;

/// <summary>Rol şablonunu ekler (Id 0) veya günceller. Şablon değişikliği o roldeki tüm kullanıcılara yansır.</summary>
public class SaveRoleCommand : IRequest<int>, ISecuredRequest, ITransactionalRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public List<string> Claims { get; set; } = [];
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Validator : AbstractValidator<SaveRoleCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Name).NotEmpty().Length(2, 30).WithName("Rol adı");
            RuleFor(x => x.Description).MaximumLength(300).WithName("Açıklama");
            RuleFor(x => x.Claims).NotEmpty().WithMessage("En az bir yetki seçin.");
        }
    }

    public class Handler(
        IRoleRepository roles,
        IRoleOperationClaimRepository roleClaims,
        IOperationClaimRepository claims,
        PermissionBusinessRules rules,
        PermissionService permissions,
        IAuditLogger audit
    ) : IRequestHandler<SaveRoleCommand, int>
    {
        public async Task<int> Handle(SaveRoleCommand request, CancellationToken cancellationToken)
        {
            PermissionBusinessRules.ClaimsMustExist(request.Claims);
            string name = request.Name.Trim();
            string description = request.Description?.Trim() ?? string.Empty;
            await rules.RoleNameMustBeUnique(name, request.Id, cancellationToken);
            Role role;
            if (request.Id == 0)
                role = await roles.AddAsync(new Role { Name = name, Description = description }, cancellationToken);
            else
            {
                role = (await roles.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Rol");
                PermissionBusinessRules.RoleMustBeEditable(role);
                role.Name = name;
                role.Description = description;
                await roles.UpdateAsync(role, cancellationToken);
            }
            List<int> ids = await claims.Query().Where(x => request.Claims.Contains(x.Name)).Select(x => x.Id).ToListAsync(cancellationToken);
            await roleClaims.Query().IgnoreQueryFilters().Where(x => x.RoleId == role.Id).ExecuteDeleteAsync(cancellationToken);
            await roleClaims.AddRangeAsync(ids.Select(id => new RoleOperationClaim { RoleId = role.Id, OperationClaimId = id }).ToList(), cancellationToken);
            await audit.AddAsync(request.Id == 0 ? LogOperations.Create : LogOperations.Update, LogModules.Permissions, $"adlı kullanıcı tarafından {role.Name} rol şablonu {(request.Id == 0 ? "eklendi" : "güncellendi")}.", cancellationToken: cancellationToken);
            permissions.Invalidate();
            return role.Id;
        }
    }
}
