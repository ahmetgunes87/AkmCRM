namespace AkmCRM.Application.Features.PersonnelFiles;

public static class PersonnelFilesOperationClaims
{
    public const string Section = "PersonnelFiles";
    public const string Read = $"{Section}.Read";
    public const string Create = $"{Section}.Create";
    public const string Update = $"{Section}.Update";
    public const string Delete = $"{Section}.Delete";
}

public static class PersonnelDocumentTypes
{
    /// <summary>Her personelin dosyasında bulunması beklenen belgeler.</summary>
    public static readonly List<byte> Required =
    [
        .. new[]
        {
            EnumItem.PersonnelDocumentType.Kimlik, EnumItem.PersonnelDocumentType.Fotograf, EnumItem.PersonnelDocumentType.Ikametgah,
            EnumItem.PersonnelDocumentType.Diploma, EnumItem.PersonnelDocumentType.AdliSicil, EnumItem.PersonnelDocumentType.SaglikRaporu,
            EnumItem.PersonnelDocumentType.SgkGiris, EnumItem.PersonnelDocumentType.IsSozlesmesi,
        }.Select(x => (byte)x),
    ];

    /// <summary>Geçerlilik sonuna bu kadar gün kalan belgeler "yaklaşıyor" sayılır.</summary>
    public const int ExpiringDays = 30;

    public static string Name(byte type, string? title) =>
        type == (byte)EnumItem.PersonnelDocumentType.Diger && !string.IsNullOrEmpty(title) ? title : ((EnumItem.PersonnelDocumentType)type).GetDisplayName();
}
