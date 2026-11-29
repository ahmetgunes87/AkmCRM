namespace AkmCRM.Application.Features.Permits;

public class ExportPermitsQuery : PermitFilterQuery, IRequest<byte[]>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PersonnelPermitsOperationClaims.Read];

    public class Handler(IPermitRepository permits, IExcelExporter excel) : IRequestHandler<ExportPermitsQuery, byte[]>
    {
        public async Task<byte[]> Handle(ExportPermitsQuery request, CancellationToken cancellationToken)
        {
            List<PermitDto> items = await request.Apply(permits.Query()).ToListAsync(cancellationToken);
            return excel.Export(
                "İzinler",
                ["Id", "Kullanıcı", "İzin Tipi", "Talep Tarihi", "Başlangıç", "Bitiş", "Durum", "Talep Mesajı", "Yanıtlayan", "Yanıt"],
                items.Select(x => new object?[]
                {
                    x.Id, x.RequestUserFullName, EnumNames.Of<EnumItem.PermitType>(x.PermitType), x.RequestDate, x.StartDate, x.EndDate,
                    PagingExtensions.StatusText(x.Status), x.RequestMessage, x.ResponseUserFullName, x.ResponseMessage,
                })
            );
        }
    }
}
