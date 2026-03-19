using DMT.Web.Application.Accounts.Commands;
using DMT.Web.Application.Accounts.Results;
using DMT.Web.Application.Roles.Results;
using DMT.Web.Domain.Accounts;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Application.Accounts.Services;

public sealed class AccountService(IDbContextFactory<AppDbContext> dbContextFactory)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;

    public async Task<IReadOnlyList<AccountProfileResult>> GetAccountsAsync(bool? isActive = null, string? role = null, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var accounts = db.Accounts.AsQueryable();

        if (isActive.HasValue)
        {
            accounts = accounts.Where(a => a.IsActive == isActive);
        }

        if (!string.IsNullOrWhiteSpace(role))
        {
            accounts = accounts.Where(a => a.Roles.Any(r => r.Name == role));
        }

        return await accounts
            .OrderBy(a => a.LastName)
                .ThenBy(a => a.FirstName)
            .ProjectToType<AccountProfileResult>()
            .ToListAsync(cancellationToken);
    }

    public async Task<AccountProfileResult> GetAccountProfileAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Accounts
            .ProjectToType<AccountProfileResult>()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException($"Account '{id}' not found.");
    }

    public async Task ProvisionAccountAsync(ProvisionAccountCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.Uid == command.Uid, cancellationToken);
        bool isNewAccount = account is null;

        if (account is null)
        {
            account = command.Adapt<Account>();
            db.Accounts.Add(account);
        }
        else
        {
            command.Adapt(account);

            if (!account.IsActive)
            {
                account.Activate();
            }
        }

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task ActivateAccountAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var account = await db.Accounts.FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Account not found");

        account.Activate();
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeactivateAccountAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var account = await db.Accounts
            .Include(a => a.Roles)
            .AsSplitQuery()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException("Account not found");

        account.Deactivate();
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<RoleSummaryResult>> GetAccountRolesAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        if (!await db.Accounts.AnyAsync(a => a.Id == id, cancellationToken))
            throw new KeyNotFoundException($"Account '{id}' not found.");

        return await db.Accounts
            .Where(a => a.Id == id)
            .SelectMany(a => a.Roles)
            .ProjectToType<RoleSummaryResult>()
            .ToListAsync(cancellationToken);
    }
}
