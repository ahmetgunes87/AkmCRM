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

    public class Handler(IUserRepository userRepository, AuthTokenService tokens, OtpService otp, IAuditLogger audit)
        : IRequestHandler<LoginCommand, LoginResult>
    {
        public async Task<LoginResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            string email = request.Login.Email.Trim();
            User? user = await userRepository.GetAsync(x => x.Email == email && x.DeletedDate == null, enableTracking: false, cancellationToken: cancellationToken);
            if (user is null || !PasswordService.Verify(user, request.Login.Password))
                throw new BusinessException("Email veya parola hatalı.");
            if (!user.IsActive)
                throw new BusinessException("Hesabınız pasif durumdadır! Sistem yöneticinizle iletişime geçin.");

            if (OtpService.IsEnabled(user))
            {
                if (string.IsNullOrEmpty(request.Login.AuthenticatorCode))
                    return new LoginResult(null);
                OtpAuthenticator authenticator = (await otp.FindAsync(user.Id, cancellationToken)).EnsureFound("Doğrulama kurulumu");
                if (!await otp.VerifyAsync(authenticator, request.Login.AuthenticatorCode, cancellationToken))
                    throw new BusinessException("Doğrulama kodu hatalı.");
            }

            AuthResult result = await tokens.CreateAsync(user, request.Login.RememberMe, cancellationToken);
            await audit.AddAsync("adlı kullanıcı sisteme giriş yaptı.", user.Id, cancellationToken);
            return new LoginResult(result);
        }
    }
}
