using System.Linq.Expressions;

namespace AkmCRM.Application.Features.Polls;

public static class PollRules
{
    public const int MinOptions = 2, MaxOptions = 10;

    /// <summary>Oylamaya açık: etkin ve bitiş günü geçmemiş.</summary>
    public static Expression<Func<Poll, bool>> IsOpen(DateTime today) => x => x.IsActive && (x.EndDate == null || x.EndDate >= today);

    public static bool IsOpen(Poll poll, DateTime today) => poll.IsActive && (poll.EndDate == null || poll.EndDate >= today);

    public static void MustBeOpen(Poll poll, DateTime today)
    {
        if (!IsOpen(poll, today))
            throw new BusinessException("Bu anket oylamaya kapalı.");
    }

    /// <summary>Yönetenler ve oy ayrıntısını görenler sonuçları her zaman görür; diğerleri oy verdikten veya anket kapandıktan sonra.</summary>
    public static bool CanSeeResults(ICurrentUser user, bool isOpen, bool hasVoted) =>
        !isOpen || hasVoted || user.Has(PollsOperationClaims.Update) || user.Has(PollVotesOperationClaims.Read);

    public static async Task<PollDto?> ReadAsync(IQueryable<Poll> query, ICurrentUser user, CancellationToken cancellationToken)
    {
        DateTime today = Clock.Today;
        int userId = user.Id;
        var x = await query.AsNoTracking()
            .Select(p => new
            {
                p.Id, p.Question, p.Explanation, p.MultipleChoice, p.IsActive, p.EndDate,
                IsOpen = p.IsActive && (p.EndDate == null || p.EndDate >= today),
                VoterCount = p.Votes.Select(v => v.UserId).Distinct().Count(),
                Mine = p.Votes.Where(v => v.UserId == userId).Select(v => v.PollOptionId).ToList(),
                Options = p.Options.OrderBy(o => o.Order).ThenBy(o => o.Id).Select(o => new { o.Id, o.Text, Count = o.Votes.Count() }).ToList(),
                CreateUserFullName = p.CreateUser.FullName, p.CreatedDate,
                UpdateUserFullName = p.UpdateUser == null ? null : p.UpdateUser.FullName, p.UpdatedDate,
            })
            .FirstOrDefaultAsync(cancellationToken);
        if (x is null)
            return null;
        bool visible = CanSeeResults(user, x.IsOpen, x.Mine.Count > 0);
        return new PollDto(
            x.Id, x.Question, x.Explanation, x.MultipleChoice, x.IsActive, x.EndDate, x.IsOpen,
            visible ? x.VoterCount : null, visible, x.Mine,
            x.Options.Select(o => new PollOptionDto(o.Id, o.Text, visible ? o.Count : null)).ToList(),
            x.CreateUserFullName, x.CreatedDate, x.UpdateUserFullName, x.UpdatedDate, x.UpdatedDate
        );
    }
}
