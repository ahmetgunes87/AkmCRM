using System.Linq.Expressions;

namespace AkmCRM.Application.Features.Users;

public class UserDetailDto
{
    public string IdentityNumber { get; set; } = "";
    public string School { get; set; } = "";
    public string Job { get; set; } = "";
    public string Position { get; set; } = "";
    public byte Experience { get; set; }
    public string Phone { get; set; } = "";
    public string Iban { get; set; } = "";
    public decimal Salary { get; set; }
    public DateTime DateOfBirth { get; set; }
    public DateTime StartDateOfWork { get; set; }
    public DateTime? EndDateOfWork { get; set; }

    public static readonly Expression<Func<UserDetail, UserDetailDto?>> Projection = x => new UserDetailDto
    {
        IdentityNumber = x.IdentityNumber,
        School = x.School,
        Job = x.Job,
        Position = x.Position,
        Experience = x.Experience,
        Phone = x.Phone,
        Iban = x.Iban,
        Salary = x.Salary,
        DateOfBirth = x.DateOfBirth,
        StartDateOfWork = x.StartDateOfWork,
        EndDateOfWork = x.EndDateOfWork,
    };
}
