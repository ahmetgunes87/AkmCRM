namespace AkmCRM.Application.Features.CollectionDatas;

public class GetCollectionDatasQuery : PagedQuery, IRequest<GetListResponse<CollectionDataDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [CollectionDatasOperationClaims.Read];

    public class Handler(ICollectionDataRepository datas) : IRequestHandler<GetCollectionDatasQuery, GetListResponse<CollectionDataDto>>
    {
        public Task<GetListResponse<CollectionDataDto>> Handle(GetCollectionDatasQuery request, CancellationToken cancellationToken) =>
            datas.Query().AsNoTracking().OrderByDescending(x => x.Id)
                .Select(x => new CollectionDataDto(x.Id, x.DataType, x.Year, x.Month, x.Image, x.CreateUser.FullName, x.CreatedDate))
                .ToListResponseAsync(request, cancellationToken);
    }
}
