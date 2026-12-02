namespace AkmCRM.Application.Features.Advances;

/// <summary>Avans kuralını (son talep günü, maaş oranı) herkes için değiştirir. Yalnızca Admin.</summary>
public class UpdateAdvanceSettingsCommand : IRequest, ISecuredRequest
{
    public int LastRequestDay { get; set; }
    public int MaxSalaryPercent { get; set; }
    public DateTime? Version { get; set; }
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Validator : AbstractValidator<UpdateAdvanceSettingsCommand>
    {
        public Validator()
        {
            RuleFor(x => x.LastRequestDay).InclusiveBetween(1, 31).WithName("Son talep günü");
            RuleFor(x => x.MaxSalaryPercent).InclusiveBetween(1, 100).WithName("Maaş oranı");
        }
    }

    public class Handler(IAdvanceSettingRepository settings, ICurrentUser currentUser, IAuditLogger audit) : IRequestHandler<UpdateAdvanceSettingsCommand>
    {
        public async Task Handle(UpdateAdvanceSettingsCommand request, CancellationToken cancellationToken)
        {
            AdvanceSetting? setting = await settings.GetAsync(x => x.Id == AdvanceSetting.SingletonId, cancellationToken: cancellationToken);
            Guard.SameVersion(setting?.UpdatedDate, request.Version);
            string before = setting is null
                ? Describe(AdvanceBusinessRules.DefaultLastRequestDay, AdvanceBusinessRules.DefaultMaxSalaryPercent)
                : Describe(setting.LastRequestDay, setting.MaxSalaryPercent);

            bool isNew = setting is null;
            setting ??= new AdvanceSetting { Id = AdvanceSetting.SingletonId };
            setting.LastRequestDay = (byte)request.LastRequestDay;
            setting.MaxSalaryPercent = (byte)request.MaxSalaryPercent;
            setting.UpdateUserId = currentUser.Id;
            if (isNew)
                await settings.AddAsync(setting, cancellationToken);
            else
                await settings.UpdateAsync(setting, cancellationToken);

            string after = Describe(setting.LastRequestDay, setting.MaxSalaryPercent);
            await audit.AddAsync(LogOperations.Update, LogModules.Advances, $"adlı kullanıcı avans kuralını güncelledi ({before} → {after}).", cancellationToken: cancellationToken);
        }

        private static string Describe(int day, int percent) => $"son talep günü {day}, maaş oranı %{percent}";
    }
}
