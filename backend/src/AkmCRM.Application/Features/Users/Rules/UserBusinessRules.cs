namespace AkmCRM.Application.Features.Users;

public class UserBusinessRules(IUserRepository users, IUserRoleRepository userRoles, ICurrentUser currentUser) : BaseBusinessRules
{
    public async Task EmailMustBeUnique(string email, int exceptId, CancellationToken cancellationToken)
    {
        if (await users.AnyAsync(x => x.Id != exceptId && x.Email == email.Trim() && x.DeletedDate == null, cancellationToken: cancellationToken))
            throw new BusinessException($"{email} adresli email sistemde zaten kayıtlı!");
    }

    /// <summary>Admin olmayanlar Admin rolündeki kullanıcıları değiştiremez.</summary>
    public async Task CurrentUserCanManage(int userId, CancellationToken cancellationToken)
    {
        if (currentUser.IsAdmin)
            return;
        bool targetIsAdmin = await userRoles.Query().AnyAsync(x => x.UserId == userId && x.Role.Name == RoleNames.Admin, cancellationToken);
        if (targetIsAdmin)
            throw new AuthorizationException("Yönetici (Admin) hesapları yalnızca Admin tarafından düzenlenebilir.");
    }
}
