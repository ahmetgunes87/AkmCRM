namespace AkmCRM.Application.Features.PersonnelFiles;

public class PersonnelFileListItemDto
{
    public int UserId { get; set; }
    public string FullName { get; set; } = "";
    public string? ProfilePhoto { get; set; }
    public string? Position { get; set; }
    public bool IsActive { get; set; }
    public int DocumentCount { get; set; }
    public int MissingCount { get; set; }
    public int ExpiredCount { get; set; }
    public int ExpiringCount { get; set; }
}

public record PersonnelDocumentDto(
    int Id,
    byte DocumentType,
    string? Title,
    string FileName,
    string OriginalName,
    DateTime? ExpirationDate,
    string? Explanation,
    string CreateUserFullName,
    DateTime CreatedDate,
    DateTime? Version
);

public record PersonnelFileDto(
    int UserId,
    string FullName,
    string Email,
    string? Position,
    bool IsActive,
    DateTime? StartDateOfWork,
    List<PersonnelDocumentDto> Documents,
    List<byte> MissingTypes
);
