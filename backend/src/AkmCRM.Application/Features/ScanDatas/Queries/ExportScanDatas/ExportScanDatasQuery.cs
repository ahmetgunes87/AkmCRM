namespace AkmCRM.Application.Features.ScanDatas;

public class ExportScanDatasQuery : ScanDataFilterQuery, IRequest<byte[]>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [AllScanDatasOperationClaims.Read];

    public class Handler(IScanDataRepository scans, ICurrentUser currentUser, IExcelExporter excel) : IRequestHandler<ExportScanDatasQuery, byte[]>
    {
        public async Task<byte[]> Handle(ExportScanDatasQuery request, CancellationToken cancellationToken)
        {
            List<ScanDataDto> items = await request.Apply(scans.Query(), currentUser).Select(ScanDataDto.Projection).ToListAsync(cancellationToken);
            return excel.Export(
                "Tarama Verileri",
                ["Id", "İl", "İlçe", "Mahalle", "Cadde/Sokak", "Bina", "No", "Yönetici", "Asansör Sayısı", "Bakım Firması",
                    "Etiket Tarihi", "Etiket Rengi", "İletişim Bilgisi", "Ekleme Tarihi", "Ekleyen Kullanıcı", "Açıklama"],
                items.Select(x => new object?[]
                {
                    x.Id, x.CityName, x.TownName, x.DistrictName, x.Street, x.BuildingName, x.BuildingNumber, x.ManagerFullName,
                    x.ElevatorCount, x.MaintenanceFirm, x.TagDate, ((EnumItem.TagColor)(x.TagColor ?? 0)).ToString(), x.Contact,
                    x.CreatedDate, x.UserFullName, x.Explanation,
                })
            );
        }
    }
}
