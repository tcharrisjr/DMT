using DMT.Web.Infrastructure.Persistence;
using Mapster;
using DMT.Web.Application.Accounts.Commands;
using DMT.Web.Application.Accounts.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using System.Security;
using System.Security.Claims;

namespace DMT.Web.Infrastructure.Identity.Services;

public sealed class IdentityService(IDbContextFactory<AppDbContext> dbContextFactory, AccountService accountService, IExternalClaimsProvider externalClaimsProvider)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly AccountService _accountService = accountService;
    private readonly IExternalClaimsProvider _externalClaimsProvider = externalClaimsProvider;

    public async Task<ClaimsPrincipal> AuthenticateAsync(ClaimsPrincipal claimsPrincipal, HttpContext httpContext, CancellationToken cancellationToken = default)
    {
        var externalClaims = _externalClaimsProvider.GetClaims(claimsPrincipal);

        if (string.IsNullOrWhiteSpace(externalClaims.Uid))
            throw new SecurityException("Account Uid cannot be empty.");

        var command = externalClaims.Adapt<ProvisionAccountCommand>();
        await _accountService.ProvisionAccountAsync(command, cancellationToken);
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var account = await db.Accounts
            .Include(u => u.Roles)
            .AsNoTracking()
            .FirstOrDefaultAsync(u => u.Uid == externalClaims.Uid, cancellationToken)
            ?? throw new KeyNotFoundException($"Account with Uid '{externalClaims.Uid}' not found.");

        var claimsIdentity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
        claimsIdentity.AddClaim(new Claim(ClaimTypes.NameIdentifier, account.Id.ToString()));
        claimsIdentity.AddClaim(new Claim(ClaimTypes.Name, account.FullName));
        claimsIdentity.AddClaim(new Claim(ClaimTypes.GivenName, account.FirstName));
        claimsIdentity.AddClaim(new Claim(ClaimTypes.Surname, account.LastName));
        claimsIdentity.AddClaims(account.Roles.Select(r => new Claim(ClaimTypes.Role, r.Name)));

        return new ClaimsPrincipal(claimsIdentity);
    }
}
