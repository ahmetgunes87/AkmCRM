using AkmCRM.Application.Features.Permissions;

namespace AkmCRM.Application.Features.Auth.Commands;

public class ResetPasswordCommand : IRequest, ITransactionalRequest
{
    public string Token { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;

    public const string InvalidLink = "Bağlantı geçersiz veya süresi dolmuş. Yeni bir bağlantı isteyin.";

    public class Validator : AbstractValidator<ResetPasswordCommand>
    {
        public Validator() => RuleFor(x => x.NewPassword).NotEmpty().Must(PasswordPolicy.IsValid).WithMessage(PasswordPolicy.Message);
    }

    public class Handler(IUserRepository users, PasswordResetService reset, AuthTokenService tokens, PermissionService permissions, IEmailQueue queue, IAuditLogger audit)
        : IRequestHandler<ResetPasswordCommand>
    {
        public async Task Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            int userId = await reset.ConsumeAsync(request.Token, cancellationToken) ?? throw new BusinessException(InvalidLink);
            User? user = await users.GetAsync(x => x.Id == userId && x.IsActive, cancellationToken: cancellationToken);
            if (user is null)
                throw new BusinessException(InvalidLink);
            PasswordService.Set(user, request.NewPassword);
            // E-postadaki bağlantıyla kendi belirlediği parola: değiştirme zorunluluğu ve kilit kalkar.
            user.MustChangePassword = false;
            LoginLockout.Clear(user);
            user.UpdateUserId = user.Id;
            await users.UpdateAsync(user, cancellationToken);
            await reset.InvalidateAsync(user.Id, cancellationToken);
            await tokens.RevokeAllAsync(user.Id, "Parola sıfırlandı", cancellationToken);
            permissions.Invalidate();
            await audit.AddAsync(LogOperations.Update, LogModules.Account, "adlı kullanıcı parolasını e-posta bağlantısıyla sıfırladı.", user.Id, cancellationToken);
            queue.Enqueue(
                new EmailMessage(
                    [(user.FullName, user.Email)],
                    "Parolanız değiştirildi",
                    $"Merhaba {user.FullName},\n\nAKM CRM parolanız az önce değiştirildi ve açık oturumlarınız kapatıldı.",
                    Footer: "Bu işlemi siz yapmadıysanız hemen sistem yöneticinizle iletişime geçin."
                )
            );
        }
    }
}
