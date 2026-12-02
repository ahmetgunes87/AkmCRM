namespace AkmCRM.Application.Features.ScanDatas;

/// <summary>Id 0 ise ekler, değilse günceller.</summary>
public class SaveScanDataCommand : IRequest<long>, ISecuredRequest
{
    public long Id { get; set; }
    public int CityId { get; set; }
    public int TownId { get; set; }
    public int DistrictId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string BuildingNumber { get; set; } = string.Empty;
    public string BuildingName { get; set; } = string.Empty;
    public int ElevatorCount { get; set; }
    public string MaintenanceFirm { get; set; } = string.Empty;
    public string ManagerFullName { get; set; } = string.Empty;
    public DateTime? TagDate { get; set; }
    public int? TagColor { get; set; }
    public string? Contact { get; set; }
    public string? Explanation { get; set; }
    string[] ISecuredRequest.Roles => Id == 0 ? [ScanDatasOperationClaims.Create] : [ScanDatasOperationClaims.Update, AllScanDatasOperationClaims.Update];

    public class Validator : AbstractValidator<SaveScanDataCommand>
    {
        public Validator()
        {
            RuleFor(x => x.CityId).NotEmpty().WithMessage("'İl' Seçiniz.");
            RuleFor(x => x.TownId).NotEmpty().WithMessage("'İlçe' Seçiniz.");
            RuleFor(x => x.DistrictId).NotEmpty().WithMessage("'Mahalle' Seçiniz.");
            RuleFor(x => x.Street).NotEmpty().Length(2, 150);
            RuleFor(x => x.BuildingNumber).NotEmpty().Length(1, 20);
            RuleFor(x => x.BuildingName).NotEmpty().Length(2, 100);
            RuleFor(x => x.ElevatorCount).InclusiveBetween(1, 999);
            RuleFor(x => x.MaintenanceFirm).NotEmpty().Length(2, 100);
            RuleFor(x => x.ManagerFullName).NotEmpty().Length(3, 50);
        }
    }

    public class Handler(IScanDataRepository scans, ScanDataBusinessRules rules, ICurrentUser currentUser, IAuditLogger audit)
        : IRequestHandler<SaveScanDataCommand, long>
    {
        public async Task<long> Handle(SaveScanDataCommand request, CancellationToken cancellationToken)
        {
            bool isNew = request.Id == 0;
            await rules.LocationMustBeConsistent(request.CityId, request.TownId, request.DistrictId, cancellationToken);
            ScanData item;
            if (isNew)
                item = new ScanData { CreateUserId = currentUser.Id };
            else
            {
                await rules.CurrentUserCanAccess(request.Id, ScanDatasOperationClaims.Update, AllScanDatasOperationClaims.Update, cancellationToken);
                item = (await scans.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Tarama verisi");
                item.UpdateUserId = currentUser.Id;
            }
            item.CityId = request.CityId;
            item.TownId = request.TownId;
            item.DistrictId = request.DistrictId;
            item.Street = request.Street;
            item.BuildingNumber = request.BuildingNumber;
            item.BuildingName = request.BuildingName;
            item.ElevatorCount = request.ElevatorCount;
            item.MaintenanceFirm = request.MaintenanceFirm;
            item.ManagerFullName = request.ManagerFullName;
            item.TagDate = request.TagDate?.Date;
            item.TagColor = request.TagColor;
            item.Contact = request.Contact;
            item.Explanation = request.Explanation;
            if (isNew)
                await scans.AddAsync(item, cancellationToken);
            else
                await scans.UpdateAsync(item, cancellationToken);
            await audit.AddAsync(
                isNew ? LogOperations.Create : LogOperations.Update,
                LogModules.ScanDatas,
                $"adlı kullanıcı tarafından tarama verisi {AuditLabels.For(item)} {(isNew ? "eklendi" : "güncellendi")}.",
                cancellationToken: cancellationToken
            );
            return item.Id;
        }
    }
}
