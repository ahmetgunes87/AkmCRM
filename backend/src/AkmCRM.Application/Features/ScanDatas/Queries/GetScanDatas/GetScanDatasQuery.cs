namespace AkmCRM.Application.Features.ScanDatas;

public class GetScanDatasQuery : ScanDataFilterQuery, IRequest<GetListResponse<ScanDataDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [ScanDatasOperationClaims.Read, AllScanDatasOperationClaims.Read];

    public class Handler(IScanDataRepository scans, ICurrentUser currentUser) : IRequestHandler<GetScanDatasQuery, GetListResponse<ScanDataDto>>
    {
        public Task<GetListResponse<ScanDataDto>> Handle(GetScanDatasQuery request, CancellationToken cancellationToken) =>
            request.Apply(scans.Query(), currentUser).Select(ScanDataDto.Projection).ToListResponseAsync(request, cancellationToken);
    }
}
