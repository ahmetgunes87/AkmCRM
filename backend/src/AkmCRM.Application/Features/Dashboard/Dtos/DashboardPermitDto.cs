using AkmCRM.Application.Features.Announcements;

namespace AkmCRM.Application.Features.Dashboard;

public record DashboardPermitDto(int Id, string FullName, int PermitType, DateTime StartDate, DateTime EndDate, bool IsOnLeave);
