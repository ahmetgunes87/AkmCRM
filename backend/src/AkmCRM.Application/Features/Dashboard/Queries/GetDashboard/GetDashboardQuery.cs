using AkmCRM.Application.Features.Announcements;

namespace AkmCRM.Application.Features.Dashboard;

public class GetDashboardQuery : IRequest<DashboardDto>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(
        IScanDataRepository scans,
        IUserRepository users,
        IUserDetailRepository details,
        IEmployeeOfTheMonthRepository employees,
        ICollectionDataRepository collections,
        IAnnouncementRepository announcements,
        IPermitRepository permits,
        ICurrentUser currentUser
    ) : IRequestHandler<GetDashboardQuery, DashboardDto>
    {
        public async Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken cancellationToken)
        {
            DateTime now = Clock.Now;
            DateTime previous = now.AddMonths(-1);

            DashboardTotalsDto? totals = null;
            if (currentUser.Has(DashboardTotalsOperationClaims.Read))
                totals = new DashboardTotalsDto(
                    await scans.Query().CountAsync(cancellationToken),
                    await scans.Query().SumAsync(x => x.ElevatorCount, cancellationToken),
                    await users.Query().CountAsync(x => x.IsActive, cancellationToken)
                );

            var monthEmployees = await employees.Query()
                .Where(x => x.Year == previous.Year && x.Month == previous.Month)
                .OrderByDescending(x => x.Id)
                .Select(x => new DashboardEmployeeDto(x.Id, x.User.FullName, x.Image))
                .ToListAsync(cancellationToken);

            var monthCollections = await collections.Query()
                .Where(x => x.Year == previous.Year && x.Month == previous.Month)
                .Select(x => new { x.DataType, x.Image })
                .ToListAsync(cancellationToken);

            var activeAnnouncements = await announcements.Query().AsNoTracking()
                .Where(x => x.Status)
                .OrderByDescending(x => x.Id)
                .Take(20)
                .Select(AnnouncementDto.Projection)
                .ToListAsync(cancellationToken);

            var upcoming = await permits.Query()
                .Where(x => x.Status == true && x.EndDate > now)
                .OrderBy(x => x.StartDate)
                .Select(x => new DashboardPermitDto(x.Id, x.RequestUser.FullName, x.PermitType, x.StartDate, x.EndDate, x.StartDate <= now))
                .ToListAsync(cancellationToken);

            var people = await details.Query()
                .Where(x => x.User.IsActive && (x.DateOfBirth.Month == now.Month || x.StartDateOfWork.Month == now.Month))
                .Select(x => new { x.User.FullName, x.DateOfBirth, x.StartDateOfWork })
                .ToListAsync(cancellationToken);
            List<SpecialDayDto> specialDays =
            [
                .. people.Where(x => x.DateOfBirth.Month == now.Month)
                    .Select(x => new SpecialDayDto(x.FullName, "birthday", x.DateOfBirth.Day, now.Month, null)),
                .. people.Where(x => x.StartDateOfWork.Month == now.Month)
                    .Select(x => new SpecialDayDto(x.FullName, "anniversary", x.StartDateOfWork.Day, now.Month, now.Year - x.StartDateOfWork.Year)),
            ];

            return new DashboardDto(
                totals,
                previous.Year,
                previous.Month,
                monthEmployees,
                monthCollections.FirstOrDefault(x => x.DataType == (byte)EnumItem.DataType.Il)?.Image,
                monthCollections.FirstOrDefault(x => x.DataType == (byte)EnumItem.DataType.Elden)?.Image,
                activeAnnouncements,
                upcoming,
                specialDays.OrderBy(x => x.Day).ToList()
            );
        }
    }
}
