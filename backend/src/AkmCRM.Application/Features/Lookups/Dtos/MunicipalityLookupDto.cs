namespace AkmCRM.Application.Features.Lookups;

/// <summary>Tarama verisi filtresinde kullanılır; kimlik olarak ilçe taşınır.</summary>
public record MunicipalityLookupDto(int TownId, string Name, bool Status);
