using AkmCRM.Application.Features.Auth;

namespace AkmCRM.Application.Features.Account;

/// <summary>Oturumdaki kullanıcı ve güncel yetkileri.</summary>
public class GetMeQuery : IRequest<AuthUserDto>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(IUserRepository users, AuthTokenService tokens, ICurrentUser currentUser) : IRequestHandler<GetMeQuery, AuthUserDto>
    {
        public async Task<AuthUserDto> Handle(GetMeQuery request, CancellationToken cancellationToken)
        {
            User user = (await users.GetAsync(x => x.Id == currentUser.Id, enableTracking: false, cancellationToken: cancellationToken)).EnsureFound("Kullanıcı");
            return await tokens.CreateUserDtoAsync(user, cancellationToken);
        }
    }
}
