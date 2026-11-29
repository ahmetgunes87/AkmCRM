namespace AkmCRM.Application.Features.Announcements;

public class GetAnnouncementByIdQuery : IRequest<AnnouncementDto>, ISecuredRequest
{
    public int Id { get; set; }
    string[] ISecuredRequest.Roles => [];

    public class Handler(IAnnouncementRepository announcements, ICurrentUser currentUser) : IRequestHandler<GetAnnouncementByIdQuery, AnnouncementDto>
    {
        public async Task<AnnouncementDto> Handle(GetAnnouncementByIdQuery request, CancellationToken cancellationToken)
        {
            AnnouncementDto dto = (await announcements.Query().Where(x => x.Id == request.Id).Select(AnnouncementDto.Projection).FirstOrDefaultAsync(cancellationToken)).EnsureFound("Duyuru");
            Guard.Authorize(dto.Status || currentUser.Has(AnnouncementsOperationClaims.Read));
            return dto;
        }
    }
}
