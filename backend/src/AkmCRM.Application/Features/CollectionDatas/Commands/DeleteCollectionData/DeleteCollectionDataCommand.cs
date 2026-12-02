namespace AkmCRM.Application.Features.CollectionDatas;

public class DeleteCollectionDataCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [CollectionDatasOperationClaims.Delete];

    public class Handler(ICollectionDataRepository datas, IAuditLogger audit) : IRequestHandler<DeleteCollectionDataCommand>
    {
        public async Task Handle(DeleteCollectionDataCommand request, CancellationToken cancellationToken)
        {
            CollectionData item = (await datas.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound();
            await datas.DeleteAsync(item, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.CollectionDatas, $"adlı kullanıcı tarafından {item.Year} yılının {item.Month}. ayının tahsilat verisi silindi.", cancellationToken: cancellationToken);
        }
    }
}
