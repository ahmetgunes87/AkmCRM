namespace AkmCRM.Application.Features.Permissions;

public class PermissionBusinessRules(IRoleRepository roles, IUserRoleRepository userRoles, ITicketRepository tickets, ICurrentUser currentUser)
    : BaseBusinessRules
{
    public static void ClaimsMustExist(IEnumerable<string> claims)
    {
        if (claims.FirstOrDefault(x => !PermissionCatalog.Claims.Contains(x)) is { } unknown)
            throw new BusinessException($"Tanımsız yetki: {unknown}");
    }

    public async Task<List<Role>> RolesMustExist(IReadOnlyCollection<int> ids, CancellationToken cancellationToken)
    {
        List<Role> selected = await roles.Query().Include(x => x.RoleOperationClaims).ThenInclude(x => x.OperationClaim)
            .Where(x => ids.Contains(x.Id)).AsNoTracking().ToListAsync(cancellationToken);
        if (selected.Count != ids.Count)
            throw new BusinessException("Geçersiz rol seçimi.");
        return selected;
    }

    /// <summary>Admin kendi Admin rolünü kaldıramaz; böylece sistemde her zaman bir Admin kalır.</summary>
    public void AdminCannotDemoteSelf(int userId, IEnumerable<Role> selected)
    {
        if (userId == currentUser.Id && selected.All(x => x.Name != RoleNames.Admin))
            throw new BusinessException("Kendi Admin rolünüzü kaldıramazsınız.");
    }

    public static void RoleMustBeEditable(Role role)
    {
        if (role.Name == RoleNames.Admin)
            throw new BusinessException("Admin rolü değiştirilemez.");
    }

    public async Task RoleNameMustBeUnique(string name, int exceptId, CancellationToken cancellationToken)
    {
        if (await roles.AnyAsync(x => x.Id != exceptId && x.Name == name, cancellationToken: cancellationToken))
            throw new BusinessException($"{name} adında bir rol zaten var.");
    }

    public async Task RoleMustBeUnused(int id, CancellationToken cancellationToken)
    {
        if (await userRoles.AnyAsync(x => x.RoleId == id, cancellationToken: cancellationToken))
            throw new BusinessException("Bu rol kullanıcılara atanmış. Önce kullanıcıların rolünü değiştirin.");
        if (await tickets.AnyAsync(x => x.RoleId == id, cancellationToken: cancellationToken))
            throw new BusinessException("Bu departmana açılmış destek talepleri olduğu için rol silinemez.");
    }
}
