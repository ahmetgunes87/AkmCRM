namespace AkmCRM.Application.Features.Polls;

/// <summary>Tüm kullanıcılar anketleri görür.</summary>
public class GetPollsQuery : PagedQuery, IRequest<GetListResponse<PollListItemDto>>, ISecuredRequest
{
    /// <summary>open | closed</summary>
    public string? Status { get; set; }

    string[] ISecuredRequest.Roles => [];

    public class Handler(IPollRepository polls, ICurrentUser currentUser) : IRequestHandler<GetPollsQuery, GetListResponse<PollListItemDto>>
    {
        public Task<GetListResponse<PollListItemDto>> Handle(GetPollsQuery request, CancellationToken cancellationToken)
        {
            DateTime today = Clock.Today;
            int userId = currentUser.Id;
            IQueryable<Poll> query = polls.Query().AsNoTracking();
            if (!string.IsNullOrWhiteSpace(request.Search))
                query = query.Where(x => x.Question.Contains(request.Search));
            query = request.Status switch
            {
                "open" => query.Where(PollRules.IsOpen(today)),
                "closed" => query.Where(x => !x.IsActive || (x.EndDate != null && x.EndDate < today)),
                _ => query,
            };
            return query.OrderByDescending(x => x.Id)
                .Select(x => new PollListItemDto(
                    x.Id, x.Question, x.MultipleChoice, x.IsActive, x.EndDate,
                    x.IsActive && (x.EndDate == null || x.EndDate >= today),
                    x.Votes.Select(v => v.UserId).Distinct().Count(),
                    x.Votes.Any(v => v.UserId == userId),
                    x.CreateUser.FullName, x.CreatedDate))
                .ToListResponseAsync(request, cancellationToken);
        }
    }
}

public class GetPollQuery : IRequest<PollDto>, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [];

    public class Handler(IPollRepository polls, ICurrentUser currentUser) : IRequestHandler<GetPollQuery, PollDto>
    {
        public async Task<PollDto> Handle(GetPollQuery request, CancellationToken cancellationToken) =>
            (await PollRules.ReadAsync(polls.Query().Where(x => x.Id == request.Id), currentUser, cancellationToken)).EnsureFound("Anket");
    }
}

/// <summary>Kontrol panelindeki anket: oylamaya açık en son anket. Yoksa boş döner.</summary>
public class GetLatestPollQuery : IRequest<PollDto?>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [];

    public class Handler(IPollRepository polls, ICurrentUser currentUser) : IRequestHandler<GetLatestPollQuery, PollDto?>
    {
        public Task<PollDto?> Handle(GetLatestPollQuery request, CancellationToken cancellationToken) =>
            PollRules.ReadAsync(polls.Query().Where(PollRules.IsOpen(Clock.Today)).OrderByDescending(x => x.Id), currentUser, cancellationToken);
    }
}

/// <summary>Kim hangi seçeneğe oy verdi; oy vermeyen aktif kullanıcılar da listelenir.</summary>
public class GetPollVotesQuery : IRequest<PollVotesDto>, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [PollVotesOperationClaims.Read];

    public class Handler(IPollRepository polls, IPollVoteRepository votes, IUserRepository users) : IRequestHandler<GetPollVotesQuery, PollVotesDto>
    {
        public async Task<PollVotesDto> Handle(GetPollVotesQuery request, CancellationToken cancellationToken)
        {
            if (!await polls.AnyAsync(x => x.Id == request.Id, cancellationToken: cancellationToken))
                throw new NotFoundException("Anket bulunamadı.");
            var rows = await votes.Query().AsNoTracking().Where(x => x.PollId == request.Id)
                .Select(x => new { x.UserId, x.User.FullName, x.User.ProfilePhoto, x.PollOptionId, x.CreatedDate })
                .ToListAsync(cancellationToken);
            List<PollVoterDto> voters = rows.GroupBy(x => x.UserId)
                .Select(g => new PollVoterDto(g.Key, g.First().FullName, g.First().ProfilePhoto, g.Select(x => x.PollOptionId).ToList(), g.Max(x => x.CreatedDate)))
                .OrderBy(x => x.FullName).ToList();
            List<PollNonVoterDto> nonVoters = await users.Query().AsNoTracking()
                .Where(u => u.IsActive && u.DeletedDate == null && !votes.Query().Any(v => v.PollId == request.Id && v.UserId == u.Id))
                .OrderBy(u => u.FullName)
                .Select(u => new PollNonVoterDto(u.Id, u.FullName, u.ProfilePhoto))
                .ToListAsync(cancellationToken);
            return new PollVotesDto(voters, nonVoters);
        }
    }
}
