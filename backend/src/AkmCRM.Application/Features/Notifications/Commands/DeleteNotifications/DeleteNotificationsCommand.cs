namespace AkmCRM.Application.Features.Notifications;

/// <summary>Id verilmezse kullanıcının okunmuş bildirimleri silinir.</summary>
public class DeleteNotificationsCommand : IRequest, ISecuredRequest
{
    public int? Id { get; set; }
    string[] ISecuredRequest.Roles => [];

    public class Handler(INotificationRepository notifications, ICurrentUser currentUser) : IRequestHandler<DeleteNotificationsCommand>
    {
        public async Task Handle(DeleteNotificationsCommand request, CancellationToken cancellationToken)
        {
            DateTime now = Clock.Now;
            await notifications.Query()
                .Where(x => x.UserId == currentUser.Id && (request.Id == null ? x.ReadDate != null : x.Id == request.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.DeletedDate, now), cancellationToken);
        }
    }
}
