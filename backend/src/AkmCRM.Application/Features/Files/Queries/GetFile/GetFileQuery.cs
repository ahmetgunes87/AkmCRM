using AkmCRM.Application.Features.PersonnelFiles;

namespace AkmCRM.Application.Features.Files;

/// <summary>Yüklenmiş dosyanın fiziksel yolunu, erişim yetkisini doğrulayarak döner.</summary>
public class GetFileQuery : IRequest<string>, ISecuredRequest
{
    public string Path { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [];

    public class Handler(IFileStorage storage, ICurrentUser currentUser) : IRequestHandler<GetFileQuery, string>
    {
        private static readonly string[] SharedFolders =
            [StorageFolders.ProfilePhotos, StorageFolders.Announcements, StorageFolders.CollectionData, StorageFolders.Employees];

        public Task<string> Handle(GetFileQuery request, CancellationToken cancellationToken)
        {
            string[] parts = request.Path.Split('/', '\\');
            bool allowed = parts switch
            {
                _ when parts.Any(x => x is "" or "." or ".." || x.Contains(':')) => false,
                [var folder, _] => SharedFolders.Contains(folder),
                // Masraf fişleri ve sağlık raporları kişiye özeldir.
                [StorageFolders.Costs, var owner, _] => IsOwner(owner) || currentUser.Has(PersonnelCostsOperationClaims.Read),
                [StorageFolders.Reports, var owner, _] => IsOwner(owner) || currentUser.Has(PersonnelPermitsOperationClaims.Read),
                // Özlük belgeleri yalnızca yetkililerce görülür.
                [StorageFolders.PersonnelDocuments, _, _] => currentUser.Has(PersonnelFilesOperationClaims.Read),
                _ => false,
            };
            Guard.Authorize(allowed);
            return Task.FromResult(storage.Resolve(string.Join('/', parts)).EnsureFound("Dosya"));
        }

        private bool IsOwner(string owner) => owner == currentUser.Id.ToString();
    }
}
