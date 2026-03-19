using DMT.Web.Infrastructure.Identity.Claims;
using System.Security.Claims;

namespace DMT.Web.Infrastructure.Identity.Services;

public interface IExternalClaimsProvider
{
    ExternalClaims GetClaims(ClaimsPrincipal claimsPrincipal);
}
