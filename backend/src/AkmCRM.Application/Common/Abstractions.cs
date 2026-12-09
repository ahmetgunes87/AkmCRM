using Microsoft.AspNetCore.Http;

namespace AkmCRM.Application.Common;

public interface ICurrentUser
{
    int Id { get; }
    bool IsAdmin { get; }

    /// <summary>İsteği yapan oturumun kimliği (erişim jetonundaki oturum claim'i).</summary>
    Guid? SessionId { get; }

    /// <summary>Yetkiye sahip veya Admin.</summary>
    bool Has(string operationClaim);
}

public interface IAuditLogger
{
    /// <summary>Logs tablosuna kullanıcı hareketi yazar.</summary>
    /// <param name="operation"><see cref="Domain.Constants.LogOperations"/></param>
    /// <param name="module"><see cref="Domain.Constants.LogModules"/></param>
    Task AddAsync(string operation, string module, string text, int? userId = null, CancellationToken cancellationToken = default);

    /// <param name="userId">E-posta kayıtlı bir kullanıcıya ait değilse null.</param>
    Task AddFailedLoginAsync(string text, int? userId);
}

public interface IFileStorage
{
    /// <summary>jpg/png görseli doğrular, küçültür ve JPEG olarak kaydeder; dosya adını döner.</summary>
    Task<string> SaveImageAsync(IFormFile file, string folder, int maxWidth, int maxHeight, CancellationToken cancellationToken);

    /// <summary>jpg/png görsel veya pdf kaydeder; dosya adını döner.</summary>
    Task<string> SaveDocumentAsync(IFormFile file, string folder, CancellationToken cancellationToken);

    void Delete(string folder, string? fileName);

    /// <summary>Kök klasörün dışına taşmayan ve var olan dosyanın tam yolunu döner.</summary>
    string? Resolve(string relativePath);
}

public static class StorageFolders
{
    public const string ProfilePhotos = "profilephotos";
    public const string Announcements = "announcements";
    public const string CollectionData = "datas";
    public const string Employees = "employes";
    public const string Costs = "costs";
    public const string Reports = "reports";
    public const string PersonnelDocuments = "personnel";
}

public interface IExcelExporter
{
    byte[] Export(string sheetName, IReadOnlyList<string> headers, IEnumerable<object?[]> rows);
}
