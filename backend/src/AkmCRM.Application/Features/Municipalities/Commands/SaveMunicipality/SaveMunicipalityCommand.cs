namespace AkmCRM.Application.Features.Municipalities;

public class SaveMunicipalityCommand : IRequest<int>, ISecuredRequest
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int TownId { get; set; }
    public bool Status { get; set; } = true;
    string[] ISecuredRequest.Roles => [Id == 0 ? MunicipalitiesOperationClaims.Create : MunicipalitiesOperationClaims.Update];

    public class Validator : AbstractValidator<SaveMunicipalityCommand>
    {
        public Validator()
        {
            RuleFor(x => x.Name).NotEmpty().Length(3, 100);
            RuleFor(x => x.TownId).NotEmpty();
        }
    }

    public class Handler(IMunicipalityRepository municipalities, MunicipalityBusinessRules rules, IAuditLogger audit) : IRequestHandler<SaveMunicipalityCommand, int>
    {
        public async Task<int> Handle(SaveMunicipalityCommand request, CancellationToken cancellationToken)
        {
            bool isNew = request.Id == 0;
            Municipality item = isNew
                ? new Municipality()
                : (await municipalities.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Belediye");
            await rules.TownMustExist(request.TownId, cancellationToken);
            await rules.TownMustBeUnused(request.TownId, request.Id, cancellationToken);
            item.Name = request.Name.Trim();
            item.TownId = request.TownId;
            item.Status = request.Status;
            if (isNew)
                await municipalities.AddAsync(item, cancellationToken);
            else
                await municipalities.UpdateAsync(item, cancellationToken);
            await audit.AddAsync(
                isNew ? LogOperations.Create : LogOperations.Update,
                LogModules.Municipalities,
                $"adlı kullanıcı tarafından belediye {AuditLabels.Format(item.Id, item.Name)} {(isNew ? "eklendi" : "güncellendi")}.",
                cancellationToken: cancellationToken
            );
            return item.Id;
        }
    }
}
