namespace AkmCRM.Application.Features.Polls;

public class PollOptionInput
{
    /// <summary>0 ise yeni seçenek.</summary>
    public int Id { get; set; }
    public string Text { get; set; } = string.Empty;
}

/// <summary>Id 0 ise ekler, değilse günceller. Oy almış seçenek silinemez; oy verilmiş anketin seçim türü değişmez.</summary>
public class SavePollCommand : IRequest<int>, ISecuredRequest, ITransactionalRequest
{
    public int Id { get; set; }
    public string Question { get; set; } = string.Empty;
    public string? Explanation { get; set; }
    public bool MultipleChoice { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? EndDate { get; set; }
    public List<PollOptionInput> Options { get; set; } = [];
    public DateTime? Version { get; set; }
    string[] ISecuredRequest.Roles => [Id == 0 ? PollsOperationClaims.Create : PollsOperationClaims.Update];

    public class Validator : AbstractValidator<SavePollCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Question).NotEmpty().Length(3, 200).WithName("Soru");
            RuleFor(x => x.Explanation).MaximumLength(500).WithName("Açıklama");
            RuleFor(x => x.Options).Must(x => x.Count is >= PollRules.MinOptions and <= PollRules.MaxOptions)
                .WithMessage($"En az {PollRules.MinOptions}, en fazla {PollRules.MaxOptions} seçenek girin.");
            RuleForEach(x => x.Options).ChildRules(o => o.RuleFor(x => x.Text).NotEmpty().MaximumLength(200).WithName("Seçenek"));
            RuleFor(x => x.Options).Must(x => x.Select(o => o.Text.Trim().ToLower(System.Globalization.CultureInfo.GetCultureInfo("tr-TR"))).Distinct().Count() == x.Count)
                .WithMessage("Aynı seçenek birden fazla kez girilmiş.");
            RuleFor(x => x.EndDate).Must(x => x == null || x.Value.Date >= Clock.Today).When(x => x.Id == 0)
                .WithName("Bitiş tarihi").WithMessage("Bitiş tarihi bugünden önce olamaz.");
        }
    }

    public class Handler(IPollRepository polls, IPollOptionRepository options, IPollVoteRepository votes, ICurrentUser currentUser, IAuditLogger audit)
        : IRequestHandler<SavePollCommand, int>
    {
        public async Task<int> Handle(SavePollCommand request, CancellationToken cancellationToken)
        {
            bool isNew = request.Id == 0;
            Poll poll;
            List<PollOption> existing = [];
            if (isNew)
                poll = new Poll { CreateUserId = currentUser.Id };
            else
            {
                poll = (await polls.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Anket");
                Guard.SameVersion(poll.UpdatedDate, request.Version);
                existing = await options.Query().Where(x => x.PollId == poll.Id).ToListAsync(cancellationToken);
            }

            HashSet<int> voted = isNew ? [] : (await votes.Query().Where(x => x.PollId == poll.Id).Select(x => x.PollOptionId).Distinct().ToListAsync(cancellationToken)).ToHashSet();
            if (voted.Count > 0 && poll.MultipleChoice != request.MultipleChoice)
                throw new BusinessException("Oy verilmiş anketin seçim türü (tek/çoklu) değiştirilemez.");
            if (request.Options.Any(o => o.Id != 0 && existing.All(e => e.Id != o.Id)))
                throw new BusinessException("Seçenek bu ankete ait değil. Pencereyi kapatıp yeniden açın.");
            List<PollOption> removed = existing.Where(e => request.Options.All(o => o.Id != e.Id)).ToList();
            if (removed.FirstOrDefault(x => voted.Contains(x.Id)) is { } locked)
                throw new BusinessException($"\"{locked.Text}\" seçeneği oy aldığı için silinemez.");

            poll.Question = request.Question.Trim();
            poll.Explanation = string.IsNullOrWhiteSpace(request.Explanation) ? null : request.Explanation.Trim();
            poll.MultipleChoice = request.MultipleChoice;
            poll.IsActive = request.IsActive;
            poll.EndDate = request.EndDate?.Date;
            if (isNew)
                await polls.AddAsync(poll, cancellationToken);
            else
            {
                poll.UpdateUserId = currentUser.Id;
                await polls.UpdateAsync(poll, cancellationToken);
            }

            if (removed.Count > 0)
                await options.DeleteRangeAsync(removed, cancellationToken: cancellationToken);
            List<PollOption> added = [], changed = [];
            for (int i = 0; i < request.Options.Count; i++)
            {
                PollOptionInput input = request.Options[i];
                if (input.Id == 0)
                    added.Add(new PollOption { PollId = poll.Id, Text = input.Text.Trim(), Order = (byte)i });
                else
                {
                    PollOption option = existing.First(e => e.Id == input.Id);
                    if (option.Text != input.Text.Trim() || option.Order != i)
                    {
                        option.Text = input.Text.Trim();
                        option.Order = (byte)i;
                        changed.Add(option);
                    }
                }
            }
            if (added.Count > 0)
                await options.AddRangeAsync(added, cancellationToken);
            if (changed.Count > 0)
                await options.UpdateRangeAsync(changed, cancellationToken);

            await audit.AddAsync(
                isNew ? LogOperations.Create : LogOperations.Update,
                LogModules.Polls,
                $"adlı kullanıcı tarafından #{poll.Question} anketi {(isNew ? "eklendi" : "güncellendi")}.",
                cancellationToken: cancellationToken
            );
            return poll.Id;
        }
    }
}

public class DeletePollCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [PollsOperationClaims.Delete];

    public class Handler(IPollRepository polls, IAuditLogger audit) : IRequestHandler<DeletePollCommand>
    {
        public async Task Handle(DeletePollCommand request, CancellationToken cancellationToken)
        {
            Poll poll = (await polls.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Anket");
            await polls.DeleteAsync(poll, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Polls, $"adlı kullanıcı tarafından #{poll.Question} anketi silindi.", cancellationToken: cancellationToken);
        }
    }
}

/// <summary>Her kullanıcı oy verebilir; anket açıkken oyunu değiştirebilir. Seçimi log metnine yazılmaz.</summary>
public class VotePollCommand : IRequest, ISecuredRequest, ITransactionalRequest
{
    public int Id { get; set; }
    public List<int> OptionIds { get; set; } = [];
    string[] ISecuredRequest.Roles => [];

    public class Validator : AbstractValidator<VotePollCommand>
    {
        public Validator() => RuleFor(x => x.OptionIds).NotEmpty().WithMessage("En az bir seçenek seçin.");
    }

    public class Handler(IPollRepository polls, IPollOptionRepository options, IPollVoteRepository votes, ICurrentUser currentUser, IAuditLogger audit)
        : IRequestHandler<VotePollCommand>
    {
        public async Task Handle(VotePollCommand request, CancellationToken cancellationToken)
        {
            Poll poll = (await polls.GetAsync(x => x.Id == request.Id, enableTracking: false, cancellationToken: cancellationToken)).EnsureFound("Anket");
            PollRules.MustBeOpen(poll, Clock.Today);
            List<int> selected = request.OptionIds.Distinct().ToList();
            if (!poll.MultipleChoice && selected.Count > 1)
                throw new BusinessException("Bu ankette yalnızca bir seçenek seçebilirsiniz.");
            int valid = await options.Query().CountAsync(x => x.PollId == poll.Id && selected.Contains(x.Id), cancellationToken);
            if (valid != selected.Count)
                throw new BusinessException("Seçenek bu ankete ait değil. Sayfayı yenileyin.");

            int userId = currentUser.Id;
            bool changed = await votes.Query().Where(x => x.PollId == poll.Id && x.UserId == userId).ExecuteDeleteAsync(cancellationToken) > 0;
            await votes.AddRangeAsync(selected.Select(id => new PollVote { PollId = poll.Id, PollOptionId = id, UserId = userId }).ToList(), cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Polls, $"adlı kullanıcı #{poll.Question} anketinde oy{(changed ? "unu değiştirdi" : " verdi")}.", cancellationToken: cancellationToken);
        }
    }
}
