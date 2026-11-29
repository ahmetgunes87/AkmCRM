using AkmCRM.Application.Features.Announcements;

namespace AkmCRM.Application.Features.Dashboard;

public record DashboardDto(
    DashboardTotalsDto? Totals,
    int PeriodYear,
    int PeriodMonth,
    List<DashboardEmployeeDto> Employees,
    string? CityDataImage,
    string? CashDataImage,
    List<AnnouncementDto> Announcements,
    List<DashboardPermitDto> Permits,
    List<SpecialDayDto> SpecialDays
);
