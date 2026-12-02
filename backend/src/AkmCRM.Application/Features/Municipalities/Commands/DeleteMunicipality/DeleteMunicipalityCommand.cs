namespace AkmCRM.Application.Features.Municipalities;

/// <summary>Belediye listelerden kalkar; o ilçenin tarama verileri etkilenmez.</summary>
public class DeleteMunicipalityCommand : IRequest, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [MunicipalitiesOperationClaims.Delete];

    public class Handler(IMunicipalityRepository municipalities, IAuditLogger audit) : IRequestHandler<DeleteMunicipalityCommand>
    {
        public async Task Handle(DeleteMunicipalityCommand request, CancellationToken cancellationToken)
        {
            Municipality item = (await municipalities.GetAsync(x => x.Id == request.Id, cancellationToken: cancellationToken)).EnsureFound("Belediye");
            await municipalities.DeleteAsync(item, cancellationToken: cancellationToken);
            await audit.AddAsync(LogOperations.Delete, LogModules.Municipalities, $"adlı kullanıcı tarafından belediye {AuditLabels.Format(item.Id, item.Name)} silindi.", cancellationToken: cancellationToken);
        }
    }
}
