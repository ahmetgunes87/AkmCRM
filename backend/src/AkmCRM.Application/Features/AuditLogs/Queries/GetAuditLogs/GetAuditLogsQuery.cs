namespace AkmCRM.Application.Features.AuditLogs;

/// <summary>Son 30 günün kullanıcı hareketleri.</summary>
public class GetAuditLogsQuery : PagedQuery, IRequest<GetListResponse<AuditLogDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [AuditLogsOperationClaims.Read];

    public class Handler(ILogRepository logs) : IRequestHandler<GetAuditLogsQuery, GetListResponse<AuditLogDto>>
    {
        public Task<GetListResponse<AuditLogDto>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
        {
            DateTime since = Clock.Today.AddDays(-30);
            IQueryable<Log> query = logs.Query().AsNoTracking().Where(x => x.Date >= since);
            if (!string.IsNullOrWhiteSpace(request.Search))
                query = query.Where(x => x.Text.Contains(request.Search) || x.User.FullName.Contains(request.Search));
            return query
                .OrderByDescending(x => x.Id)
                .Select(x => new AuditLogDto(x.Id, x.UserId, x.User.FullName, x.Text, x.Date, !x.Text.Contains(DeleteAuditLogsCommand.DeletionText)))
                .ToListResponseAsync(request, cancellationToken);
        }
    }
}
