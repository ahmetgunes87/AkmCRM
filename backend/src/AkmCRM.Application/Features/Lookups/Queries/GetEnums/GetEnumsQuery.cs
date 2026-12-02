namespace AkmCRM.Application.Features.Lookups;

public class GetEnumsQuery : IRequest<EnumsDto>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler : IRequestHandler<GetEnumsQuery, EnumsDto>
    {
        private static readonly EnumsDto Value = new(
            List<EnumItem.PermitType>(),
            List<EnumItem.CostType>(),
            List<EnumItem.VatRate>(),
            Enum.GetValues<EnumItem.TagColor>().Select(x => new LookupItem((int)x, x.ToString())).ToList(),
            List<EnumItem.Experience>(),
            List<EnumItem.DataType>(),
            List<EnumItem.Months>(),
            List<EnumItem.PriorityLevel>(),
            List<EnumItem.PersonnelDocumentType>()
        );

        private static List<LookupItem> List<T>()
            where T : struct, Enum =>
            Enum.GetValues<T>().Select(x => new LookupItem(Convert.ToInt32(x), x.GetDisplayName())).ToList();

        public Task<EnumsDto> Handle(GetEnumsQuery request, CancellationToken cancellationToken) => Task.FromResult(Value);
    }
}
