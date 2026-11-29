using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NArchitecture.Core.Mediator;

namespace AkmCRM.WebApi.Controllers;

[ApiController]
[Authorize]
[Route("api/[controller]")]
public abstract class BaseController : ControllerBase
{
    private const string Xlsx = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

    protected IMediator Mediator => field ??= HttpContext.RequestServices.GetRequiredService<IMediator>();

    protected async Task<IActionResult> Ok<T>(IRequest<T> request) => base.Ok(await Mediator.Send(request, HttpContext.RequestAborted));

    protected async Task<IActionResult> NoContent(IRequest request)
    {
        await Mediator.Send(request, HttpContext.RequestAborted);
        return base.NoContent();
    }

    protected async Task<IActionResult> Excel(IRequest<byte[]> request, string fileName) =>
        File(await Mediator.Send(request, HttpContext.RequestAborted), Xlsx, fileName);
}
