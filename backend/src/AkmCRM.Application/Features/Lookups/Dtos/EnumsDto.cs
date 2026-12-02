namespace AkmCRM.Application.Features.Lookups;

public record EnumsDto(
    List<LookupItem> PermitTypes,
    List<LookupItem> CostTypes,
    List<LookupItem> VatRates,
    List<LookupItem> TagColors,
    List<LookupItem> Experiences,
    List<LookupItem> DataTypes,
    List<LookupItem> Months,
    List<LookupItem> Priorities,
    List<LookupItem> PersonnelDocumentTypes
);
