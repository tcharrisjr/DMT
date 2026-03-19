using DMT.Web.Infrastructure.Identity.Context;
using DMT.Web.Infrastructure.Identity.Extensions;
using Microsoft.AspNetCore.SignalR;

namespace DMT.Web.Infrastructure.Identity.Filters;

public sealed class IdentityContextHubFilter(IIdentityContextSetter identityContextSetter) : IHubFilter
{
    private readonly IIdentityContextSetter _identityContextSetter = identityContextSetter;

    public async ValueTask<object?> InvokeMethodAsync(HubInvocationContext hubInvocationContext, Func<HubInvocationContext, ValueTask<object?>> next)
    {
        try
        {
            Guid? accountId = null;
            IReadOnlyList<string> roles = [];

            if (hubInvocationContext.Context?.User?.Identity?.IsAuthenticated is true)
            {
                accountId = hubInvocationContext.Context.User.GetAccountId();
                roles = hubInvocationContext.Context.User.GetRoles();
            }

            _identityContextSetter.Set(accountId, roles);
            return await next(hubInvocationContext);
        }
        finally
        {
            _identityContextSetter.Clear();
        }
    }
}
