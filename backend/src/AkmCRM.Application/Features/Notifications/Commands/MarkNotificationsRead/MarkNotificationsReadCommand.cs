namespace AkmCRM.Application.Features.Notifications;

/// <summary>Id verilmezse kullanıcının bütün bildirimleri okundu sayılır.</summary>
public class MarkNotificationsReadCommand : IRequest, ISecuredRequest
{
    public int? Id { get; set; }
    string[] ISecuredRequest.Roles => [];

    public class Handler(INotificationRepository notifications, ICurrentUser currentUser) : IRequestHandler<MarkNotificationsReadCommand>
    {
        public async Task Handle(MarkNotificationsReadCommand request, CancellationToken cancellationToken)
        {
            DateTime now = Clock.Now;
            await notifications.Query()
                .Where(x => x.UserId == currentUser.Id && x.ReadDate == null && (request.Id == null || x.Id == request.Id))
                .ExecuteUpdateAsync(s => s.SetProperty(x => x.ReadDate, now), cancellationToken);
        }
    }
}
