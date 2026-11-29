using AkmCRM.Application.Features.Announcements;

namespace AkmCRM.Application.Features.Dashboard;

/// <summary>Doğum gününde yıl bilgisi paylaşılmaz; Years yalnızca iş yıl dönümünde doludur.</summary>
public record SpecialDayDto(string FullName, string Kind, int Day, int Month, int? Years);
