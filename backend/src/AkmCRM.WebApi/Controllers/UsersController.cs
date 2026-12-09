using AkmCRM.Application.Features.Account.Sessions;
using AkmCRM.Application.Features.Users.Commands;
using AkmCRM.Application.Features.Users.Queries;
using Microsoft.AspNetCore.Mvc;

namespace AkmCRM.WebApi.Controllers;

[Route("api/users")]
public class UsersController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetUsersQuery query) => Ok(query);

    [HttpGet("lookup")]
    public Task<IActionResult> Lookup([FromQuery] GetUserLookupQuery query) => Ok(query);

    [HttpGet("{id:int}")]
    public Task<IActionResult> Get(int id) => Ok(new GetUserByIdQuery { Id = id });

    [HttpPost]
    public Task<IActionResult> Create(CreateUserCommand command) => Ok(command);

    [HttpPut("{id:int}")]
    public Task<IActionResult> Update(int id, UpdateUserCommand command)
    {
        command.Id = id;
        return NoContent(command);
    }

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteUserCommand { Id = id });

    /// <summary>Seçilen kayıtları toplu aktif/pasif yapar; değişen kayıt sayısını döner.</summary>
    [HttpPut("status")]
    public Task<IActionResult> SetStatus(SetUsersStatusCommand command) => Ok(command);

    /// <summary>Hatalı denemeler nedeniyle kilitlenen hesabın kilidini kaldırır.</summary>
    [HttpPost("{id:int}/unlock")]
    public Task<IActionResult> Unlock(int id) => NoContent(new UnlockUserCommand { Id = id });

    [HttpGet("{id:int}/sessions")]
    public Task<IActionResult> Sessions(int id) => Ok(new GetUserSessionsQuery { UserId = id });

    /// <summary>Kullanıcının tüm oturumlarını kapatır (yalnızca Admin).</summary>
    [HttpDelete("{id:int}/sessions")]
    public Task<IActionResult> RevokeSessions(int id) => Ok(new RevokeUserSessionsCommand { UserId = id });

    [HttpDelete("{id:int}/sessions/{sessionId:guid}")]
    public Task<IActionResult> RevokeSession(int id, Guid sessionId) => Ok(new RevokeUserSessionsCommand { UserId = id, SessionId = sessionId });

    [HttpGet("{id:int}/detail")]
    public Task<IActionResult> GetDetail(int id) => Ok(new GetUserDetailQuery { UserId = id });

    [HttpPut("{id:int}/detail")]
    public Task<IActionResult> SaveDetail(int id, SaveUserDetailCommand command)
    {
        command.UserId = id;
        return NoContent(command);
    }
}
