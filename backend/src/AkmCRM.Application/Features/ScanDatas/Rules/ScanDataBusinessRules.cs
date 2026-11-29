namespace AkmCRM.Application.Features.ScanDatas;

public class ScanDataBusinessRules(IScanDataRepository scans, IDistrictRepository districts, ICurrentUser currentUser) : BaseBusinessRules
{
    /// <summary>Kendi kaydı için ScanDatas, başkasının kaydı için AllScanDatas yetkisi gerekir.</summary>
    public async Task CurrentUserCanAccess(long id, string ownClaim, string allClaim, CancellationToken cancellationToken)
    {
        int? owner = await scans.Query().Where(x => x.Id == id).Select(x => (int?)x.CreateUserId).FirstOrDefaultAsync(cancellationToken);
        if (owner is null)
            throw new NotFoundException("Tarama verisi bulunamadı.");
        Guard.Authorize(currentUser.Has(allClaim) || (owner == currentUser.Id && currentUser.Has(ownClaim)));
    }

    public async Task LocationMustBeConsistent(int cityId, int townId, int districtId, CancellationToken cancellationToken)
    {
        bool valid = await districts.Query().AnyAsync(x => x.Id == districtId && x.TownId == townId && x.Town.CityId == cityId, cancellationToken);
        if (!valid)
            throw new BusinessException("Seçilen il, ilçe ve mahalle birbiriyle uyumlu değil.");
    }
}
