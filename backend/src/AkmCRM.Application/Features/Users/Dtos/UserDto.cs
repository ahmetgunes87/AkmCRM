namespace AkmCRM.Application.Features.Users;

public record UserDto(int Id, string FullName, string Email, string? ProfilePhoto, bool IsActive, DateTime CreatedDate, DateTime? UpdatedDate);
