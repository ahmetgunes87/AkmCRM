namespace AkmCRM.Application.Features.Permissions;

public record UserPermissionsDto(List<int> RoleIds, List<PermissionOverrideDto> Overrides);
