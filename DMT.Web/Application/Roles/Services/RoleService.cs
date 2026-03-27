using DMT.Web.Application.Common.Results;
using DMT.Web.Application.Roles.Commands;
using DMT.Web.Application.Roles.Results;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OneOf;

namespace DMT.Web.Application.Roles.Services;

public sealed class RoleService(IDbContextFactory<AppDbContext> dbContextFactory, ILogger<RoleService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly ILogger<RoleService> _logger = logger;

    public async Task<IReadOnlyList<RoleSummaryResult>> GetRolesAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Roles
            .OrderBy(r => r.Name)
            .ProjectToType<RoleSummaryResult>()
            .ToListAsync(cancellationToken);
    }

    public async Task<OneOf<Success, Error>> GrantRolesAsync(GrantRolesCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var roles = await db.Roles
            .Where(r => command.RoleIds.Contains(r.Id))
            .ToListAsync(cancellationToken);

        var accounts = await db.Accounts
            .Include(a => a.Roles)
            .Where(a => command.AccountIds.Contains(a.Id))
            .ToListAsync(cancellationToken);

        foreach (var role in roles)
        {
            foreach (var account in accounts)
            {
                if (!account.Roles.Contains(role))
                {
                    account.Roles.Add(role);
                }
            }
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to grant roles");
            return new Error();
        }
    }

    public async Task<OneOf<Success, Error>> RevokeRolesAsync(RevokeRolesCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var roles = await db.Roles
            .Where(r => command.RoleIds.Contains(r.Id))
            .ToListAsync(cancellationToken);

        var accounts = await db.Accounts
            .Include(a => a.Roles)
            .Where(a => command.AccountIds.Contains(a.Id))
            .ToListAsync(cancellationToken);

        foreach (var role in roles)
        {
            foreach (var account in accounts)
            {
                account.Roles.Remove(role);
            }
        }

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to revoke roles");
            return new Error();
        }
    }
}
