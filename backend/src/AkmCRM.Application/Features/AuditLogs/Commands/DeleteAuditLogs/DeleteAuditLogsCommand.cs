namespace AkmCRM.Application.Features.AuditLogs;

/// <summary>Seçilen logları siler. Bu işlem ayrıca loglanmaz.</summary>
public class DeleteAuditLogsCommand : IRequest<int>, ISecuredRequest, ITransactionalRequest
{
    public List<long> Ids { get; set; } = [];
    string[] ISecuredRequest.Roles => [AuditLogsOperationClaims.Delete];

    public class Validator : AbstractValidator<DeleteAuditLogsCommand>
    {
        public Validator() =>
            RuleFor(x => x.Ids).Must(x => x.Count is > 0 and <= 200).WithMessage("En az 1, en fazla 200 kayıt seçin.");
    }

    public class Handler(ILogRepository logs) : IRequestHandler<DeleteAuditLogsCommand, int>
    {
        public async Task<int> Handle(DeleteAuditLogsCommand request, CancellationToken cancellationToken)
        {
            List<Log> items = await logs.Query().Where(x => request.Ids.Contains(x.Id)).ToListAsync(cancellationToken);
            if (items.Count == 0)
                throw new BusinessException("Silinecek kayıt bulunamadı.");
            await logs.DeleteRangeAsync(items, cancellationToken: cancellationToken);
            return items.Count;
        }
    }
}
