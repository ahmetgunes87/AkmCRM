using AkmCRM.Application.Features.Users;

namespace AkmCRM.Application.Features.Account;

public class GetPersonalInformationQuery : IRequest<UserDetailDto?>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(IUserDetailRepository details, ICurrentUser currentUser)
        : IRequestHandler<GetPersonalInformationQuery, UserDetailDto?>
    {
        public Task<UserDetailDto?> Handle(GetPersonalInformationQuery request, CancellationToken cancellationToken) =>
            details.Query().Where(x => x.Id == currentUser.Id).Select(UserDetailDto.Projection).FirstOrDefaultAsync(cancellationToken);
    }
}
