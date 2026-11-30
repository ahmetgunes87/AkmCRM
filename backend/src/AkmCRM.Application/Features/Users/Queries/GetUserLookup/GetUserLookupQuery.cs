namespace AkmCRM.Application.Features.Users.Queries;

/// <summary>Seçim listeleri için kullanıcılar. Admin hesapları listelenmez.</summary>
public class GetUserLookupQuery : IRequest<List<UserLookupDto>>, ISecuredRequest
{
    public bool ActiveOnly { get; set; }
    /// <summary>Yalnızca tarama verisi girmiş kullanıcılar.</summary>
    public bool ScanUsersOnly { get; set; }
    string[] ISecuredRequest.Roles => [];

    public class Handler(IUserRepository users, IScanDataRepository scans) : IRequestHandler<GetUserLookupQuery, List<UserLookupDto>>
    {
        public Task<List<UserLookupDto>> Handle(GetUserLookupQuery request, CancellationToken cancellationToken)
        {
            IQueryable<User> query = users.Query().Where(x => x.DeletedDate == null && x.UserRoles.Any(r => r.Role.Name != RoleNames.Admin));
            if (request.ScanUsersOnly)
                query = query.Where(x => scans.Query().Any(s => s.CreateUserId == x.Id));
            if (request.ActiveOnly)
                query = query.Where(x => x.IsActive);
            return query
                .OrderByDescending(x => x.IsActive)
                .ThenBy(x => x.FullName)
                .Select(x => new UserLookupDto(x.Id, x.FullName, x.IsActive))
                .ToListAsync(cancellationToken);
        }
    }
}
