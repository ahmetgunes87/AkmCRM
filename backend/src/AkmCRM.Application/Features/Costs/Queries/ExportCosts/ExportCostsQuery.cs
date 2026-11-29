namespace AkmCRM.Application.Features.Costs;

public class ExportCostsQuery : CostFilterQuery, IRequest<byte[]>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PersonnelCostsOperationClaims.Read];

    public class Handler(ICostRepository costs, IExcelExporter excel) : IRequestHandler<ExportCostsQuery, byte[]>
    {
        public async Task<byte[]> Handle(ExportCostsQuery request, CancellationToken cancellationToken)
        {
            List<CostDto> items = await request.Apply(costs.Query()).ToListAsync(cancellationToken);
            return excel.Export(
                "Masraflar",
                ["Id", "Kullanıcı", "Masraf Tipi", "Talep Tarihi", "Fatura Tarihi", "Fatura No", "Kdv", "Tutar", "Açıklama", "Durum", "Yanıtlayan"],
                items.Select(x => new object?[]
                {
                    x.Id, x.RequestUserFullName, EnumNames.Of<EnumItem.CostType>(x.CostType), x.RequestDate, x.InvoiceDate,
                    x.InvoiceNumber, x.Vat, x.Amount, x.Explanation, PagingExtensions.StatusText(x.Status), x.ResponseUserFullName,
                })
            );
        }
    }
}
