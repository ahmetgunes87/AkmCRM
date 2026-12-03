namespace AkmCRM.Application.Features.PersonnelFiles;

/// <summary>Belgeyi siler. Kayıt geçmiş için yumuşak silinir; dosya diskten kaldırılır.</summary>
public class DeletePersonnelDocumentCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [PersonnelFilesOperationClaims.Delete];

    public class Handler(IPersonnelDocumentRepository documents, IUserRepository users, IFileStorage storage, IAuditLogger audit, NotificationService notifications) : IRequestHandler<DeletePersonnelDocumentCommand>
    {
        public async Task Handle(DeletePersonnelDocumentCommand request, CancellationToken cancellationToken)
        {
            PersonnelDocument item = (await documents.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Belge");
            string fullName = await users.Query().Where(x => x.Id == item.UserId).Select(x => x.FullName).FirstAsync(cancellationToken);
            await documents.DeleteAsync(item, cancellationToken: cancellationToken);
            storage.Delete(SavePersonnelDocumentCommand.Handler.Folder(item.UserId), item.FileName);
            await SavePersonnelDocumentCommand.Handler.WithdrawRemindersAsync(notifications, item.Id, cancellationToken);
            await audit.AddAsync(
                LogOperations.Delete,
                LogModules.PersonnelFiles,
                $"adlı kullanıcı tarafından {fullName} personelinin özlük dosyasından {PersonnelDocumentTypes.Name(item.DocumentType, item.Title)} belgesi silindi.",
                cancellationToken: cancellationToken
            );
        }
    }
}
