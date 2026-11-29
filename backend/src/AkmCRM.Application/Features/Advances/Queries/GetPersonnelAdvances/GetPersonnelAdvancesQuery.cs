namespace AkmCRM.Application.Features.Advances;

public class GetPersonnelAdvancesQuery : PersonnelQuery, IRequest<GetListResponse<AdvanceDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PersonnelAdvancesOperationClaims.Read];

    public class Handler(IAdvanceRepository advances) : IRequestHandler<GetPersonnelAdvancesQuery, GetListResponse<AdvanceDto>>
    {
        public Task<GetListResponse<AdvanceDto>> Handle(GetPersonnelAdvancesQuery request, CancellationToken cancellationToken) =>
            Filter(advances.Query(), request).ToListResponseAsync(request, cancellationToken);
    }

    internal static IQueryable<AdvanceDto> Filter(IQueryable<Advance> query, PersonnelQuery filter)
    {
        query = query.AsNoTracking();
        // Avanslarda eski uygulama tarih sınırı uygulamaz.
        if (filter.StartDate is not null || filter.EndDate is not null)
        {
            (DateTime start, DateTime end) = filter.DateRange();
            query = query.Where(x => x.RequestDate >= start && x.RequestDate < end);
        }
        if (filter.UserIds is { Length: > 0 } ids)
            query = query.Where(x => ids.Contains(x.RequestUserId));
        if (PagingExtensions.TryParseStatus(filter.Status, out bool? status))
            query = query.Where(x => x.Status == status);
        if (!string.IsNullOrWhiteSpace(filter.Search))
            query = query.Where(x => x.RequestUser.FullName.Contains(filter.Search) || x.Explanation.Contains(filter.Search));
        return query.OrderByDescending(x => x.Id).Select(AdvanceDto.Projection);
    }
}
