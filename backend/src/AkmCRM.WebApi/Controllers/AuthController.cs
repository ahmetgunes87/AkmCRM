using AkmCRM.Application.Features.Auth;
using AkmCRM.Application.Features.Auth.Commands;
using AkmCRM.Application.Features.Auth.Queries;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace AkmCRM.WebApi.Controllers;

[AllowAnonymous]
[Route("api/auth")]
public class AuthController : BaseController
{
    private const string CookieName = "akm_refresh";

    [HttpPost("login")]
    [EnableRateLimiting("login")]
    public async Task<IActionResult> Login(LoginRequest login)
    {
        LoginResult outcome = await Mediator.Send(new LoginCommand { Login = login }, HttpContext.RequestAborted);
        return outcome.Result is null ? Ok(new { RequiresCode = true }) : Respond(outcome.Result);
    }

    [HttpPost("forgot-password")]
    [EnableRateLimiting("login")]
    public Task<IActionResult> ForgotPassword(ForgotPasswordCommand command) => NoContent(command);

    [HttpPost("reset-password/validate")]
    [EnableRateLimiting("login")]
    public Task<IActionResult> ValidateResetToken(ValidateResetTokenQuery query) => Ok(query);

    [HttpPost("reset-password")]
    [EnableRateLimiting("login")]
    public Task<IActionResult> ResetPassword(ResetPasswordCommand command) => NoContent(command);

    [HttpPost("refresh")]
    public async Task<IActionResult> Refresh() =>
        Respond(await Mediator.Send(new RefreshCommand { Token = Request.Cookies[CookieName] }));

    [HttpPost("logout")]
    public async Task<IActionResult> Logout()
    {
        await Mediator.Send(new LogoutCommand { Token = Request.Cookies[CookieName] });
        Response.Cookies.Delete(CookieName, CookieOptions(null));
        return NoContent();
    }

    private OkObjectResult Respond(AuthResult result)
    {
        // Süresiz çerez tarayıcı kapanınca silinir.
        Response.Cookies.Append(CookieName, result.RefreshToken, CookieOptions(result.IsPersistent ? result.RefreshTokenExpiration : null));
        return Ok(new { result.AccessToken, result.User });
    }

    private CookieOptions CookieOptions(DateTime? expires) =>
        new()
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Strict,
            Path = "/api/auth",
            Expires = expires,
        };
}
