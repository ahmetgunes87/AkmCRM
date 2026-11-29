namespace AkmCRM.Application.Features.Advances;

public class ExportAdvancesQuery : PersonnelQuery, IRequest<byte[]>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PersonnelAdvancesOperationClaims.Read];

    public class Handler(IAdvanceRepository advances, IExcelExporter excel) : IRequestHandler<ExportAdvancesQuery, byte[]>
    {
        public async Task<byte[]> Handle(ExportAdvancesQuery request, CancellationToken cancellationToken)
        {
            List<AdvanceDto> items = await GetPersonnelAdvancesQuery.Filter(advances.Query(), request).ToListAsync(cancellationToken);
            return excel.Export(
                "Avanslar",
                ["Id", "Kullanıcı", "Talep Tarihi", "Tutar", "Açıklama", "Durum", "Yanıtlayan", "Yanıt"],
                items.Select(x => new object?[]
                {
                    x.Id, x.RequestUserFullName, x.RequestDate, x.Amount, x.Explanation,
                    PagingExtensions.StatusText(x.Status, "Ödendi", "Ödeme Bekliyor"), x.ResponseUserFullName, x.ResponseMessage,
                })
            );
        }
    }
}
