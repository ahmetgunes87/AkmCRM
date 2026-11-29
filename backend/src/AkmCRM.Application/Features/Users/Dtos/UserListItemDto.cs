namespace AkmCRM.Application.Features.Users;

public class UserListItemDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = "";
    public string Email { get; set; } = "";
    public string? ProfilePhoto { get; set; }
    public bool IsActive { get; set; }
    public string? Phone { get; set; }
    public string? Position { get; set; }
    public DateTime? StartDateOfWork { get; set; }
    public IList<string> Roles { get; set; } = [];
}
