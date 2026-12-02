namespace AkmCRM.Application.Features.EmployeesOfTheMonth;

public class UpdateEmployeeOfTheMonthCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int Year { get; set; }
    public byte Month { get; set; }

    /// <summary>Boş bırakılırsa mevcut görsel korunur.</summary>
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [EmployeesOfTheMonthOperationClaims.Update];

    public class Validator : AbstractValidator<UpdateEmployeeOfTheMonthCommand>
    {
        public Validator()
        {
            RuleFor(x => x.UserId).NotEmpty().WithMessage("'Ayın Elemanı' Seçiniz.");
            RuleFor(x => x.Month).InclusiveBetween((byte)1, (byte)12);
            RuleFor(x => x.Year).InclusiveBetween(2021, 2100);
        }
    }

    public class Handler(IEmployeeOfTheMonthRepository employees, IUserRepository users, IFileStorage storage, NotificationService notifications, IAuditLogger audit)
        : IRequestHandler<UpdateEmployeeOfTheMonthCommand>
    {
        public async Task Handle(UpdateEmployeeOfTheMonthCommand request, CancellationToken cancellationToken)
        {
            EmployeeOfTheMonth item = (await employees.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound();
            // Geçmiş kayıtta personel sonradan pasif olmuş olabilir; yalnızca değiştirilirse aktiflik aranır.
            if (item.UserId != request.UserId && !await users.AnyAsync(x => x.Id == request.UserId && x.IsActive, cancellationToken: cancellationToken))
                throw new BusinessException("Seçilen kullanıcı aktif değil.");

            string? oldImage = null;
            if (request.Image is not null)
            {
                oldImage = item.Image;
                item.Image = await storage.SaveImageAsync(request.Image, StorageFolders.Employees, 1000, 800, cancellationToken);
            }
            bool changed = item.UserId != request.UserId || item.Year != request.Year || item.Month != request.Month;
            item.UserId = request.UserId;
            item.Year = request.Year;
            item.Month = request.Month;
            await employees.UpdateAsync(item, cancellationToken);
            storage.Delete(StorageFolders.Employees, oldImage);
            if (changed)
            {
                await notifications.WithdrawAsync(NotificationType.EmployeeOfTheMonth, item.Id, cancellationToken);
                await notifications.EmployeeSelectedAsync(item, cancellationToken);
            }
            await audit.AddAsync(LogOperations.Update, LogModules.EmployeesOfTheMonth, $"adlı kullanıcı tarafından {item.Year} yılının {item.Month}. ayının elemanı güncellendi.", cancellationToken: cancellationToken);
        }
    }
}
