namespace AkmCRM.Application.Features.PersonnelFiles;

/// <summary>Özlük dosyasına belge ekler (Id 0) veya belgeyi günceller. Güncellemede dosya seçilmezse mevcut dosya korunur.</summary>
public class SavePersonnelDocumentCommand : IRequest<int>, ISecuredRequest
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public byte DocumentType { get; set; }
    public string? Title { get; set; }
    public DateTime? ExpirationDate { get; set; }
    public string? Explanation { get; set; }
    public IFormFile? File { get; set; }
    public DateTime? Version { get; set; }
    string[] ISecuredRequest.Roles => [Id == 0 ? PersonnelFilesOperationClaims.Create : PersonnelFilesOperationClaims.Update];

    public class Validator : AbstractValidator<SavePersonnelDocumentCommand>
    {
        public Validator()
        {
            RuleFor(x => x.DocumentType).Must(x => Enum.IsDefined((EnumItem.PersonnelDocumentType)x)).WithMessage("Belge türü seçiniz.");
            RuleFor(x => x.Title).MaximumLength(100).WithName("Belge adı");
            RuleFor(x => x.Title).NotEmpty().When(x => x.DocumentType == (byte)EnumItem.PersonnelDocumentType.Diger).WithMessage("'Diğer' türündeki belgenin adını yazınız.");
            RuleFor(x => x.Explanation).MaximumLength(500).WithName("Açıklama");
            RuleFor(x => x.ExpirationDate).InclusiveBetween(new DateTime(2000, 1, 1), new DateTime(2100, 12, 31)).When(x => x.ExpirationDate is not null).WithName("Geçerlilik tarihi");
            RuleFor(x => x.File).NotNull().When(x => x.Id == 0).WithMessage("Belge dosyasını yükleyiniz.");
        }
    }

    public class Handler(IPersonnelDocumentRepository documents, IUserRepository users, IFileStorage storage, ICurrentUser currentUser, IAuditLogger audit, NotificationService notifications)
        : IRequestHandler<SavePersonnelDocumentCommand, int>
    {
        public async Task<int> Handle(SavePersonnelDocumentCommand request, CancellationToken cancellationToken)
        {
            PersonnelDocument item;
            if (request.Id == 0)
                item = new PersonnelDocument { UserId = request.UserId, CreateUserId = currentUser.Id };
            else
            {
                item = (await documents.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Belge");
                Guard.SameVersion(item.UpdatedDate, request.Version);
                item.UpdateUserId = currentUser.Id;
            }
            string fullName = (await users.Query().Where(x => x.Id == item.UserId && x.DeletedDate == null).Select(x => x.FullName).FirstOrDefaultAsync(cancellationToken))
                .EnsureFound("Personel");

            string folder = Folder(item.UserId), oldFile = item.FileName;
            if (request.File is not null)
            {
                item.FileName = await storage.SaveDocumentAsync(request.File, folder, cancellationToken);
                item.OriginalName = OriginalName(request.File.FileName);
            }
            item.DocumentType = request.DocumentType;
            item.Title = string.IsNullOrWhiteSpace(request.Title) ? null : request.Title.Trim();
            bool dateChanged = request.Id != 0 && item.ExpirationDate != request.ExpirationDate?.Date;
            item.ExpirationDate = request.ExpirationDate?.Date;
            if (dateChanged)
                item.ReminderStage = PersonnelDocumentReminder.None;
            item.Explanation = string.IsNullOrWhiteSpace(request.Explanation) ? null : request.Explanation.Trim();
            try
            {
                if (request.Id == 0)
                    await documents.AddAsync(item, cancellationToken);
                else
                    await documents.UpdateAsync(item, cancellationToken);
            }
            catch
            {
                // Kayıt başarısızsa yeni yüklenen dosya sahipsiz kalmasın.
                if (request.File is not null)
                    storage.Delete(folder, item.FileName);
                throw;
            }
            if (request.Id != 0 && request.File is not null)
                storage.Delete(folder, oldFile);
            if (dateChanged)
                await WithdrawRemindersAsync(notifications, item.Id, cancellationToken);

            string name = PersonnelDocumentTypes.Name(item.DocumentType, item.Title);
            await audit.AddAsync(
                request.Id == 0 ? LogOperations.Create : LogOperations.Update,
                LogModules.PersonnelFiles,
                $"adlı kullanıcı tarafından {fullName} personelinin özlük dosyasında {name} belgesi {(request.Id == 0 ? "eklendi" : "güncellendi")}.",
                cancellationToken: cancellationToken
            );
            return item.Id;
        }

        public static async Task WithdrawRemindersAsync(NotificationService notifications, int documentId, CancellationToken cancellationToken)
        {
            await notifications.WithdrawAsync(NotificationType.DocumentExpiring, documentId, cancellationToken);
            await notifications.WithdrawAsync(NotificationType.DocumentExpired, documentId, cancellationToken);
        }

        public static string Folder(int userId) => $"{StorageFolders.PersonnelDocuments}/{userId}";

        private static string OriginalName(string? fileName)
        {
            string name = Path.GetFileName(fileName ?? "").Trim();
            if (name.Length == 0)
                return "belge";
            return name.Length > 200 ? name[..200] : name;
        }
    }
}
