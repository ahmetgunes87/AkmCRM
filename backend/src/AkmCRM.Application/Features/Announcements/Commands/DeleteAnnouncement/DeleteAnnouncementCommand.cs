namespace AkmCRM.Application.Features.Announcements;

public class DeleteAnnouncementCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [AnnouncementsOperationClaims.Delete];

    public class Handler(IAnnouncementRepository announcements, IAuditLogger audit) : IRequestHandler<DeleteAnnouncementCommand>
    {
        public async Task Handle(DeleteAnnouncementCommand request, CancellationToken cancellationToken)
        {
            Announcement item = (await announcements.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Duyuru");
            await announcements.DeleteAsync(item, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Announcements, $"adlı kullanıcı tarafından #{item.Title} başlıklı duyuru silindi.", cancellationToken: cancellationToken);
        }
    }
}
