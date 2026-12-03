using AkmCRM.Application.Features.Auth;
using AkmCRM.Application.Features.Permissions;

namespace AkmCRM.Application.Features.Users.Commands;

/// <summary>
/// Hesapları toplu olarak aktif/pasif yapar. Pasif yapılanların oturumları kapanır.
/// Kişi kendi hesabını pasif yapamaz; Admin olmayanlar Admin hesaplarını değiştiremez.
/// </summary>
public class SetUsersStatusCommand : BulkStatusCommand, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [UsersOperationClaims.Update];

    public class Validator : BaseValidator<SetUsersStatusCommand>;

    public class Handler(
        IUserRepository users,
        IUserRoleRepository userRoles,
        AuthTokenService tokens,
        PermissionService permissions,
        ICurrentUser currentUser,
        IAuditLogger audit
    ) : IRequestHandler<SetUsersStatusCommand, int>
    {
        public async Task<int> Handle(SetUsersStatusCommand request, CancellationToken cancellationToken)
        {
            if (!request.Status && request.Ids.Contains(currentUser.Id))
                throw new BusinessException("Kendi hesabınızı pasif yapamazsınız. Seçimden kendinizi çıkarın.");
            if (!currentUser.IsAdmin && await userRoles.Query().AnyAsync(x => request.Ids.Contains(x.UserId) && x.Role.Name == RoleNames.Admin, cancellationToken))
                throw new AuthorizationException("Yönetici (Admin) hesapları yalnızca Admin tarafından düzenlenebilir. Seçimden Admin hesaplarını çıkarın.");

            List<User> items = await users.Query()
                .Where(x => request.Ids.Contains(x.Id) && x.DeletedDate == null && x.IsActive != request.Status).ToListAsync(cancellationToken);
            if (items.Count == 0)
                return 0;
            foreach (User item in items)
            {
                item.IsActive = request.Status;
                item.UpdateUserId = currentUser.Id;
            }
            await users.UpdateRangeAsync(items, cancellationToken);
            if (!request.Status)
                foreach (User item in items)
                    await tokens.RevokeAllAsync(item.Id, "Hesap pasif yapıldı", cancellationToken);
            permissions.Invalidate();
            await audit.AddAsync(LogOperations.Update, LogModules.Users,
                BulkStatus.LogText("kullanıcı", request.Status, items.Select(x => AuditLabels.Format(x.Id, x.FullName)).ToList()), cancellationToken: cancellationToken);
            return items.Count;
        }
    }
}
