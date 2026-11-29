using System.Linq.Expressions;

namespace AkmCRM.Application.Features.Announcements;

public class AnnouncementDto
{
    public int Id { get; set; }
    public string Title { get; set; } = "";
    public DateTime Date { get; set; }
    public string? Explanation { get; set; }
    public string? Image { get; set; }
    public string CreateUserFullName { get; set; } = "";
    public DateTime CreatedDate { get; set; }
    public string? UpdateUserFullName { get; set; }
    public DateTime? UpdatedDate { get; set; }
    public bool Status { get; set; }

    internal static readonly Expression<Func<Announcement, AnnouncementDto>> Projection = x => new AnnouncementDto
    {
        Id = x.Id,
        Title = x.Title,
        Date = x.Date,
        Explanation = x.Explanation,
        Image = x.Image,
        CreateUserFullName = x.CreateUser.FullName,
        CreatedDate = x.CreatedDate,
        UpdateUserFullName = x.UpdateUser!.FullName,
        UpdatedDate = x.UpdatedDate,
        Status = x.Status,
    };
}
