namespace AkmCRM.Application.Features.Users;

/// <param name="LockoutEndDate">Hesap şu an kilitliyse kilidin biteceği an; değilse null.</param>
public record UserDto(int Id, string FullName, string Email, string? ProfilePhoto, bool IsActive, DateTime CreatedDate, DateTime? UpdatedDate, bool MustChangePassword, DateTime? LockoutEndDate);
