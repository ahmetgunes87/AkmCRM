namespace AkmCRM.Application.Common;

/// <summary>Listede seçilen kayıtları toplu olarak aktif/pasif yapar. Zaten istenen durumda olanlar atlanır; değişen kayıt sayısı döner.</summary>
public abstract class BulkStatusCommand : IRequest<int>, ITransactionalRequest
{
    public const int MaxCount = 500;

    public List<int> Ids { get; set; } = [];
    public bool Status { get; set; }

    public abstract class BaseValidator<T> : AbstractValidator<T>
        where T : BulkStatusCommand
    {
        protected BaseValidator()
        {
            RuleFor(x => x.Ids).NotEmpty().WithMessage("En az bir kayıt seçin.")
                .Must(x => x.Count <= MaxCount).WithMessage($"Tek seferde en fazla {MaxCount} kayıt değiştirilebilir.");
        }
    }
}

public static class BulkStatus
{
    /// <summary>Log metni: "adlı kullanıcı tarafından 3 ürün toplu olarak pasif yapıldı: #1 (Kalem), …"</summary>
    public static string LogText(string kind, bool status, IReadOnlyCollection<string> labels) => LogText(kind, status ? "aktif yapıldı" : "pasif yapıldı", labels);

    public static string LogText(string kind, string done, IReadOnlyCollection<string> labels)
    {
        const int shown = 20;
        string list = string.Join(", ", labels.Take(shown)) + (labels.Count > shown ? $" ve {labels.Count - shown} kayıt daha" : "");
        return $"adlı kullanıcı tarafından {labels.Count} {kind} toplu olarak {done}: {list}.";
    }
}
