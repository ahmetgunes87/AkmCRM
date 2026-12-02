namespace AkmCRM.Application.Features.Announcements;

/// <summary>Id 0 ise ekler, değilse günceller.</summary>
public class SaveAnnouncementCommand : IRequest<int>, ISecuredRequest
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string? Explanation { get; set; }
    public bool Status { get; set; }
    public IFormFile? Image { get; set; }
    string[] ISecuredRequest.Roles => [Id == 0 ? AnnouncementsOperationClaims.Create : AnnouncementsOperationClaims.Update];

    public class Validator : AbstractValidator<SaveAnnouncementCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Title).NotEmpty().Length(3, 150);
            RuleFor(x => x.Date).NotEmpty();
        }
    }

    public class Handler(IAnnouncementRepository announcements, IFileStorage storage, ICurrentUser currentUser, IAuditLogger audit)
        : IRequestHandler<SaveAnnouncementCommand, int>
    {
        public async Task<int> Handle(SaveAnnouncementCommand request, CancellationToken cancellationToken)
        {
            bool isNew = request.Id == 0;
            Announcement item = isNew
                ? new Announcement { CreateUserId = currentUser.Id }
                : (await announcements.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Duyuru");

            string? oldImage = null;
            if (request.Image is not null)
            {
                oldImage = item.Image;
                item.Image = await storage.SaveImageAsync(request.Image, StorageFolders.Announcements, 1000, 800, cancellationToken);
            }
            item.Title = request.Title.Trim();
            item.Date = request.Date.Date;
            item.Explanation = request.Explanation;
            item.Status = request.Status;
            if (isNew)
                await announcements.AddAsync(item, cancellationToken);
            else
            {
                item.UpdateUserId = currentUser.Id;
                await announcements.UpdateAsync(item, cancellationToken);
            }
            storage.Delete(StorageFolders.Announcements, oldImage);
            await audit.AddAsync(
                isNew ? LogOperations.Create : LogOperations.Update,
                LogModules.Announcements,
                $"adlı kullanıcı tarafından #{item.Title} başlıklı duyuru {(isNew ? "eklendi" : "güncellendi")}.",
                cancellationToken: cancellationToken
            );
            return item.Id;
        }
    }
}
