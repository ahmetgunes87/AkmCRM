namespace AkmCRM.Application.Features.Permissions;

/// <param name="MustChangePassword">Kullanıcı parolasını değiştirene kadar yalnızca parola değiştirme ekranını kullanabilir.</param>
public record EffectivePermissions(bool IsActive, bool IsAdmin, IReadOnlySet<string> Claims, bool MustChangePassword = false);
