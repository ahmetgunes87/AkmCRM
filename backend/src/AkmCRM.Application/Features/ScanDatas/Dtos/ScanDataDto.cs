using System.Linq.Expressions;

namespace AkmCRM.Application.Features.ScanDatas;

public class ScanDataDto
{
    public long Id { get; set; }
    public int CityId { get; set; }
    public int TownId { get; set; }
    public int DistrictId { get; set; }
    public string CityName { get; set; } = "";
    public string TownName { get; set; } = "";
    public string DistrictName { get; set; } = "";
    public string Street { get; set; } = "";
    public string BuildingNumber { get; set; } = "";
    public string BuildingName { get; set; } = "";
    public int ElevatorCount { get; set; }
    public string MaintenanceFirm { get; set; } = "";
    public string ManagerFullName { get; set; } = "";
    public DateTime? TagDate { get; set; }
    public int? TagColor { get; set; }
    public string? Contact { get; set; }
    public string? Explanation { get; set; }
    public int CreateUserId { get; set; }
    public string UserFullName { get; set; } = "";
    public DateTime CreatedDate { get; set; }
    public DateTime? UpdatedDate { get; set; }

    internal static readonly Expression<Func<ScanData, ScanDataDto>> Projection = x => new ScanDataDto
    {
        Id = x.Id,
        CityId = x.CityId,
        TownId = x.TownId,
        DistrictId = x.DistrictId,
        CityName = x.City.CityName,
        TownName = x.Town.TownName,
        DistrictName = x.District.DistrictName,
        Street = x.Street,
        BuildingNumber = x.BuildingNumber,
        BuildingName = x.BuildingName,
        ElevatorCount = x.ElevatorCount,
        MaintenanceFirm = x.MaintenanceFirm,
        ManagerFullName = x.ManagerFullName,
        TagDate = x.TagDate,
        TagColor = x.TagColor,
        Contact = x.Contact,
        Explanation = x.Explanation,
        CreateUserId = x.CreateUserId,
        UserFullName = x.CreateUser.FullName,
        CreatedDate = x.CreatedDate,
        UpdatedDate = x.UpdatedDate,
    };
}
