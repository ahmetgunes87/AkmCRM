namespace AkmCRM.Application.Features.Tickets;

public record TicketMessageDto(long Id, int UserId, string UserFullName, string? ProfilePhoto, string Message, DateTime MessageDate);
