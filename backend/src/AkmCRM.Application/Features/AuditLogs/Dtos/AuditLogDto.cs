namespace AkmCRM.Application.Features.AuditLogs;

public record AuditLogDto(long Id, int UserId, string UserFullName, string Text, DateTime Date, bool CanDelete);
