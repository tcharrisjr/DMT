using DMT.Web.Infrastructure.Identity.Claims;
using System.Security.Claims;

namespace DMT.Web.Infrastructure.Identity.Services;

public sealed class DevelopmentExternalClaimsProvider : IExternalClaimsProvider
{
    public ExternalClaims GetClaims(ClaimsPrincipal claimsPrincipal)
    {

        return new ExternalClaims
        {
            Uid = "test",
            FirstName = "Timothy",
            LastName = "Harris",
            PersonaType = "test",
            Rank = null,
            Service = null,
            Organization = "test",
            Suborganization = "test",
            Division = null,
            JobTitle = null,
            EmailAddress = "timothyharris85@gmail.com",
            PhoneNumber = null
        };
    }
}
