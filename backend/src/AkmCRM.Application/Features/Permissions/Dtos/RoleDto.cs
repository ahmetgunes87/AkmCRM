namespace AkmCRM.Application.Features.Permissions;

public record RoleDto(int Id, string Name, bool IsAdmin, int UserCount, List<string> Claims);
