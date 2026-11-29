using AkmCRM.Application.Features.Users;

namespace AkmCRM.Application.Features.Account;

public record ProfileDto(int Id, string FullName, string Email, string? ProfilePhoto);
