namespace AkmCRM.Application.Features.Permissions;

public record RoleDto(int Id, string Name, string Description, bool IsAdmin, int UserCount, List<string> Claims);
