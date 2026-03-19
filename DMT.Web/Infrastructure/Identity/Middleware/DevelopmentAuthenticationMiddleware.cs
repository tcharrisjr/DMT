using DMT.Web.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace DMT.Web.Infrastructure.Identity.Middleware;

public sealed class DevelopmentAuthenticationMiddleware(RequestDelegate next)
{
    private readonly RequestDelegate _next = next;

    public async Task InvokeAsync(HttpContext httpContext)
    {
        if (httpContext.User.Identity?.IsAuthenticated != true)
        {
            var identityService = httpContext.RequestServices.GetRequiredService<IdentityService>();
            var principal = await identityService.AuthenticateAsync(new ClaimsPrincipal(), httpContext, httpContext.RequestAborted);
            await httpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);
            httpContext.User = principal;
        }

        await _next(httpContext);
    }
}
