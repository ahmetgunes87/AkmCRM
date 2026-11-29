namespace AkmCRM.Application.Features.ScanDatas;

public class GetScanDataByIdQuery : IRequest<ScanDataDto>, ISecuredRequest
{
    public long Id { get; set; }
    string[] ISecuredRequest.Roles => [ScanDatasOperationClaims.Read, AllScanDatasOperationClaims.Read];

    public class Handler(IScanDataRepository scans, ScanDataBusinessRules rules) : IRequestHandler<GetScanDataByIdQuery, ScanDataDto>
    {
        public async Task<ScanDataDto> Handle(GetScanDataByIdQuery request, CancellationToken cancellationToken)
        {
            await rules.CurrentUserCanAccess(request.Id, ScanDatasOperationClaims.Read, AllScanDatasOperationClaims.Read, cancellationToken);
            return await scans.Query().Where(x => x.Id == request.Id).Select(ScanDataDto.Projection).FirstAsync(cancellationToken);
        }
    }
}
