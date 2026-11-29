namespace AkmCRM.Application.Features.Permits;

/// <summary>Aktif personelin kalan izin ve izin durum özeti.</summary>
public class GetPermitTableQuery : IRequest<List<PermitTableRowDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PermitTableOperationClaims.Read];

    public class Handler(IUserRepository users, IPermitRepository permits, PermitBusinessRules rules) : IRequestHandler<GetPermitTableQuery, List<PermitTableRowDto>>
    {
        public async Task<List<PermitTableRowDto>> Handle(GetPermitTableQuery request, CancellationToken cancellationToken)
        {
            var people = await users.Query().Where(x => x.IsActive).OrderBy(x => x.FullName)
                .Select(x => new { x.Id, x.FullName, x.Email }).ToListAsync(cancellationToken);
            List<int> ids = people.Select(x => x.Id).ToList();
            Dictionary<int, int> remaining = await rules.GetRemainingAnnualLeaveDays(ids, cancellationToken);
            var counts = await permits.Query().Where(x => ids.Contains(x.RequestUserId))
                .GroupBy(x => new { x.RequestUserId, x.Status })
                .Select(g => new { g.Key.RequestUserId, g.Key.Status, Count = g.Count() }).ToListAsync(cancellationToken);
            int CountOf(int userId, bool? status) => counts.FirstOrDefault(x => x.RequestUserId == userId && x.Status == status)?.Count ?? 0;

            return people.Select(x => new PermitTableRowDto(
                x.Id, x.FullName, x.Email, remaining.GetValueOrDefault(x.Id),
                CountOf(x.Id, true), CountOf(x.Id, null), CountOf(x.Id, false))).ToList();
        }
    }
}
