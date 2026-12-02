namespace AkmCRM.Application.Features.PersonnelFiles;

/// <summary>Personel listesi ve her birinin özlük dosyası durumu.</summary>
public class GetPersonnelFilesQuery : PagedQuery, IRequest<GetListResponse<PersonnelFileListItemDto>>, ISecuredRequest
{
    public bool? IsActive { get; set; }

    /// <summary>missing: eksik zorunlu belgesi olanlar, expired: süresi dolmuş belgesi olanlar, expiring: süresi yaklaşanlar.</summary>
    public string? Status { get; set; }

    string[] ISecuredRequest.Roles => [PersonnelFilesOperationClaims.Read];

    public class Handler(IUserRepository users) : IRequestHandler<GetPersonnelFilesQuery, GetListResponse<PersonnelFileListItemDto>>
    {
        public Task<GetListResponse<PersonnelFileListItemDto>> Handle(GetPersonnelFilesQuery request, CancellationToken cancellationToken)
        {
            DateTime today = Clock.Today, soon = today.AddDays(PersonnelDocumentTypes.ExpiringDays);
            List<byte> required = PersonnelDocumentTypes.Required;
            int requiredCount = required.Count;
            IQueryable<User> query = users.Query().AsNoTracking().Where(x => x.DeletedDate == null);
            if (request.IsActive is { } active)
                query = query.Where(x => x.IsActive == active);
            if (!string.IsNullOrWhiteSpace(request.Search))
                query = query.Where(x => x.FullName.Contains(request.Search) || x.UserDetail!.Position.Contains(request.Search));

            IQueryable<PersonnelFileListItemDto> items = query.Select(x => new PersonnelFileListItemDto
            {
                UserId = x.Id,
                FullName = x.FullName,
                ProfilePhoto = x.ProfilePhoto,
                Position = x.UserDetail!.Position,
                IsActive = x.IsActive,
                DocumentCount = x.PersonnelDocuments.Count(),
                MissingCount = requiredCount - x.PersonnelDocuments.Where(d => required.Contains(d.DocumentType)).Select(d => d.DocumentType).Distinct().Count(),
                ExpiredCount = x.PersonnelDocuments.Count(d => d.ExpirationDate < today),
                ExpiringCount = x.PersonnelDocuments.Count(d => d.ExpirationDate >= today && d.ExpirationDate <= soon),
            });
            items = request.Status switch
            {
                "missing" => items.Where(x => x.MissingCount > 0),
                "expired" => items.Where(x => x.ExpiredCount > 0),
                "expiring" => items.Where(x => x.ExpiringCount > 0),
                _ => items,
            };
            return items.OrderByDescending(x => x.IsActive).ThenBy(x => x.FullName).ThenBy(x => x.UserId).ToListResponseAsync(request, cancellationToken);
        }
    }
}
