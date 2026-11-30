namespace AkmCRM.Application.Features.Notifications;

public record NotificationDto(int Id, NotificationType Type, string Title, string Message, string Path, DateTime CreatedDate, bool IsRead);
