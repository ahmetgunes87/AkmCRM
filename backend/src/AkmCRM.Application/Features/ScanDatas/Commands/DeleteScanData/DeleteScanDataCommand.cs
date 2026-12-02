namespace AkmCRM.Application.Features.ScanDatas;

public class DeleteScanDataCommand : IRequest, ISecuredRequest
{
    public long Id { get; set; }
    string[] ISecuredRequest.Roles => [ScanDatasOperationClaims.Delete, AllScanDatasOperationClaims.Delete];

    public class Handler(IScanDataRepository scans, ScanDataBusinessRules rules, IAuditLogger audit) : IRequestHandler<DeleteScanDataCommand>
    {
        public async Task Handle(DeleteScanDataCommand request, CancellationToken cancellationToken)
        {
            await rules.CurrentUserCanAccess(request.Id, ScanDatasOperationClaims.Delete, AllScanDatasOperationClaims.Delete, cancellationToken);
            ScanData item = (await scans.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Tarama verisi");
            await scans.DeleteAsync(item, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.ScanDatas, $"adlı kullanıcı tarafından tarama verisi {AuditLabels.For(item)} silindi.", cancellationToken: cancellationToken);
        }
    }
}
