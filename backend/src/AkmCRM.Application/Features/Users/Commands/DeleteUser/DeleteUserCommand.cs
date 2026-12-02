using AkmCRM.Application.Features.Auth;
using AkmCRM.Application.Features.Permissions;

namespace AkmCRM.Application.Features.Users.Commands;

/// <summary>Hesap kapanır ve listelerden kalkar; geçmiş kayıtlarda adı görünmeye devam eder. Emaili yeniden kullanılabilir.</summary>
public class DeleteUserCommand : IRequest, ISecuredRequest, ITransactionalRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [UsersOperationClaims.Delete];

    public class Handler(
        IUserRepository users,
        UserBusinessRules rules,
        AuthTokenService tokens,
        PermissionService permissions,
        ICurrentUser currentUser,
        IAuditLogger audit
    ) : IRequestHandler<DeleteUserCommand>
    {
        public async Task Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            if (request.Id == currentUser.Id)
                throw new BusinessException("Kendi hesabınızı silemezsiniz.");
            User user = (
                await users.GetAsync(x => x.Id == request.Id && x.DeletedDate == null, cancellationToken: cancellationToken)
            ).EnsureFound("Kullanıcı");
            await rules.CurrentUserCanManage(user.Id, cancellationToken);

            user.IsActive = false;
            user.UpdateUserId = currentUser.Id;
            await users.DeleteAsync(user, cancellationToken: cancellationToken);
            await tokens.RevokeAllAsync(user.Id, "Hesap silindi", cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Users, $"adlı kullanıcı tarafından #{user.Id} {user.FullName} kullanıcısı silindi.", cancellationToken: cancellationToken);
            permissions.Invalidate();
        }
    }
}
