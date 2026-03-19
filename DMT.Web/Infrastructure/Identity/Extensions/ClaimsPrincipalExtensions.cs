using System.Security.Claims;

namespace DMT.Web.Infrastructure.Identity.Extensions;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetAccountId(this ClaimsPrincipal claimsPrincipal)
    {
        string? value = claimsPrincipal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? throw new InvalidOperationException($"Required claim '{ClaimTypes.NameIdentifier}' is missing from principal.");

        if (!Guid.TryParse(value, out Guid id))
            throw new InvalidOperationException($"Invalid GUID '{value}' for claim '{ClaimTypes.NameIdentifier}'.");

        return id;
    }

    public static IReadOnlyList<string> GetRoles(this ClaimsPrincipal claimsPrincipal)
    => [.. claimsPrincipal.FindAll(ClaimTypes.Role).Select(c => c.Value)];
}
