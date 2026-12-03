using AkmCRM.Application.Features.Polls;
using Microsoft.AspNetCore.Mvc;

namespace AkmCRM.WebApi.Controllers;

[Route("api/polls")]
public class PollsController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetPollsQuery query) => Ok(query);

    /// <summary>Açık anket yoksa 204 döner.</summary>
    [HttpGet("latest")]
    public Task<IActionResult> Latest() => Ok(new GetLatestPollQuery());

    [HttpGet("{id:int}")]
    public Task<IActionResult> Get(int id) => Ok(new GetPollQuery { Id = id });

    [HttpGet("{id:int}/votes")]
    public Task<IActionResult> Votes(int id) => Ok(new GetPollVotesQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create(SavePollCommand command)
    {
        command.Id = 0;
        return Ok(command);
    }

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, SavePollCommand command)
    {
        command.Id = id;
        return Ok(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeletePollCommand { Id = id });

    /// <summary>Seçilen kayıtları toplu aktif/pasif yapar; değişen kayıt sayısını döner.</summary>
    [HttpPut("status")]
    public Task<IActionResult> SetStatus(SetPollsStatusCommand command) => Ok(command);

    [HttpPost("{id:int}/vote")]
    public Task<IActionResult> Vote(int id, VotePollCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }
}
