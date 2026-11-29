using System.Text.Json.Serialization;

namespace AkmCRM.Application.Features.Lookups;

public abstract class CachedLocationQuery : IRequest<List<LookupItem>>, ISecuredRequest, ICachableRequest
{
    string[] ISecuredRequest.Roles => [];
    bool ICachableRequest.BypassCache => false;
    string ICachableRequest.CacheKey => Key;
    string? ICachableRequest.CacheGroupKey => "Locations";
    TimeSpan? ICachableRequest.SlidingExpiration => TimeSpan.FromHours(6);

    [JsonIgnore]
    protected abstract string Key { get; }
}
