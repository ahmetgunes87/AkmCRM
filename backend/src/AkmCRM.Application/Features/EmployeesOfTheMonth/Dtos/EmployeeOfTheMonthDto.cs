namespace AkmCRM.Application.Features.EmployeesOfTheMonth;

public record EmployeeOfTheMonthDto(int Id, int UserId, string UserFullName, int Year, byte Month, string Image, string CreateUserFullName, DateTime CreatedDate);
