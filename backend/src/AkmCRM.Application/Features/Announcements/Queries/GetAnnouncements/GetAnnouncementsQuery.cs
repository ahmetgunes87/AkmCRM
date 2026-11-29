namespace AkmCRM.Application.Features.Announcements;

public class GetAnnouncementsQuery : PagedQuery, IRequest<GetListResponse<AnnouncementDto>>, ISecuredRequest
{
    string[] ISecuredRequest.Roles => [AnnouncementsOperationClaims.Read];

    public class Handler(IAnnouncementRepository announcements) : IRequestHandler<GetAnnouncementsQuery, GetListResponse<AnnouncementDto>>
    {
        public Task<GetListResponse<AnnouncementDto>> Handle(GetAnnouncementsQuery request, CancellationToken cancellationToken) =>
            announcements.Query().AsNoTracking()
                .Where(x => request.Search == null || x.Title.Contains(request.Search))
                .OrderByDescending(x => x.Id).Select(AnnouncementDto.Projection)
                .ToListResponseAsync(request, cancellationToken);
    }
}
