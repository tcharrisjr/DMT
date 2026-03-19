using DMT.Web.Infrastructure.Identity.Context;
using DMT.Web.Domain.Common.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

namespace DMT.Web.Infrastructure.Persistence.Interceptors;

public sealed class AuditedInterceptor(IIdentityContext identityContext) : SaveChangesInterceptor
{
    private readonly IIdentityContext _identityContext = identityContext;

    public override InterceptionResult<int> SavingChanges(DbContextEventData eventData, InterceptionResult<int> result)
    {
        if (eventData.Context is not null)
        {
            SetAuditFields(eventData.Context);
        }

        return base.SavingChanges(eventData, result);
    }

    public override ValueTask<InterceptionResult<int>> SavingChangesAsync(DbContextEventData eventData, InterceptionResult<int> result, CancellationToken cancellationToken = default)
    {
        if (eventData.Context is not null)
        {
            SetAuditFields(eventData.Context);
        }

        return base.SavingChangesAsync(eventData, result, cancellationToken);
    }

    private void SetAuditFields(DbContext dbContext)
    {
        var auditedEntries = dbContext.ChangeTracker.Entries<IAudited>()
            .Where(e => e.State is EntityState.Added or EntityState.Modified)
            .ToList();

        if (auditedEntries.Count == 0)
            return;

        if (_identityContext.AccountId is null)
            throw new InvalidOperationException("Authenticated user is required for auditing changes.");

        Guid accountId = _identityContext.AccountId.GetValueOrDefault();

        foreach (var entry in auditedEntries)
        {
            if (entry.State is EntityState.Added)
            {
                entry.Entity.CreatedById = accountId;
            }

            entry.Entity.ModifiedById = accountId;
        }
    }
}
