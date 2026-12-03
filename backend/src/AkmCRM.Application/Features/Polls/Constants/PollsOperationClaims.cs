namespace AkmCRM.Application.Features.Polls;

/// <summary>Anket yönetimi. Anketleri görmek ve oy vermek için yetki gerekmez.</summary>
public static class PollsOperationClaims
{
    public const string Section = "Polls";
    public const string Create = $"{Section}.Create";
    public const string Update = $"{Section}.Update";
    public const string Delete = $"{Section}.Delete";
}

/// <summary>Hangi kullanıcının hangi seçeneğe oy verdiğini görme.</summary>
public static class PollVotesOperationClaims
{
    public const string Section = "PollVotes";
    public const string Read = $"{Section}.Read";
}
