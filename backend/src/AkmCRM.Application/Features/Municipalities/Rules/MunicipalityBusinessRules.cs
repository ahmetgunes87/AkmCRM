namespace AkmCRM.Application.Features.Municipalities;

public class MunicipalityBusinessRules(IMunicipalityRepository municipalities, ITownRepository towns) : BaseBusinessRules
{
    public async Task TownMustExist(int townId, CancellationToken cancellationToken)
    {
        if (!await towns.AnyAsync(x => x.Id == townId, cancellationToken: cancellationToken))
            throw new BusinessException("Seçilen ilçe bulunamadı.");
    }

    public async Task TownMustBeUnused(int townId, int exceptId, CancellationToken cancellationToken)
    {
        string? existing = await municipalities.Query().Where(x => x.TownId == townId && x.Id != exceptId).Select(x => x.Name).FirstOrDefaultAsync(cancellationToken);
        if (existing is not null)
            throw new BusinessException($"Bu ilçe için {existing} zaten kayıtlı.");
    }
}
