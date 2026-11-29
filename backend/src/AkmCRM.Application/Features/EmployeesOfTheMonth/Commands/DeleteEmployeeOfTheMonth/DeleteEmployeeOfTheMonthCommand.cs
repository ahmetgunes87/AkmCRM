namespace AkmCRM.Application.Features.EmployeesOfTheMonth;

public class DeleteEmployeeOfTheMonthCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [EmployeesOfTheMonthOperationClaims.Delete];

    public class Handler(IEmployeeOfTheMonthRepository employees, IAuditLogger audit) : IRequestHandler<DeleteEmployeeOfTheMonthCommand>
    {
        public async Task Handle(DeleteEmployeeOfTheMonthCommand request, CancellationToken cancellationToken)
        {
            EmployeeOfTheMonth item = (await employees.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound();
            await employees.DeleteAsync(item, cancellationToken: cancellationToken);
            await audit.AddAsync($"adlı kullanıcı tarafından {item.Year} yılının {item.Month}. ayının elemanı silindi.", cancellationToken: cancellationToken);
        }
    }
}
