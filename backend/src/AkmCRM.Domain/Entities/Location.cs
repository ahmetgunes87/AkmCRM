using NArchitecture.Core.Persistence.Repositories;

namespace AkmCRM.Domain.Entities;

public class City : Entity<int>
{
    public string CityName { get; set; } = string.Empty;
}

public class Town : Entity<int>
{
    public int CityId { get; set; }
    public string TownName { get; set; } = string.Empty;

    public City City { get; set; } = null!;
}

public class District : Entity<int>
{
    public int TownId { get; set; }
    public string DistrictName { get; set; } = string.Empty;

    public Town Town { get; set; } = null!;
}

/// <summary>Tarama yapılan belediye. Tarama verileri ilçe (TownId) üzerinden eşleşir; bir ilçenin tek belediyesi olur.</summary>
public class Municipality : Entity<int>
{
    public int TownId { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool Status { get; set; }

    public Town Town { get; set; } = null!;
}

public class ScanData : Entity<long>
{
    public int CityId { get; set; }
    public int TownId { get; set; }
    public int DistrictId { get; set; }
    public string Street { get; set; } = string.Empty;
    public string BuildingNumber { get; set; } = string.Empty;
    public string BuildingName { get; set; } = string.Empty;
    public int ElevatorCount { get; set; }
    public string MaintenanceFirm { get; set; } = string.Empty;
    public string ManagerFullName { get; set; } = string.Empty;
    public DateTime? TagDate { get; set; }
    public int? TagColor { get; set; }
    public string? Contact { get; set; }
    public string? Explanation { get; set; }
    public int CreateUserId { get; set; }
    public int? UpdateUserId { get; set; }

    public User CreateUser { get; set; } = null!;
    public City City { get; set; } = null!;
    public Town Town { get; set; } = null!;
    public District District { get; set; } = null!;
}
