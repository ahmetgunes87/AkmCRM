using AkmCRM.Application.Features.Notifications;
using Microsoft.AspNetCore.Mvc;

namespace AkmCRM.WebApi.Controllers;

/// <summary>Her kullanıcı yalnızca kendi bildirimlerine erişir.</summary>
[Route("api/notifications")]
public class NotificationsController : BaseController
{
    [HttpGet]
    public Task<IActionResult> GetList([FromQuery] GetMyNotificationsQuery query) => Ok(query);

    [HttpGet("unread-count")]
    public Task<IActionResult> UnreadCount() => Ok(new GetUnreadNotificationCountQuery());

    [HttpPut("{id:int}/read")]
    public Task<IActionResult> MarkRead(int id) => NoContent(new MarkNotificationsReadCommand { Id = id });

    [HttpPut("read")]
    public Task<IActionResult> MarkAllRead() => NoContent(new MarkNotificationsReadCommand());

    [HttpDelete("{id:int}")]
    public Task<IActionResult> Delete(int id) => NoContent(new DeleteNotificationsCommand { Id = id });

    /// <summary>Günlük hatırlatmaları hemen çalıştırır (Admin).</summary>
    [HttpPost("reminders/run")]
    public Task<IActionResult> RunReminders() => Ok(new RunRemindersCommand());

    [HttpDelete("read")]
    public Task<IActionResult> DeleteRead() => NoContent(new DeleteNotificationsCommand());
}
