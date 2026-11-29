namespace AkmCRM.Application.Features.Demands;

public class ExportDemandsQuery : DemandFilterQuery, IRequest<byte[]>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PersonnelDemandsOperationClaims.Read];

    public class Handler(IDemandRepository demands, IExcelExporter excel) : IRequestHandler<ExportDemandsQuery, byte[]>
    {
        public async Task<byte[]> Handle(ExportDemandsQuery request, CancellationToken cancellationToken)
        {
            List<DemandDto> items = await request.Apply(demands.Query()).ToListAsync(cancellationToken);
            return excel.Export(
                "Talepler",
                ["Id", "Kullanıcı", "Ürün", "Adet", "Talep Tarihi", "Açıklama", "Durum", "Yanıtlayan", "Yanıt"],
                items.Select(x => new object?[]
                {
                    x.Id, x.RequestUserFullName, x.ProductName, x.Amount, x.RequestDate, x.Explanation,
                    PagingExtensions.StatusText(x.Status), x.ResponseUserFullName, x.ResponseMessage,
                })
            );
        }
    }
}
