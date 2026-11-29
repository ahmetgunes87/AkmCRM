using NArchitecture.Core.Application.Dtos;

namespace AkmCRM.Application.Features.Auth.Commands;

public class LoginCommand : IRequest<AuthResult>
{
    public required UserForLoginDto Login { get; set; }

    public class Validator : AbstractValidator<LoginCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Login.Email).NotEmpty().EmailAddress();
            RuleFor(x => x.Login.Password).NotEmpty().MaximumLength(128);
        }
    }

    public class Handler(IUserRepository userRepository, AuthTokenService tokens, IAuditLogger audit)
        : IRequestHandler<LoginCommand, AuthResult>
    {
        public async Task<AuthResult> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            string email = request.Login.Email.Trim();
            User? user = await userRepository.GetAsync(x => x.Email == email, enableTracking: false, cancellationToken: cancellationToken);
            if (user is null || !PasswordService.Verify(user, request.Login.Password))
                throw new BusinessException("Email veya parola hatalı.");
            if (!user.IsActive)
                throw new BusinessException("Hesabınız pasif durumdadır! Sistem yöneticinizle iletişime geçin.");

            AuthResult result = await tokens.CreateAsync(user, cancellationToken);
            await audit.AddAsync("adlı kullanıcı sisteme giriş yaptı.", user.Id, cancellationToken);
            return result;
        }
    }
}
