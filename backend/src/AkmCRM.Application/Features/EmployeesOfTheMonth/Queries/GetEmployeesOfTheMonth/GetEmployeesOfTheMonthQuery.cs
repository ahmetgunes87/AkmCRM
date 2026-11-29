namespace AkmCRM.Application.Features.EmployeesOfTheMonth;

public class GetEmployeesOfTheMonthQuery : PagedQuery, IRequest<GetListResponse<EmployeeOfTheMonthDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [EmployeesOfTheMonthOperationClaims.Read];

    public class Handler(IEmployeeOfTheMonthRepository employees) : IRequestHandler<GetEmployeesOfTheMonthQuery, GetListResponse<EmployeeOfTheMonthDto>>
    {
        public Task<GetListResponse<EmployeeOfTheMonthDto>> Handle(GetEmployeesOfTheMonthQuery request, CancellationToken cancellationToken) =>
            employees.Query().AsNoTracking()
                .Where(x => request.Search == null || x.User.FullName.Contains(request.Search))
                .OrderByDescending(x => x.Id)
                .Select(x => new EmployeeOfTheMonthDto(x.Id, x.UserId, x.User.FullName, x.Year, x.Month, x.Image, x.CreateUser.FullName, x.CreatedDate))
                .ToListResponseAsync(request, cancellationToken);
    }
}
