namespace AkmCRM.Application.Features.Permissions;

public record EffectivePermissions(bool IsActive, bool IsAdmin, IReadOnlySet<string> Claims);
