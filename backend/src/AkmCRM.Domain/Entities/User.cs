namespace AkmCRM.Domain.Entities;

public class User : NArchitecture.Core.Security.Entities.User<int>
{
    public string FullName { get; set; } = string.Empty;
    public string? ProfilePhoto { get; set; }
    public int? CreateUserId { get; set; }
    public int? UpdateUserId { get; set; }
    public bool IsActive { get; set; }

    public UserDetail? UserDetail { get; set; }
    public ICollection<UserRole> UserRoles { get; set; } = [];
    public ICollection<UserOperationClaim> UserOperationClaims { get; set; } = [];
    public ICollection<PersonnelDocument> PersonnelDocuments { get; set; } = [];
}
