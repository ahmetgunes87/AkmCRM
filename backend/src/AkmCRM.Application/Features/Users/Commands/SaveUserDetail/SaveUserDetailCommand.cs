namespace AkmCRM.Application.Features.Users.Commands;

/// <summary>Kişisel bilgileri ekler veya günceller.</summary>
public class SaveUserDetailCommand : UserDetailDto, IRequest, ISecuredRequest
{
    public int UserId { get; set; }
    string[] ISecuredRequest.Roles => [UserDetailsOperationClaims.Update];

    public class Validator : AbstractValidator<SaveUserDetailCommand>
    {
        public Validator()
        {
            RuleFor(x => x.IdentityNumber).NotEmpty().Length(11).Matches("^[0-9]+$");
            RuleFor(x => x.School).NotEmpty().Length(3, 100);
            RuleFor(x => x.Job).NotEmpty().Length(3, 100);
            RuleFor(x => x.Position).NotEmpty().Length(3, 100);
            // 0 = Deneyimsiz geçerli bir seçimdir.
            RuleFor(x => x.Experience).Must(x => Enum.IsDefined((EnumItem.Experience)x)).WithMessage("'Tecrübe' Seçiniz.");
            RuleFor(x => x.Phone).NotEmpty().Length(13, 20).Matches("^[0-9 ]+$");
            RuleFor(x => x.Iban).NotEmpty().Length(26, 32).Matches("^[0-9A-Z ]+$");
            RuleFor(x => x.Salary).InclusiveBetween(0, 100_000_000);
            RuleFor(x => x.DateOfBirth)
                .Must(d => d.Year < Clock.Now.Year - 15 && d.Year > Clock.Now.Year - 100)
                .WithMessage("'Doğum Tarihi' ni yanlış girdiniz.");
            RuleFor(x => x.StartDateOfWork)
                .Must(d => d.Year >= 2020 && d.Year <= Clock.Now.Year)
                .WithMessage("'İşe Giriş Tarihi' ni yanlış girdiniz.");
        }
    }

    public class Handler(
        IUserRepository users,
        IUserDetailRepository details,
        UserBusinessRules rules,
        ICurrentUser currentUser,
        IAuditLogger audit
    ) : IRequestHandler<SaveUserDetailCommand>
    {
        public async Task Handle(SaveUserDetailCommand request, CancellationToken cancellationToken)
        {
            if (!await users.AnyAsync(x => x.Id == request.UserId && x.DeletedDate == null, cancellationToken: cancellationToken))
                throw new NotFoundException("Kullanıcı bulunamadı.");
            await rules.CurrentUserCanManage(request.UserId, cancellationToken);

            UserDetail? detail = await details.GetAsync(x => x.Id == request.UserId, cancellationToken: cancellationToken);
            bool isNew = detail is null;
            detail ??= new UserDetail { Id = request.UserId };
            detail.IdentityNumber = request.IdentityNumber;
            detail.School = request.School;
            detail.Job = request.Job;
            detail.Position = request.Position;
            detail.Experience = request.Experience;
            detail.Phone = request.Phone;
            detail.Iban = request.Iban;
            detail.Salary = request.Salary;
            detail.DateOfBirth = request.DateOfBirth.Date;
            detail.StartDateOfWork = request.StartDateOfWork.Date;
            detail.EndDateOfWork = request.EndDateOfWork?.Date;
            detail.UpdateUserId = currentUser.Id;

            if (isNew)
                await details.AddAsync(detail, cancellationToken);
            else
                await details.UpdateAsync(detail, cancellationToken);
            await audit.AddAsync(
                isNew ? LogOperations.Create : LogOperations.Update,
                LogModules.Users,
                $"adlı kullanıcı tarafından #{request.UserId} kişisel bilgileri {(isNew ? "kaydedildi" : "güncellendi")}.",
                cancellationToken: cancellationToken
            );
        }
    }
}
