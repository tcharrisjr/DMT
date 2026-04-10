using Hangfire.Dashboard;

namespace DMT.Web.Infrastructure.Hangfire;

public sealed class HangfireDashboardAuthorizationFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();

        return httpContext.User.Identity?.IsAuthenticated is true && httpContext.User.IsInRole("Developer");
    }
}
