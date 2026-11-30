namespace AkmCRM.Application.Features.Notifications;

public class GetUnreadNotificationCountQuery : IRequest<int>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(INotificationRepository notifications, ICurrentUser currentUser) : IRequestHandler<GetUnreadNotificationCountQuery, int>
    {
        public Task<int> Handle(GetUnreadNotificationCountQuery request, CancellationToken cancellationToken) =>
            notifications.Query().CountAsync(x => x.UserId == currentUser.Id && x.ReadDate == null, cancellationToken);
    }
}
