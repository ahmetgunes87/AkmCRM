namespace AkmCRM.Application.Features.AuditLogs;

public class GetAuditLogFiltersQuery : IRequest<AuditLogFiltersDto>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [AuditLogsOperationClaims.Read];

    public class Handler : IRequestHandler<GetAuditLogFiltersQuery, AuditLogFiltersDto>
    {
        public Task<AuditLogFiltersDto> Handle(GetAuditLogFiltersQuery request, CancellationToken cancellationToken) =>
            Task.FromResult(new AuditLogFiltersDto(LogOperations.All, LogModules.All));
    }
}
