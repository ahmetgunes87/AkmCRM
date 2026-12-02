namespace AkmCRM.Application.Features.Advances;

public record AdvanceSettingsDto(int LastRequestDay, int MaxSalaryPercent, string? UpdateUserFullName, DateTime? UpdatedDate, DateTime? Version);
