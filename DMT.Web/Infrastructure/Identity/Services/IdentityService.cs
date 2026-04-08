using DMT.Web.Application.Accounts.Commands;
using DMT.Web.Application.Accounts.Services;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security;
using System.Security.Claims;

namespace DMT.Web.Infrastructure.Identity.Services;

public sealed class IdentityService(IDbContextFactory<AppDbContext> dbContextFactory, IExternalClaimsProvider externalClaimsProvider, AccountService accountService)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly IExternalClaimsProvider _externalClaimsProvider = externalClaimsProvider;
    private readonly AccountService _accountService = accountService;

    public async Task<ClaimsPrincipal> AuthenticateAsync(ClaimsPrincipal claimsPrincipal, CancellationToken cancellationToken = default)
    {
        var externalClaims = _externalClaimsProvider.GetClaims(claimsPrincipal);
        var command = externalClaims.Adapt<ProvisionAccountCommand>();
        var result = await _accountService.ProvisionAccountAsync(command, cancellationToken);

        if (result.IsT1)
            throw new SecurityException($"Failed to provision account {externalClaims.Uid}");

        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var account = await db.Accounts
            .Include(u => u.Roles)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Uid == externalClaims.Uid, cancellationToken)
            ?? throw new SecurityException($"Account with UID {externalClaims.Uid} not found after provisioning");

        var claimsIdentity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
        claimsIdentity.AddClaim(new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()));
        claimsIdentity.AddClaim(new Claim(ClaimTypes.GivenName, account.FirstName));
        claimsIdentity.AddClaim(new Claim(ClaimTypes.Surname, account.LastName));
        claimsIdentity.AddClaims(account.Roles.Select(r => new Claim(ClaimTypes.Role, r.Name)));

        return new ClaimsPrincipal(claimsIdentity);
    }
}
