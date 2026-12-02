namespace AkmCRM.Application.Features.AuditLogs;

public record AuditLogDto(long Id, int? UserId, string? UserFullName, string Ip, string Operation, string Module, string Text, DateTime Date);

public record AuditLogFiltersDto(IReadOnlyList<string> Operations, IReadOnlyList<string> Modules);
