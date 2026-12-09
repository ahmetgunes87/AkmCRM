using AkmCRM.Application.Features.Account;
using AkmCRM.Application.Features.Account.Commands;
using AkmCRM.Application.Features.Account.Sessions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AkmCRM.WebApi.Controllers;

[Route("api/account")]
public class AccountController : BaseController
{
    [HttpGet("me")]
    public Task<IActionResult> Me() => Ok(new GetMeQuery());

    [HttpPut("profile")]
    public Task<IActionResult> UpdateProfile([FromForm] UpdateProfileCommand command) => Ok(command);

    [HttpPost("otp/start")]
    public Task<IActionResult> StartOtp() => Ok(new StartOtpCommand());

    [HttpPost("otp/verify")]
    [EnableRateLimiting("login")]
    public Task<IActionResult> VerifyOtp(VerifyOtpCommand command) => NoContent(command);

    [HttpPost("otp/disable")]
    [EnableRateLimiting("login")]
    public Task<IActionResult> DisableOtp(DisableOtpCommand command) => NoContent(command);

    [HttpGet("personal-information")]
    public Task<IActionResult> PersonalInformation() => Ok(new GetPersonalInformationQuery());

    [HttpPut("password")]
    public Task<IActionResult> ChangePassword(ChangePasswordCommand command) => NoContent(command);

    [HttpGet("sessions")]
    public Task<IActionResult> Sessions() => Ok(new GetMySessionsQuery());

    /// <summary>Bu cihaz dışındaki tüm oturumları kapatır; kapatılan sayıyı döner.</summary>
    [HttpDelete("sessions")]
    public Task<IActionResult> RevokeOtherSessions() => Ok(new RevokeMySessionsCommand());

    [HttpDelete("sessions/{sessionId:guid}")]
    public Task<IActionResult> RevokeSession(Guid sessionId) => Ok(new RevokeMySessionsCommand { SessionId = sessionId });
}
