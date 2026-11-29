using AkmCRM.Application.Features.Account;
using AkmCRM.Application.Features.Account.Commands;
using Microsoft.AspNetCore.Mvc;

namespace AkmCRM.WebApi.Controllers;

[Route("api/account")]
public class AccountController : BaseController
{
    [HttpGet("me")]
    public Task<IActionResult> Me() => Ok(new GetMeQuery());

    [HttpPut("profile")]
    public Task<IActionResult> UpdateProfile([FromForm] UpdateProfileCommand command) => Ok(command);

    [HttpGet("personal-information")]
    public Task<IActionResult> PersonalInformation() => Ok(new GetPersonalInformationQuery());

    [HttpPut("password")]
    public Task<IActionResult> ChangePassword(ChangePasswordCommand command) => NoContent(command);
}
