namespace AkmCRM.Domain.Enums;

public enum NotificationType : byte
{
    TicketAssigned = 1,
    Permit = 2,
    Cost = 3,
    Advance = 4,
    Demand = 5,
    EmployeeOfTheMonth = 6,

    // Günlük hatırlatmalar
    DocumentExpiring = 7,
    DocumentExpired = 8,
    PendingPermits = 9,
    PendingCosts = 10,
    PendingAdvances = 11,
    Birthday = 12,
    WorkAnniversary = 13,

    // Onaylayıcılara yeni (veya yeniden onaya gönderilen) talep
    PermitRequested = 14,
    CostRequested = 15,
    AdvanceRequested = 16,
    DemandRequested = 17,

    // Güvenlik
    AccountLocked = 18,
}
