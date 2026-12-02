using AkmCRM.Application.Common;
using AkmCRM.Persistence.Contexts;
using Microsoft.EntityFrameworkCore;

namespace AkmCRM.Persistence.Maintenance;

public class LogArchiver(AkmCrmDbContext context) : ILogArchiver
{
    public async Task<int> ArchiveAsync(DateTime before, CancellationToken cancellationToken)
    {
        int total = 0, moved;
        do
        {
            // Tek komut olduğu için taşıma atomiktir; küçük parçalar tabloyu kilitlemez.
            moved = await context.Database.ExecuteSqlAsync(
                $"DELETE TOP (2000) FROM Logs OUTPUT deleted.Id, deleted.UserId, deleted.Ip, deleted.Operation, deleted.Module, deleted.[Text], deleted.[Date] INTO LogArchives (Id, UserId, Ip, Operation, Module, [Text], [Date]) WHERE [Date] < {before}",
                cancellationToken
            );
            total += moved;
        } while (moved > 0);
        return total;
    }
}
