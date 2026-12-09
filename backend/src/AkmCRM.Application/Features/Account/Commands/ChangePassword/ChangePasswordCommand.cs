using AkmCRM.Application.Features.Auth;
using AkmCRM.Application.Features.Permissions;

namespace AkmCRM.Application.Features.Account.Commands;

public class ChangePasswordCommand : IRequest, ISecuredRequest
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [];

    public class Validator : AbstractValidator<ChangePasswordCommand>
    {
        public Validator()
        {
            RuleFor(x => x.CurrentPassword).NotEmpty();
            RuleFor(x => x.NewPassword).NotEmpty().Must(PasswordPolicy.IsValid).WithMessage(PasswordPolicy.Message);
            RuleFor(x => x.NewPassword).NotEqual(x => x.CurrentPassword).WithMessage("Yeni parolanız mevcut parolanızdan farklı olmalı!");
        }
    }

    public class Handler(IUserRepository users, ICurrentUser currentUser, AuthTokenService tokens, PermissionService permissions, IAuditLogger audit)
        : IRequestHandler<ChangePasswordCommand>
    {
        public async Task Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == currentUser.Id, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            if (!PasswordService.Verify(user, request.CurrentPassword))
                throw new BusinessException("Mevcut parolanızı hatalı girdiniz!");
            PasswordService.Set(user, request.NewPassword);
            user.MustChangePassword = false;
            user.UpdateUserId = currentUser.Id;
            await users.UpdateAsync(user, cancellationToken);
            await tokens.RevokeAllAsync(user.Id, "Parola değişti", cancellationToken);
            permissions.Invalidate();
            await audit.AddAsync(LogOperations.Update, LogModules.Account, "adlı kullanıcı parolasını güncelledi.", cancellationToken: cancellationToken);
        }
    }
}
