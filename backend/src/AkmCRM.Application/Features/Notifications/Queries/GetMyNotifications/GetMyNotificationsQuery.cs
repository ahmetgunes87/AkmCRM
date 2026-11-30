namespace AkmCRM.Application.Features.Notifications;

public class GetMyNotificationsQuery : PagedQuery, IRequest<GetListResponse<NotificationDto>>, ISecuredRequest
{
    public bool UnreadOnly { get; set; }
    string[] ISecuredRequest.Roles => [];

    public class Handler(INotificationRepository notifications, ICurrentUser currentUser) : IRequestHandler<GetMyNotificationsQuery, GetListResponse<NotificationDto>>
    {
        public Task<GetListResponse<NotificationDto>> Handle(GetMyNotificationsQuery request, CancellationToken cancellationToken) =>
            notifications.Query().AsNoTracking()
                .Where(x => x.UserId == currentUser.Id && (!request.UnreadOnly || x.ReadDate == null))
                .OrderByDescending(x => x.Id)
                .Select(x => new NotificationDto(x.Id, x.Type, x.Title, x.Message, x.Path, x.CreatedDate, x.ReadDate != null))
                .ToListResponseAsync(request, cancellationToken);
    }
}
