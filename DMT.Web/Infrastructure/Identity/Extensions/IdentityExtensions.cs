using DMT.Web.Infrastructure.Identity.Context;
using DMT.Web.Infrastructure.Identity.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.OpenIdConnect;

namespace DMT.Web.Infrastructure.Identity.Extensions;

public static class IdentityExtensions
{
    public static IServiceCollection AddIdentityServices(this IServiceCollection services, IHostEnvironment environment, IConfiguration configuration)
    {
        services.AddSingleton<IIdentityContext, IdentityContext>();
        services.AddSingleton<IIdentityContextSetter, IdentityContext>();
        services.AddScoped<IdentityService>();

        if (environment.IsDevelopment())
        {
            services.AddSingleton<IExternalClaimsProvider, DevelopmentExternalClaimsProvider>();

            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.Cookie.HttpOnly = true;
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
                    options.ReturnUrlParameter = "redirect";
                });
        }
        else
        {
            services.AddSingleton<IExternalClaimsProvider, OidcExternalClaimsProvider>();

            services.AddAuthentication(options =>
            {
                options.DefaultScheme = CookieAuthenticationDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = OpenIdConnectDefaults.AuthenticationScheme;
            })
                .AddCookie(options =>
                {
                    options.Cookie.HttpOnly = true;
                    options.ExpireTimeSpan = TimeSpan.FromMinutes(60);
                    options.ReturnUrlParameter = "redirect";
                })
                .AddOpenIdConnect(options =>
                {
                    options.Authority = configuration.GetValue<string>("Authentication:OIDC:Authority");
                    options.ClientId = configuration.GetValue<string>("Authentication:OIDC:ClientId");
                    options.ClientSecret = configuration.GetValue<string>("Authentication:OIDC:ClientSecret");
                    options.ResponseType = configuration.GetValue<string>("Authentication:OIDC:ResponseType") ?? "code";
                    options.Scope.Clear();

                    var scopes = configuration.GetValue<string>("Authentication:OIDC:Scopes");

                    if (!string.IsNullOrWhiteSpace(scopes))
                    {
                        foreach (var scope in scopes.Split(' ', StringSplitOptions.RemoveEmptyEntries))
                        {
                            options.Scope.Add(scope);
                        }
                    }

                    options.Events.OnTokenValidated = async context =>
                    {
                        if (context.Principal is not null)
                        {
                            var identityService = context.HttpContext.RequestServices.GetRequiredService<IdentityService>();
                            context.Principal = await identityService.AuthenticateAsync(context.Principal, context.HttpContext, context.HttpContext.RequestAborted);
                        }
                    };
                });
        }

        return services;
    }
}
