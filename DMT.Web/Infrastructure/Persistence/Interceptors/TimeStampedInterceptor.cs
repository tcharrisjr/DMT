using DMT.Web.Domain.Common.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DMT.Web.Infrastructure.Persistence.Interceptors;

public sealed class TimeStampedInterceptor : SaveChangesInterceptor
{
    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
        {
            SetTimeStamps(eventData.Context);
        }

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            SetTimeStamps(eventData.Context);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private static void SetTimeStamps(DbContext dbContext)
    {
        var timeStampedEntries = dbContext.ChangeTracker.Entries<ITimeStamped>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified)
            .ToList();

        if (timeStampedEntries.Count == 0)
            return;

        DateTime utcNow = DateTime.UtcNow;

        foreach (var entry in timeStampedEntries)
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedOn = utcNow;
            }

            entry.Entity.ModifiedOn = utcNow;
        }
    }
}
