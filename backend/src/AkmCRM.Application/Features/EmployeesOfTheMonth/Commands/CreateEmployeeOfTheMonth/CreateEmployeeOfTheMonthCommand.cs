namespace AkmCRM.Application.Features.EmployeesOfTheMonth;

public class CreateEmployeeOfTheMonthCommand : IRequest<int>, ISecuredRequest
{
    public int UserId { get; set; }
    public int Year { get; set; }
    public byte Month { get; set; }
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [EmployeesOfTheMonthOperationClaims.Create];

    public class Validator : AbstractValidator<CreateEmployeeOfTheMonthCommand>
    {
        public Validator()
        {
            RuleFor(x => x.UserId).NotEmpty().WithMessage("'Ayın Elemanı' Seçiniz.");
            RuleFor(x => x.Image).NotNull().WithMessage("'Görsel' yükleyiniz.");
            RuleFor(x => x.Month).InclusiveBetween((byte)1, (byte)12);
            RuleFor(x => x.Year).InclusiveBetween(2021, 2100);
        }
    }

    public class Handler(IEmployeeOfTheMonthRepository employees, IUserRepository users, IFileStorage storage, ICurrentUser currentUser, NotificationService notifications, IAuditLogger audit)
        : IRequestHandler<CreateEmployeeOfTheMonthCommand, int>
    {
        public async Task<int> Handle(CreateEmployeeOfTheMonthCommand request, CancellationToken cancellationToken)
        {
            if (!await users.AnyAsync(x => x.Id == request.UserId && x.IsActive, cancellationToken: cancellationToken))
                throw new BusinessException("Seçilen kullanıcı aktif değil.");
            EmployeeOfTheMonth item = new()
            {
                UserId = request.UserId,
                Year = request.Year,
                Month = request.Month,
                CreateUserId = currentUser.Id,
                Image = await storage.SaveImageAsync(request.Image!, StorageFolders.Employees, 1000, 800, cancellationToken),
            };
            await employees.AddAsync(item, cancellationToken);
            await notifications.EmployeeSelectedAsync(item, cancellationToken);
            await audit.AddAsync(LogOperations.Create, LogModules.EmployeesOfTheMonth, $"adlı kullanıcı tarafından {item.Year} yılının {item.Month}. ayının elemanı eklendi.", cancellationToken: cancellationToken);
            return item.Id;
        }
    }
}
