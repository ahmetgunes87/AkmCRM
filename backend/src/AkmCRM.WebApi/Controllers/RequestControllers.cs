using AkmCRM.Application.Features.Advances;
using AkmCRM.Application.Features.Costs;
using AkmCRM.Application.Features.Demands;
using AkmCRM.Application.Features.Permits;
using Microsoft.AspNetCore.Mvc;

namespace AkmCRM.WebApi.Controllers;

[Route("api/advances")]
public class AdvancesController : BaseController
{
    [HttpGet("mine")]
    public Task<IActionResult> Mine([FromQuery] GetMyAdvancesQuery query) => Ok(query);

    [HttpGet("personnel")]
    public Task<IActionResult> Personnel([FromQuery] GetPersonnelAdvancesQuery query) => Ok(query);

    [HttpGet("export")]
    public Task<IActionResult> Export([FromQuery] ExportAdvancesQuery query) => Excel(query, "avanslar.xlsx");

    [HttpGet("settings")]
    public Task<IActionResult> GetSettings() => Ok(new GetAdvanceSettingsQuery());

    [HttpPut("settings")]
    public Task<IActionResult> UpdateSettings(UpdateAdvanceSettingsCommand command) => NoContent(command);

    [HttpGet("{id:int}")]
    public Task<IActionResult> Get(int id) => Ok(new GetAdvanceByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create(CreateAdvanceCommand command) => Ok(command);

    [HttpPut("{id:int}/decision")]
    public Task<IActionResult> Decide(int id, DecideAdvanceCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, UpdateMyAdvanceCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteAdvanceCommand { Id = id });
}

[Route("api/costs")]
public class CostsController : BaseController
{
    [HttpGet("mine")]
    public Task<IActionResult> Mine([FromQuery] GetMyCostsQuery query) => Ok(query);

    [HttpGet("personnel")]
    public Task<IActionResult> Personnel([FromQuery] GetPersonnelCostsQuery query) => Ok(query);

    [HttpGet("export")]
    public Task<IActionResult> Export([FromQuery] ExportCostsQuery query) => Excel(query, "masraflar.xlsx");

    [HttpGet("{id:int}")]
    public Task<IActionResult> Get(int id) => Ok(new GetCostByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create([FromForm] CreateCostCommand command) => Ok(command);

    [HttpPut("{id:int}/decision")]
    public Task<IActionResult> Decide(int id, DecideCostCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, [FromForm] UpdateMyCostCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteCostCommand { Id = id });
}

[Route("api/demands")]
public class DemandsController : BaseController
{
    [HttpGet("mine")]
    public Task<IActionResult> Mine([FromQuery] GetMyDemandsQuery query) => Ok(query);

    [HttpGet("personnel")]
    public Task<IActionResult> Personnel([FromQuery] GetPersonnelDemandsQuery query) => Ok(query);

    [HttpGet("export")]
    public Task<IActionResult> Export([FromQuery] ExportDemandsQuery query) => Excel(query, "talepler.xlsx");

    [HttpGet("{id:int}")]
    public Task<IActionResult> Get(int id) => Ok(new GetDemandByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create(CreateDemandCommand command) => Ok(command);

    [HttpPut("{id:int}/decision")]
    public Task<IActionResult> Decide(int id, DecideDemandCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, UpdateMyDemandCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteDemandCommand { Id = id });
}

[Route("api/permits")]
public class PermitsController : BaseController
{
    [HttpGet("mine")]
    public Task<IActionResult> Mine([FromQuery] GetMyPermitsQuery query) => Ok(query);

    [HttpGet("summary")]
    public Task<IActionResult> Summary() => Ok(new GetMyPermitSummaryQuery());

    [HttpGet("personnel")]
    public Task<IActionResult> Personnel([FromQuery] GetPersonnelPermitsQuery query) => Ok(query);

    [HttpGet("table")]
    public Task<IActionResult> Table() => Ok(new GetPermitTableQuery());

    [HttpGet("export")]
    public Task<IActionResult> Export([FromQuery] ExportPermitsQuery query) => Excel(query, "izinler.xlsx");

    [HttpGet("{id:int}")]
    public Task<IActionResult> Get(int id) => Ok(new GetPermitByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create([FromForm] CreatePermitCommand command) => Ok(command);

    [HttpPut("{id:int}/decision")]
    public Task<IActionResult> Decide(int id, DecidePermitCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, [FromForm] UpdateMyPermitCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeletePermitCommand { Id = id });
}
