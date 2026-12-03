namespace AkmCRM.Application.Features.Notifications;

/// <summary>Günlük hatırlatmaları beklemeden çalıştırır (yalnızca Admin). Aynı gün tekrar çalışması yinelenen bildirim üretmez.</summary>
public class RunRemindersCommand : IRequest<int>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [RoleNames.Admin];

    public class Handler(ReminderService reminders) : IRequestHandler<RunRemindersCommand, int>
    {
        public Task<int> Handle(RunRemindersCommand request, CancellationToken cancellationToken) => reminders.RunAsync(Clock.Now, cancellationToken);
    }
}
