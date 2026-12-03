namespace AkmCRM.Application.Features.Polls;

/// <summary>Anketleri toplu olarak oylamaya açar (aktif) veya kapatır (pasif). Bitiş tarihi geçmiş anket aktif olsa da oylamaya kapalı kalır.</summary>
public class SetPollsStatusCommand : BulkStatusCommand, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [PollsOperationClaims.Update];

    public class Validator : BaseValidator<SetPollsStatusCommand>;

    public class Handler(IPollRepository polls, ICurrentUser currentUser, IAuditLogger audit) : IRequestHandler<SetPollsStatusCommand, int>
    {
        public async Task<int> Handle(SetPollsStatusCommand request, CancellationToken cancellationToken)
        {
            List<Poll> items = await polls.Query()
                .Where(x => request.Ids.Contains(x.Id) && x.IsActive != request.Status).ToListAsync(cancellationToken);
            if (items.Count == 0)
                return 0;
            foreach (Poll item in items)
            {
                item.IsActive = request.Status;
                item.UpdateUserId = currentUser.Id;
            }
            await polls.UpdateRangeAsync(items, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Polls,
                BulkStatus.LogText("anket", request.Status, items.Select(x => AuditLabels.Format(x.Id, x.Question)).ToList()), cancellationToken: cancellationToken);
            return items.Count;
        }
    }
}
