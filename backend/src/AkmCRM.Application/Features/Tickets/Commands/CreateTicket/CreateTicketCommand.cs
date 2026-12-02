namespace AkmCRM.Application.Features.Tickets;

public class CreateTicketCommand : IRequest<int>, ISecuredRequest, ITransactionalRequest
{
    public int? RoleId { get; set; }
    public int? AppointedUserId { get; set; }
    public byte Priority { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    string[] ISecuredRequest.Roles => [TicketsOperationClaims.Create];

    public class Validator : AbstractValidator<CreateTicketCommand>
    {
        public Validator()
        {
            RuleFor(x => x.RoleId)
                .Must((ticket, _) => ticket.RoleId is not null ^ ticket.AppointedUserId is not null)
                .WithMessage("Lütfen 'Departman' veya 'Kullanıcı' seçiniz.");
            RuleFor(x => x.Subject).NotEmpty().Length(2, 100);
            RuleFor(x => x.Priority).Must(x => Enum.IsDefined((EnumItem.PriorityLevel)x)).WithMessage("'Öncelik Seviyesi' Seçiniz.");
            RuleFor(x => x.Message).NotEmpty().MaximumLength(4000);
        }
    }

    public class Handler(
        ITicketRepository tickets,
        ITicketMessageRepository messages,
        IUserRepository users,
        IRoleRepository roles,
        ICurrentUser currentUser,
        NotificationService notifications,
        IAuditLogger audit
    ) : IRequestHandler<CreateTicketCommand, int>
    {
        public async Task<int> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
        {
            if (request.AppointedUserId is { } userId && !await users.AnyAsync(x => x.Id == userId && x.IsActive, cancellationToken: cancellationToken))
                throw new BusinessException("Seçilen kullanıcı aktif değil.");
            if (request.RoleId is { } roleId && !await roles.AnyAsync(x => x.Id == roleId && x.Name != RoleNames.Admin, cancellationToken: cancellationToken))
                throw new BusinessException("Geçersiz departman seçimi.");

            DateTime now = Clock.Now;
            Ticket ticket = new()
            {
                RoleId = request.RoleId,
                AppointedUserId = request.AppointedUserId,
                RequestUserId = currentUser.Id,
                TicketDate = now,
                Priority = request.Priority,
                Subject = request.Subject.Trim(),
                Status = (byte)EnumItem.TicketStatus.Acik,
            };
            await tickets.AddAsync(ticket, cancellationToken);
            await messages.AddAsync(
                new TicketMessage { TicketId = ticket.Id, UserId = currentUser.Id, Message = request.Message, MessageDate = now },
                cancellationToken
            );
            string requester = await users.Query().Where(x => x.Id == currentUser.Id).Select(x => x.FullName).FirstAsync(cancellationToken);
            await notifications.TicketAssignedAsync(ticket, requester, cancellationToken);
            await audit.AddAsync(LogOperations.Create, LogModules.Tickets, $"adlı kullanıcı tarafından #{ticket.Subject} konu başlıklı destek talebi açıldı.", cancellationToken: cancellationToken);
            return ticket.Id;
        }
    }
}
