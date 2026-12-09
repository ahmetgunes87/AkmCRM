namespace AkmCRM.Application.Features.Users.Queries;

public class GetUserByIdQuery : IRequest<UserDto>, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [UsersOperationClaims.Read];

    public class Handler(IUserRepository users) : IRequestHandler<GetUserByIdQuery, UserDto>
    {
        public async Task<UserDto> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            DateTime now = Clock.Now;
            return (
                await users
                    .Query()
                    .Where(x => x.Id == request.Id && x.DeletedDate == null)
                    .Select(x => new UserDto(x.Id, x.FullName, x.Email, x.ProfilePhoto, x.IsActive, x.CreatedDate, x.UpdatedDate, x.MustChangePassword,
                        x.LockoutEndDate > now ? x.LockoutEndDate : null))
                    .FirstOrDefaultAsync(cancellationToken)
            ).EnsureFound("Kullanıcı");
        }
    }
}
