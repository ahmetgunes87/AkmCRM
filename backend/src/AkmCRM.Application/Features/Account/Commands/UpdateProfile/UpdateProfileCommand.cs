using AkmCRM.Application.Features.Auth;
using AkmCRM.Application.Features.Users;

namespace AkmCRM.Application.Features.Account.Commands;

public class UpdateProfileCommand : IRequest<ProfileDto>, ISecuredRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string CurrentPassword { get; set; } = string.Empty;
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [];

    public class Validator : AbstractValidator<UpdateProfileCommand>
    {
        public Validator()
        {
            RuleFor(x => x.FullName).NotEmpty().Length(3, 50);
            RuleFor(x => x.Email).NotEmpty().Length(5, 50).EmailAddress();
            RuleFor(x => x.CurrentPassword).NotEmpty();
        }
    }

    public class Handler(IUserRepository users, UserBusinessRules rules, ICurrentUser currentUser, IFileStorage storage, IAuditLogger audit)
        : IRequestHandler<UpdateProfileCommand, ProfileDto>
    {
        public async Task<ProfileDto> Handle(UpdateProfileCommand request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == currentUser.Id, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            if (!PasswordService.Verify(user, request.CurrentPassword))
                throw new BusinessException("Mevcut parolanızı hatalı girdiniz.");
            await rules.EmailMustBeUnique(request.Email, user.Id, cancellationToken);

            string? oldPhoto = null;
            if (request.Image is not null)
            {
                oldPhoto = user.ProfilePhoto;
                user.ProfilePhoto = await storage.SaveImageAsync(request.Image, StorageFolders.ProfilePhotos, 400, 400, cancellationToken);
            }
            user.FullName = request.FullName.Trim();
            user.Email = request.Email.Trim();
            user.UpdateUserId = user.Id;
            await users.UpdateAsync(user, cancellationToken);
            // user.png varsayılan görseldir, paylaşılır.
            if (oldPhoto is not null and not "user.png")
                storage.Delete(StorageFolders.ProfilePhotos, oldPhoto);
            await audit.AddAsync(LogOperations.Update, LogModules.Account, "adlı kullanıcı üyelik bilgilerini güncelledi.", cancellationToken: cancellationToken);
            return new ProfileDto(user.Id, user.FullName, user.Email, user.ProfilePhoto);
        }
    }
}
