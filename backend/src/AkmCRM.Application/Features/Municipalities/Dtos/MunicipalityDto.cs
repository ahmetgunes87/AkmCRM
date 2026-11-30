namespace AkmCRM.Application.Features.Municipalities;

public record MunicipalityDto(int Id, string Name, int CityId, string CityName, int TownId, string TownName, bool Status);
