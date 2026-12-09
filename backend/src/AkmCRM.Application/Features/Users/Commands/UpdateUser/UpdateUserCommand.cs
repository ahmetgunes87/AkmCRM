using AkmCRM.Application.Features.Auth;
using AkmCRM.Application.Features.Permissions;

namespace AkmCRM.Application.Features.Users.Commands;

public class UpdateUserCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    /// <summary>Boş bırakılırsa parola değişmez.</summary>
    public string? Password { get; set; }
    public bool IsActive { get; set; }
    string[] ISecuredRequest.Roles => [UsersOperationClaims.Update];

    public class Validator : AbstractValidator<UpdateUserCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Email).NotEmpty().Length(5, 50).EmailAddress();
            RuleFor(x => x.Password).Must(PasswordPolicy.IsValid).WithMessage(PasswordPolicy.Message).When(x => !string.IsNullOrEmpty(x.Password));
            RuleFor(x => x.FullName).NotEmpty().Length(3, 50);
        }
    }

    public class Handler(IUserRepository users, UserBusinessRules rules, AuthTokenService tokens, PermissionService permissions, ICurrentUser currentUser, IAuditLogger audit)
        : IRequestHandler<UpdateUserCommand>
    {
        public async Task Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == request.Id && x.DeletedDate == null, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            await rules.CurrentUserCanManage(user.Id, cancellationToken);
            await rules.EmailMustBeUnique(request.Email, user.Id, cancellationToken);
            if (user.Id == currentUser.Id && !request.IsActive)
                throw new BusinessException("Kendi hesabınızı pasif yapamazsınız.");

            user.FullName = request.FullName.Trim();
            user.Email = request.Email.Trim();
            user.IsActive = request.IsActive;
            user.UpdateUserId = currentUser.Id;
            if (!string.IsNullOrEmpty(request.Password))
            {
                PasswordService.Set(user, request.Password);
                // Başkasının parolasını belirleyen Admin onu bilir: kullanıcı ilk girişte değiştirir. Yeni parola kilidi de kaldırır.
                user.MustChangePassword = user.Id != currentUser.Id;
                LoginLockout.Clear(user);
            }
            await users.UpdateAsync(user, cancellationToken);
            if (!user.IsActive || !string.IsNullOrEmpty(request.Password))
                await tokens.RevokeAllAsync(user.Id, "Hesap güncellendi", cancellationToken);
            permissions.Invalidate();
            await audit.AddAsync(LogOperations.Update, LogModules.Users, $"adlı kullanıcı tarafından #{user.Id} kullanıcı bilgileri güncellendi.", cancellationToken: cancellationToken);
        }
    }
}
