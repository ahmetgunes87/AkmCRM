using AkmCRM.Application.Features.Auth;

namespace AkmCRM.Application.Features.Users.Commands;

/// <summary>Hatalı denemeler nedeniyle kilitlenen hesabın kilidini süresi dolmadan kaldırır.</summary>
public class UnlockUserCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [UsersOperationClaims.Update];

    public class Handler(IUserRepository users, UserBusinessRules rules, IAuditLogger audit) : IRequestHandler<UnlockUserCommand>
    {
        public async Task Handle(UnlockUserCommand request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == request.Id && x.DeletedDate == null, enableTracking: false, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            await rules.CurrentUserCanManage(user.Id, cancellationToken);
            if (!LoginLockout.IsLocked(user))
                return;
            await users.Query().Where(x => x.Id == user.Id).ExecuteUpdateAsync(
                s => s.SetProperty(x => x.FailedLoginCount, 0).SetProperty(x => x.LastFailedLoginDate, (DateTime?)null).SetProperty(x => x.LockoutEndDate, (DateTime?)null),
                cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Users, $"adlı kullanıcı tarafından {AuditLabels.Format(user.Id, user.FullName)} kullanıcısının hesap kilidi kaldırıldı.",
                cancellationToken: cancellationToken);
        }
    }
}
