namespace AkmCRM.Application.Features.Advances;

/// <summary>Geçerli avans kuralı; talep formundaki bilgilendirme metinleri için de kullanılır.</summary>
public class GetAdvanceSettingsQuery : IRequest<AdvanceSettingsDto>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [MyAdvancesOperationClaims.Read, MyAdvancesOperationClaims.Create, PersonnelAdvancesOperationClaims.Read];

    public class Handler(AdvanceBusinessRules rules, IUserRepository users) : IRequestHandler<GetAdvanceSettingsQuery, AdvanceSettingsDto>
    {
        public async Task<AdvanceSettingsDto> Handle(GetAdvanceSettingsQuery request, CancellationToken cancellationToken)
        {
            AdvanceSetting setting = await rules.GetSettingsAsync(cancellationToken);
            string? updatedBy = setting.UpdateUserId is int id
                ? await users.Query().Where(x => x.Id == id).Select(x => x.FullName).FirstOrDefaultAsync(cancellationToken)
                : null;
            return new AdvanceSettingsDto(setting.LastRequestDay, setting.MaxSalaryPercent, updatedBy, setting.UpdatedDate, setting.UpdatedDate);
        }
    }
}
