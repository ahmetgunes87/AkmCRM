namespace AkmCRM.Application.Features.Users.Queries;

public class GetUserDetailQuery : IRequest<UserDetailDto?>, ISecuredRequest
{
    public int UserId { get; set; }
    string[] ISecuredRequest.Roles => [UserDetailsOperationClaims.Read];

    public class Handler(IUserDetailRepository details) : IRequestHandler<GetUserDetailQuery, UserDetailDto?>
    {
        public Task<UserDetailDto?> Handle(GetUserDetailQuery request, CancellationToken cancellationToken) =>
            details.Query().Where(x => x.Id == request.UserId && x.User.DeletedDate == null).Select(UserDetailDto.Projection).FirstOrDefaultAsync(cancellationToken);
    }
}
