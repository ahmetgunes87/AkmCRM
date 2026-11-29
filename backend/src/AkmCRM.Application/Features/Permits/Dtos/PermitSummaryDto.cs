namespace AkmCRM.Application.Features.Permits;

public record PermitSummaryDto(int RemainingAnnualLeaveDays, int ApprovedCount, int PendingCount, int RejectedCount);
