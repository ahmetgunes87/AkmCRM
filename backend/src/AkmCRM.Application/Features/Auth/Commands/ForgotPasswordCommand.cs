namespace AkmCRM.Application.Features.Auth.Commands;

/// <summary>Hesap varsa sıfırlama bağlantısını e-postayla gönderir. Yanıt, hesabın var olup olmadığını belli etmez.</summary>
public class ForgotPasswordCommand : IRequest
{
    public string Email { get; set; } = string.Empty;

    public class Validator : AbstractValidator<ForgotPasswordCommand>
    {
        public Validator() => RuleFor(x => x.Email).NotEmpty().MaximumLength(50).EmailAddress();
    }

    public class Handler(IUserRepository users, PasswordResetService reset, IEmailQueue queue, IAuditLogger audit) : IRequestHandler<ForgotPasswordCommand>
    {
        public async Task Handle(ForgotPasswordCommand request, CancellationToken cancellationToken)
        {
            if (!queue.IsEnabled)
                throw new BusinessException("E-posta gönderimi henüz yapılandırılmamış. Parolanız için sistem yöneticinizle iletişime geçin.");

            string email = request.Email.Trim();
            User? user = await users.GetAsync(x => x.Email == email && x.IsActive, enableTracking: false, cancellationToken: cancellationToken);
            if (user is null || await reset.CreateAsync(user.Id, cancellationToken) is not { } token)
                return;

            // Jeton # sonrasında olduğu için sunucu günlüklerine ve Referer başlığına düşmez.
            queue.Enqueue(
                new EmailMessage(
                    [(user.FullName, user.Email)],
                    "Parola sıfırlama",
                    $"Merhaba {user.FullName},\n\nAKM CRM parolanızı sıfırlamak için bir istek aldık. Yeni parolanızı aşağıdaki bağlantıdan belirleyebilirsiniz. "
                        + $"Bağlantı {PasswordResetService.Lifetime.TotalMinutes} dakika geçerlidir ve yalnızca bir kez kullanılabilir.",
                    $"/reset-password#token={token}",
                    "Yeni parola belirle",
                    "Bu isteği siz yapmadıysanız bu e-postayı dikkate almayın; parolanız değişmez."
                )
            );
            await audit.AddAsync(LogOperations.Update, LogModules.Account, "adlı kullanıcı için parola sıfırlama bağlantısı gönderildi.", user.Id, cancellationToken);
        }
    }
}
