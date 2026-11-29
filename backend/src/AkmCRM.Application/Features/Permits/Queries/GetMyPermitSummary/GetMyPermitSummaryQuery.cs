namespace AkmCRM.Application.Features.Permits;

public class GetMyPermitSummaryQuery : IRequest<PermitSummaryDto>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [MyPermitsOperationClaims.Read];

    public class Handler(IPermitRepository permits, PermitBusinessRules rules, ICurrentUser currentUser) : IRequestHandler<GetMyPermitSummaryQuery, PermitSummaryDto>
    {
        public async Task<PermitSummaryDto> Handle(GetMyPermitSummaryQuery request, CancellationToken cancellationToken)
        {
            List<bool?> statuses = await permits.Query().Where(x => x.RequestUserId == currentUser.Id).Select(x => x.Status).ToListAsync(cancellationToken);
            return new PermitSummaryDto(
                await rules.GetRemainingAnnualLeaveDays(currentUser.Id, cancellationToken),
                statuses.Count(x => x == true),
                statuses.Count(x => x is null),
                statuses.Count(x => x == false)
            );
        }
    }
}
