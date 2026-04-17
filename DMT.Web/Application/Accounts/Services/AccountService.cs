using DMT.Web.Application.Accounts.Commands;
using DMT.Web.Application.Accounts.Results;
using DMT.Web.Application.Roles.Results;
using DMT.Web.Domain.Accounts;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using OneOf;
using OneOf.Types;

namespace DMT.Web.Application.Accounts.Services;

public sealed class AccountService(IDbContextFactory<AppDbContext> dbContextFactory, IDbContextFactory<JdsDbContext> jdsDbContextFactory, IDbContextFactory<AwgDbContext> awgDbContextFactory, ILogger<AccountService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly IDbContextFactory<JdsDbContext> _jdsDbContextFactory = jdsDbContextFactory;
    private readonly IDbContextFactory<AwgDbContext> _awgDbContextFactory = awgDbContextFactory;
    private readonly ILogger<AccountService> _logger = logger;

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

    public async Task<OneOf<IReadOnlyList<AccountProfileResult>, Error>> GetJdsAccountsAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = await _jdsDbContextFactory.CreateDbContextAsync(cancellationToken);
            var accounts = db.Accounts.AsQueryable();

            if (isActive.HasValue)
            {
                accounts = accounts.Where(a => a.IsActive == isActive);
            }

            return await accounts
                .OrderBy(a => a.LastName)
                    .ThenBy(a => a.FirstName)
                .ProjectToType<AccountProfileResult>()
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException)
        {
            _logger.LogError(ex, "Failed to retrieve JDS accounts");
            return new Error();
        }
    }

    public async Task<OneOf<IReadOnlyList<AccountProfileResult>, Error>> GetAwgAccountsAsync(bool? isActive = null, CancellationToken cancellationToken = default)
    {
        try
        {
            await using var db = await _awgDbContextFactory.CreateDbContextAsync(cancellationToken);
            var accounts = db.Accounts.AsQueryable();

            if (isActive.HasValue)
            {
                accounts = accounts.Where(a => a.IsActive == isActive);
            }

            return await accounts
                .OrderBy(a => a.LastName)
                    .ThenBy(a => a.FirstName)
                .ProjectToType<AccountProfileResult>()
                .ToListAsync(cancellationToken);
        }
        catch (Exception ex) when (ex is SqlException or InvalidOperationException)
        {
            _logger.LogError(ex, "Failed to retrieve AWG accounts");
            return new Error();
        }
    }

    public async Task<OneOf<AccountDetailsResult, NotFound>> GetAccountDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var account = await db.Accounts
            .Include(a => a.Roles.OrderBy(r => r.Name))
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (account is null)
        {
            _logger.LogWarning("Account {Id} not found", id);
            return new NotFound();
        }

        return new AccountDetailsResult
        {
            Profile = account.Adapt<AccountProfileResult>(),
            Roles = account.Roles.Adapt<IReadOnlyList<RoleSummaryResult>>()
        };
    }

    public async Task<OneOf<AccountProfileResult, NotFound>> GetAccountProfileAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var account = await db.Accounts
            .ProjectToType<AccountProfileResult>()
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (account is null)
        {
            _logger.LogWarning("Account {Id} not found", id);
            return new NotFound();
        }

        return account;
    }

    public async Task<OneOf<Success, Error>> ProvisionAccountAsync(ProvisionAccountCommand command, CancellationToken cancellationToken = default)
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

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to provision account {Uid}", command.Uid);
            return new Error();
        }
    }

    public async Task<OneOf<Success, NotFound, Error>> ActivateAccountAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var account = await db.Accounts.FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (account is null)
        {
            _logger.LogWarning("Account {Id} not found during activation", id);
            return new NotFound();
        }

        account.Activate();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to activate account {Id}", id);
            return new Error();
        }
    }

    public async Task<OneOf<Success, NotFound, Error>> DeactivateAccountAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var account = await db.Accounts
            .Include(a => a.Roles)
            .FirstOrDefaultAsync(a => a.Id == id, cancellationToken);

        if (account is null)
        {
            _logger.LogWarning("Account {Id} not found during deactivation", id);
            return new NotFound();
        }

        account.Deactivate();

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to deactivate account {Id}", id);
            return new Error();
        }
    }
}
