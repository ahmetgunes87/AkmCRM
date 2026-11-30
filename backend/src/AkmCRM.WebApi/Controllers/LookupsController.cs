using AkmCRM.Application.Features.Lookups;
using Microsoft.AspNetCore.Mvc;

namespace AkmCRM.WebApi.Controllers;

[Route("api/lookups")]
public class LookupsController : BaseController
{
    [HttpGet("enums")]
    public Task<IActionResult> Enums() => Ok(new GetEnumsQuery());

    [HttpGet("cities")]
    public Task<IActionResult> Cities([FromQuery] GetCitiesQuery query) => Ok(query);

    [HttpGet("municipalities")]
    public Task<IActionResult> Municipalities() => Ok(new GetMunicipalityLookupQuery());

    [HttpGet("cities/{cityId:int}/towns")]
    public Task<IActionResult> Towns(int cityId) => Ok(new GetTownsQuery { CityId = cityId });

    [HttpGet("towns/{townId:int}/districts")]
    public Task<IActionResult> Districts(int townId) => Ok(new GetDistrictsQuery { TownId = townId });

    [HttpGet("departments")]
    public Task<IActionResult> Departments() => Ok(new GetDepartmentsQuery());
}
