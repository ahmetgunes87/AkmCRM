namespace AkmCRM.Application.Features.AuditLogs;

/// <summary>Seçilen logları siler. Silme işleminin kendi kaydı silinemez, böylece kimin ne zaman sildiği izlenebilir.</summary>
public class DeleteAuditLogsCommand : IRequest<int>, ISecuredRequest, ITransactionalRequest
{
    public const string DeletionText = "log kaydı silindi:";

    public List<long> Ids { get; set; } = [];
    string[] ISecuredRequest.Roles => [AuditLogsOperationClaims.Delete];

    public class Validator : AbstractValidator<DeleteAuditLogsCommand>
    {
        public Validator() =>
            RuleFor(x => x.Ids).Must(x => x.Count is > 0 and <= 200).WithMessage("En az 1, en fazla 200 kayıt seçin.");
    }

    public class Handler(ILogRepository logs, IAuditLogger audit) : IRequestHandler<DeleteAuditLogsCommand, int>
    {
        public async Task<int> Handle(DeleteAuditLogsCommand request, CancellationToken cancellationToken)
        {
            List<Log> items = await logs.Query().Where(x => request.Ids.Contains(x.Id) && !x.Text.Contains(DeletionText)).ToListAsync(cancellationToken);
            if (items.Count == 0)
                throw new BusinessException("Silinebilecek kayıt seçilmedi. Log silme kayıtları silinemez.");
            await logs.DeleteRangeAsync(items, cancellationToken: cancellationToken);
            await audit.AddAsync(
                $"adlı kullanıcı tarafından {items.Count} {DeletionText} {string.Join(", ", items.Select(x => "#" + x.Id))}",
                cancellationToken: cancellationToken
            );
            return items.Count;
        }
    }
}
