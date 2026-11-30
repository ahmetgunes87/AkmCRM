namespace AkmCRM.Application.Features.Users.Queries;

public class GetUsersQuery : PagedQuery, IRequest<GetListResponse<UserListItemDto>>, ISecuredRequest
{
    public bool? IsActive { get; set; }
    public int? RoleId { get; set; }
    string[] ISecuredRequest.Roles => [UsersOperationClaims.Read];

    public class Handler(IUserRepository users) : IRequestHandler<GetUsersQuery, GetListResponse<UserListItemDto>>
    {
        public Task<GetListResponse<UserListItemDto>> Handle(GetUsersQuery request, CancellationToken cancellationToken)
        {
            IQueryable<User> query = users.Query().AsNoTracking().Where(x => x.DeletedDate == null);
            if (request.IsActive is { } active)
                query = query.Where(x => x.IsActive == active);
            if (request.RoleId is { } roleId)
                query = query.Where(x => x.UserRoles.Any(r => r.RoleId == roleId));
            if (!string.IsNullOrWhiteSpace(request.Search))
                query = query.Where(x => x.FullName.Contains(request.Search) || x.Email.Contains(request.Search));
            return query
                .OrderByDescending(x => x.IsActive)
                .ThenBy(x => x.FullName)
                .ThenBy(x => x.Id)
                .Select(x => new UserListItemDto
                {
                    Id = x.Id,
                    FullName = x.FullName,
                    Email = x.Email,
                    ProfilePhoto = x.ProfilePhoto,
                    IsActive = x.IsActive,
                    Phone = x.UserDetail!.Phone,
                    Position = x.UserDetail!.Position,
                    StartDateOfWork = (DateTime?)x.UserDetail!.StartDateOfWork,
                    Roles = x.UserRoles.Select(r => r.Role.Name).ToList(),
                })
                .ToListResponseAsync(request, cancellationToken);
        }
    }
}
