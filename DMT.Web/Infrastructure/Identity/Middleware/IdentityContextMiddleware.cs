using DMT.Web.Infrastructure.Identity.Context;
using DMT.Web.Infrastructure.Identity.Extensions;

namespace DMT.Web.Infrastructure.Identity.Middleware;

public sealed class IdentityContextMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task Invoke(HttpContext httpContext, IIdentityContextSetter identityContextSetter)
    {
        try
        {
            Guid? accountId = null;
            IReadOnlyList<string> roles = [];

            if (httpContext.User?.Identity?.IsAuthenticated is true)
            {
                accountId = httpContext.User.GetAccountId();
                roles = httpContext.User.GetRoles();
            }

            identityContextSetter.Set(accountId, roles);
            await _next(httpContext);
        }
        finally
        {
            identityContextSetter.Clear();
        }
    }
}
