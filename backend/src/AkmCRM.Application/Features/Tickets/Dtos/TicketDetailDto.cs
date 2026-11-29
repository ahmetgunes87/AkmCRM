namespace AkmCRM.Application.Features.Tickets;

public record TicketDetailDto(TicketDto Ticket, List<TicketMessageDto> Messages);
