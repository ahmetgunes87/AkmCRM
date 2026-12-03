namespace AkmCRM.Application.Features.Announcements;

/// <summary>Toplu yayına alma (aktif) veya taslağa çekme (pasif).</summary>
public class SetAnnouncementsStatusCommand : BulkStatusCommand, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [AnnouncementsOperationClaims.Update];

    public class Validator : BaseValidator<SetAnnouncementsStatusCommand>;

    public class Handler(IAnnouncementRepository announcements, ICurrentUser currentUser, IAuditLogger audit) : IRequestHandler<SetAnnouncementsStatusCommand, int>
    {
        public async Task<int> Handle(SetAnnouncementsStatusCommand request, CancellationToken cancellationToken)
        {
            List<Announcement> items = await announcements.Query()
                .Where(x => request.Ids.Contains(x.Id) && x.Status != request.Status).ToListAsync(cancellationToken);
            if (items.Count == 0)
                return 0;
            foreach (Announcement item in items)
            {
                item.Status = request.Status;
                item.UpdateUserId = currentUser.Id;
            }
            await announcements.UpdateRangeAsync(items, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Announcements,
                BulkStatus.LogText("duyuru", request.Status ? "yayına alındı" : "taslağa alındı", items.Select(x => AuditLabels.Format(x.Id, x.Title)).ToList()),
                cancellationToken: cancellationToken);
            return items.Count;
        }
    }
}
