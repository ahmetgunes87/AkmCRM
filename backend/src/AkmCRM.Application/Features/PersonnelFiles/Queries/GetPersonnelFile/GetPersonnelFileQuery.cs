namespace AkmCRM.Application.Features.PersonnelFiles;

public class GetPersonnelFileQuery : IRequest<PersonnelFileDto>, ISecuredRequest
{
    public int UserId { get; set; }
    string[] ISecuredRequest.Roles => [PersonnelFilesOperationClaims.Read];

    public class Handler(IUserRepository users, IPersonnelDocumentRepository documents) : IRequestHandler<GetPersonnelFileQuery, PersonnelFileDto>
    {
        public async Task<PersonnelFileDto> Handle(GetPersonnelFileQuery request, CancellationToken cancellationToken)
        {
            var user = (await users.Query().AsNoTracking().Where(x => x.Id == request.UserId && x.DeletedDate == null)
                .Select(x => new { x.Id, x.FullName, x.Email, x.UserDetail!.Position, x.IsActive, StartDateOfWork = (DateTime?)x.UserDetail!.StartDateOfWork })
                .FirstOrDefaultAsync(cancellationToken)).EnsureFound("Personel");
            List<PersonnelDocumentDto> items = await documents.Query().AsNoTracking().Where(x => x.UserId == request.UserId)
                .OrderBy(x => x.DocumentType).ThenByDescending(x => x.CreatedDate)
                .Select(x => new PersonnelDocumentDto(
                    x.Id, x.DocumentType, x.Title, x.FileName, x.OriginalName, x.ExpirationDate, x.Explanation, x.CreateUser.FullName, x.CreatedDate, x.UpdatedDate))
                .ToListAsync(cancellationToken);
            List<byte> missing = [.. PersonnelDocumentTypes.Required.Where(type => items.All(x => x.DocumentType != type))];
            return new PersonnelFileDto(user.Id, user.FullName, user.Email, user.Position, user.IsActive, user.StartDateOfWork, items, missing);
        }
    }
}
