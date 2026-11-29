namespace AkmCRM.Application.Features.Permits;

public record PermitTableRowDto(int UserId, string FullName, string Email, int RemainingAnnualLeaveDays, int ApprovedCount, int PendingCount, int RejectedCount);
