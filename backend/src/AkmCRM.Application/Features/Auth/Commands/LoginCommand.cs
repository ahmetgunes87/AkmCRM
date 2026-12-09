namespace AkmCRM.Application.Features.Auth.Commands;

/// <summary>Result null ise parola doğrudur ve doğrulama kodu beklenmektedir.</summary>
public record LoginResult(AuthResult? Result);

public class LoginCommand : IRequest<LoginResult>
{
    public required LoginRequest Login { get; set; }

    public class Validator : AbstractValidator<LoginCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Login.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Login.Password).NotEmpty().MaximumLength(128);
        }
    }

    public class Handler(IUserRepository userRepository, AuthTokenService tokens, OtpService otp, LoginLockout lockout, IAuditLogger audit)
        : IRequestHandler<LoginCommand, LoginResult>
    {
        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            string email = request.Login.Email.Trim();
            User? user = await userRepository.GetAsync(x => x.Email == email && x.DeletedDate == null, enableTracking: false, cancellationToken: cancellationToken);
            if (user is null)
                throw await FailAsync(null, $"{(email.Length > 100 ? email[..100] : email)} ile giriş denendi: kayıtlı kullanıcı yok.", "Email veya parola hatalı.");
            // Kilitliyken parola denenmez: doğru parolayı tahmin etmek de kilidi açmaz.
            if (LoginLockout.IsLocked(user))
                throw await FailAsync(user.Id, "adlı kullanıcının giriş denemesi başarısız: hesap kilitli.", LoginLockout.LockedMessage(user.LockoutEndDate!.Value));
            if (!PasswordService.Verify(user, request.Login.Password))
            {
                DateTime? locked = await lockout.RegisterFailureAsync(user, cancellationToken);
                throw await FailAsync(user.Id, "adlı kullanıcının giriş denemesi başarısız: parola hatalı.", locked is { } until ? LoginLockout.LockedMessage(until) : "Email veya parola hatalı.");
            }
            if (!user.IsActive)
                throw await FailAsync(user.Id, "adlı kullanıcının giriş denemesi başarısız: hesap pasif.", "Hesabınız pasif durumdadır! Sistem yöneticinizle iletişime geçin.");

            if (OtpService.IsEnabled(user))
            {
                if (string.IsNullOrEmpty(request.Login.AuthenticatorCode))
                    return new LoginResult(null);
                OtpAuthenticator authenticator = (await otp.FindAsync(user.Id, cancellationToken)).EnsureFound("Doğrulama kurulumu");
                if (!await otp.VerifyAsync(authenticator, request.Login.AuthenticatorCode, cancellationToken))
                {
                    DateTime? locked = await lockout.RegisterFailureAsync(user, cancellationToken);
                    throw await FailAsync(user.Id, "adlı kullanıcının giriş denemesi başarısız: doğrulama kodu hatalı.", locked is { } until ? LoginLockout.LockedMessage(until) : "Doğrulama kodu hatalı.");
                }
            }

            await lockout.ResetAsync(user, cancellationToken);
            AuthResult result;
            try
            {
                result = await tokens.CreateAsync(user, request.Login.RememberMe, cancellationToken);
            }
            catch (BusinessException)
            {
                await audit.AddFailedLoginAsync("adlı kullanıcının giriş denemesi başarısız: yetki tanımlanmamış.", user.Id);
                throw;
            }
            await audit.AddAsync(LogOperations.Login, LogModules.Session, "adlı kullanıcı sisteme giriş yaptı.", user.Id, cancellationToken);
            return new LoginResult(result);
        }

        private async Task<BusinessException> FailAsync(int? userId, string log, string message)
        {
            await audit.AddFailedLoginAsync(log, userId);
            return new BusinessException(message);
        }
    }
}
