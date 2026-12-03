namespace AkmCRM.Application.Features.Municipalities;

public class SetMunicipalitiesStatusCommand : BulkStatusCommand, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [MunicipalitiesOperationClaims.Update];

    public class Validator : BaseValidator<SetMunicipalitiesStatusCommand>;

    public class Handler(IMunicipalityRepository municipalities, IAuditLogger audit) : IRequestHandler<SetMunicipalitiesStatusCommand, int>
    {
        public async Task<int> Handle(SetMunicipalitiesStatusCommand request, CancellationToken cancellationToken)
        {
            List<Municipality> items = await municipalities.Query()
                .Where(x => request.Ids.Contains(x.Id) && x.Status != request.Status).ToListAsync(cancellationToken);
            if (items.Count == 0)
                return 0;
            foreach (Municipality item in items)
                item.Status = request.Status;
            await municipalities.UpdateRangeAsync(items, cancellationToken);
            await audit.AddAsync(LogOperations.Update, LogModules.Municipalities,
                BulkStatus.LogText("belediye", request.Status, items.Select(x => AuditLabels.Format(x.Id, x.Name)).ToList()), cancellationToken: cancellationToken);
            return items.Count;
        }
    }
}
