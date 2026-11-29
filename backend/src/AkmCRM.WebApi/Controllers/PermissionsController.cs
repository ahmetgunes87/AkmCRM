using AkmCRM.Application.Features.Account;
using AkmCRM.Application.Features.Permissions;
using Microsoft.AspNetCore.Mvc;

namespace AkmCRM.WebApi.Controllers;

/// <summary>Yalnızca Admin.</summary>
[Route("api/permissions")]
public class PermissionsController : BaseController
{
    [HttpGet("catalog")]
    public Task<IActionResult> Catalog() => Ok(new GetPermissionCatalogQuery());

    [HttpGet("roles")]
    public Task<IActionResult> Roles() => Ok(new GetRolesQuery());

    [HttpPost("roles")]
    public Task<IActionResult> CreateRole(SaveRoleCommand command)
    {
        command.Id = 0;
        return Ok(command);
    }

    [HttpPut("roles/{id:int}")]
    public Task<IActionResult> UpdateRole(int id, SaveRoleCommand command)
    {
        command.Id = id;
        return Ok(command);
    }

    [HttpDelete("roles/{id:int}")]
    public Task<IActionResult> DeleteRole(int id) => NoContent(new DeleteRoleCommand { Id = id });

    [HttpGet("users/{userId:int}")]
    public Task<IActionResult> GetUser(int userId) => Ok(new GetUserPermissionsQuery { UserId = userId });

    [HttpPut("users/{userId:int}")]
    public Task<IActionResult> SetUser(int userId, SetUserPermissionsCommand command)
    {
        command.UserId = userId;
        return NoContent(command);
    }

    /// <summary>Telefonunu kaybeden kullanıcının iki aşamalı doğrulamasını sıfırlar.</summary>
    [HttpDelete("users/{userId:int}/otp")]
    public Task<IActionResult> ResetOtp(int userId) => NoContent(new ResetUserOtpCommand { UserId = userId });
}
