using Microsoft.EntityFrameworkCore;
using NArchitecture.Core.Application.Responses;
using NArchitecture.Core.Persistence.Paging;

namespace AkmCRM.Application.Common;

public abstract class PagedQuery
{
    public int PageIndex { get; set; }
    public int PageSize { get; set; } = 25;
    public string? Search { get; set; }
}

public abstract class PersonnelQuery : PagedQuery
{
    public int[]? UserIds { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }

    /// <summary>pending | approved | rejected</summary>
    public string? Status { get; set; }

    /// <summary>Tarih verilmezse eski uygulamadaki gibi geçen yıl ve bu yıl listelenir.</summary>
    internal (DateTime Start, DateTime End) DateRange()
    {
        if (StartDate is null && EndDate is null)
        {
            int year = Domain.Clock.Now.Year;
            return (new DateTime(year - 1, 1, 1), new DateTime(year + 1, 1, 1));
        }
        return (StartDate?.Date ?? new DateTime(1900, 1, 1), (EndDate?.Date ?? new DateTime(9998, 12, 31)).AddDays(1));
    }
}

public static class PagingExtensions
{
    public const int MaxPageSize = 200;

    public static async Task<GetListResponse<T>> ToListResponseAsync<T>(
        this IQueryable<T> query,
        PagedQuery page,
        CancellationToken cancellationToken
    )
    {
        int index = Math.Max(page.PageIndex, 0);
        int size = Math.Clamp(page.PageSize, 1, MaxPageSize);
        IPaginate<T> result = await query.ToPaginateAsync(index, size, cancellationToken: cancellationToken);
        return new GetListResponse<T>
        {
            Index = result.Index,
            Size = result.Size,
            Count = result.Count,
            Pages = result.Pages,
            HasPrevious = result.HasPrevious,
            HasNext = result.HasNext,
            Items = result.Items,
        };
    }

    /// <summary>pending/approved/rejected değerini nullable bool duruma çevirir.</summary>
    public static bool TryParseStatus(string? value, out bool? status)
    {
        status = value switch { "approved" => true, "rejected" => false, _ => null };
        return value is "approved" or "rejected" or "pending";
    }

    public static string StatusText(bool? status, string approved = "Onaylandı", string pending = "Onay Bekliyor") =>
        status switch { true => approved, false => "Reddedildi", null => pending };
}
