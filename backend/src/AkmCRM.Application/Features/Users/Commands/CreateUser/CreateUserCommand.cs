using AkmCRM.Application.Features.Auth;

namespace AkmCRM.Application.Features.Users.Commands;

public class CreateUserCommand : IRequest<int>, ISecuredRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    string[] ISecuredRequest.Roles => [UsersOperationClaims.Create];

    public class Validator : AbstractValidator<CreateUserCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Email).NotEmpty().Length(5, 50).EmailAddress();
            RuleFor(x => x.Password).NotEmpty().Must(PasswordPolicy.IsValid).WithMessage(PasswordPolicy.Message);
            RuleFor(x => x.FullName).NotEmpty().Length(3, 50);
        }
    }

    public class Handler(IUserRepository users, UserBusinessRules rules, ICurrentUser currentUser, IAuditLogger audit)
        : IRequestHandler<CreateUserCommand, int>
    {
        public async Task<int> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            await rules.EmailMustBeUnique(request.Email, 0, cancellationToken);
            User user = new()
            {
                FullName = request.FullName.Trim(),
                Email = request.Email.Trim(),
                IsActive = request.IsActive,
                CreateUserId = currentUser.Id,
                MustChangePassword = true,
            };
            PasswordService.Set(user, request.Password);
            await users.AddAsync(user, cancellationToken);
            await audit.AddAsync(LogOperations.Create, LogModules.Users, $"adlı kullanıcı tarafından {user.Email} mail adresli yeni bir kullanıcı eklendi.", cancellationToken: cancellationToken);
            return user.Id;
        }
    }
}
