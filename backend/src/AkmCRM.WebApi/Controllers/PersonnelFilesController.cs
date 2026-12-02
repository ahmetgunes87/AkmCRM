using AkmCRM.Application.Features.PersonnelFiles;
using Microsoft.AspNetCore.Mvc;

namespace AkmCRM.WebApi.Controllers;

[Route("api/personnel-files")]
public class PersonnelFilesController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetPersonnelFilesQuery query) => Ok(query);

    [HttpGet("{userId:int}")]
    public Task<IActionResult> Get(int userId) => Ok(new GetPersonnelFileQuery { UserId = userId });

    [HttpPost("{userId:int}/documents")]
    public Task<IActionResult> Create(int userId, [FromForm] SavePersonnelDocumentCommand command)
    {
        command.Id = 0;
        command.UserId = userId;
        return Ok(command);
    }

    [HttpPut("documents/{id:int}")]
    public Task<IActionResult> Update(int id, [FromForm] SavePersonnelDocumentCommand command)
    {
        command.Id = id;
        return Ok(command);
    }

    [HttpDelete("documents/{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeletePersonnelDocumentCommand { Id = id });
}
