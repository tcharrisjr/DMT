using DMT.Web.Infrastructure.Identity.Claims;
using System.Security;
using System.Security.Claims;

namespace DMT.Web.Infrastructure.Identity.Services;

public sealed class OidcExternalClaimsProvider : IExternalClaimsProvider
{
    public ExternalClaims GetClaims(ClaimsPrincipal claimsPrincipal)
    {
        string RequiredClaim(string claimType)
            => claimsPrincipal.FindFirstValue(claimType)
            ?? throw new SecurityException($"Required claim '{claimType}' is missing from the principal.");

        string? OptionalClaim(string claimType)
        {
            string? value = claimsPrincipal.FindFirstValue(claimType);
            return (string.IsNullOrWhiteSpace(value) || value.Equals("null", StringComparison.OrdinalIgnoreCase)) ? null : value;
        }

        return new ExternalClaims
        {
            Uid = RequiredClaim("UID"),
            FirstName = RequiredClaim("FirstName"),
            LastName = RequiredClaim("LastName"),
            PersonaType = RequiredClaim("PersonaType"),
            Rank = OptionalClaim("Rank"),
            Service = OptionalClaim("Service"),
            Organization = RequiredClaim("Organization"),
            Suborganization = RequiredClaim("Suborganization"),
            Division = OptionalClaim("Division"),
            JobTitle = OptionalClaim("JobTitle"),
            EmailAddress = RequiredClaim("EmailAddress"),
            PhoneNumber = OptionalClaim("PhoneNumber")
        };
    }
}
