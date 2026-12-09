using System.Text.RegularExpressions;

namespace AkmCRM.Application.Common;

/// <summary>Kullanıcının kendi belirlediği yeni parolalar için kural.</summary>
public static partial class PasswordPolicy
{
    public const int MinLength = 10;
    public const int MaxLength = 64;
    public const string Message =
        "Parola en az 10 karakter olmalı; büyük harf, küçük harf, rakam ve özel karakter içermelidir.";

    [GeneratedRegex(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9\s])\S{10,64}$")]
    private static partial Regex Pattern();

    public static bool IsValid(string? password) => !string.IsNullOrWhiteSpace(password) && Pattern().IsMatch(password);
}
