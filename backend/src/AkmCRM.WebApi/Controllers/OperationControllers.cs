using AkmCRM.Application.Features.ScanDatas;
using AkmCRM.Application.Features.Tickets;
using Microsoft.AspNetCore.Mvc;

namespace AkmCRM.WebApi.Controllers;

[Route("api/scan-datas")]
public class ScanDatasController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetScanDatasQuery query) => Ok(query);

    [HttpGet("export")]
    public Task<IActionResult> Export([FromQuery] ExportScanDatasQuery query) => Excel(query, "tarama-verileri.xlsx");

    [HttpGet("{id:long}")]
    public Task<IActionResult> Get(long id) => Ok(new GetScanDataByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create(SaveScanDataCommand command)
    {
        command.Id = 0;
        return Ok(command);
    }

    [HttpPut("{id:long}")]
    public Task<IActionResult> Update(long id, SaveScanDataCommand command)
    {
        command.Id = id;
        return Ok(command);
    }

    [HttpDelete("{id:long}")]
    public Task<IActionResult> Delete(long id) => NoContent(new DeleteScanDataCommand { Id = id });
}

[Route("api/tickets")]
public class TicketsController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetTicketsQuery query) => Ok(query);

    [HttpGet("{id:int}")]
    public Task<IActionResult> Get(int id) => Ok(new GetTicketByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create(CreateTicketCommand command) => Ok(command);

    [HttpPost("{id:int}/messages")]
    public Task<IActionResult> AddMessage(int id, AddTicketMessageCommand command)
    {
        command.TicketId = id;
        return Ok(command);
    }

    [HttpPut("{id:int}/status")]
    public Task<IActionResult> ToggleStatus(int id) => NoContent(new ToggleTicketStatusCommand { Id = id });

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteTicketCommand { Id = id });
}
