using DMT.Web.Application.Accounts.Services;
using DMT.Web.Application.Campaigns.Extensions;
using DMT.Web.Application.Roles.Services;
using DMT.Web.Application.Telemetry.Services;
using DMT.Web.Components;
using DMT.Web.Infrastructure.Campaigns;
using DMT.Web.Infrastructure.Email;
using DMT.Web.Infrastructure.Hangfire;
using DMT.Web.Infrastructure.Identity.Extensions;
using DMT.Web.Infrastructure.Identity.Filters;
using DMT.Web.Infrastructure.Identity.Middleware;
using DMT.Web.Infrastructure.Persistence;
using DMT.Web.Infrastructure.Persistence.Interceptors;
using DMT.Web.Infrastructure.Telemetry;
using EntityFramework.Exceptions.SqlServer;
using Hangfire;
using Microsoft.AspNetCore.SignalR;
using Microsoft.EntityFrameworkCore;
using MudBlazor;
using MudBlazor.Services;
using MudExtensions.Services;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Add logging services.
builder.Host.UseSerilog((hostBuilderContext, loggerConfiguration) => loggerConfiguration.ReadFrom.Configuration(hostBuilderContext.Configuration));

// Add database services.
builder.Services.AddSingleton<TimeStampedInterceptor>();
builder.Services.AddSingleton<AuditedInterceptor>();

builder.Services.AddDbContextFactory<AppDbContext>((serviceProvider, options) =>
{
    options.UseSqlServer(builder.Configuration["ConnectionStrings:AppDb"])
        .AddInterceptors(
            serviceProvider.GetRequiredService<TimeStampedInterceptor>(),
            serviceProvider.GetRequiredService<AuditedInterceptor>())
        .UseExceptionProcessor();
});

// Add background job services.
builder.Services.AddHangfire(globalConfiguration => globalConfiguration
    .UseSqlServerStorage(builder.Configuration["ConnectionStrings:HangfireDb"])
    .UseSerilogLogProvider()
    .UseFilter(new AutomaticRetryAttribute { Attempts = 3 }));

builder.Services.AddHangfireServer();

// Add email services.
builder.Services.AddEmailInfrastructure(builder.Configuration);

// Add account services.
builder.Services.AddScoped<AccountService>();

// Add campaign services.
builder.Services.AddCampaignServices();
builder.Services.AddCampaignInfrastructure();

// Add role services.
builder.Services.AddScoped<RoleService>();

// Add telemetry services.
builder.Services.AddScoped<TelemetryReader>();
builder.Services.AddTelemetryInfrastructure();

// Add MudBlazor services.
builder.Services.AddMudServices(configuration =>
{
    configuration.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomCenter;
    configuration.SnackbarConfiguration.VisibleStateDuration = 2500;
    configuration.SnackbarConfiguration.HideTransitionDuration = 400;
    configuration.SnackbarConfiguration.ShowTransitionDuration = 400;
});

builder.Services.AddMudExtensions();

// Add component services.
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddHubOptions(options => options.AddFilter<IdentityContextHubFilter>());

// Add authentication services.
builder.Services.AddIdentityServices(builder.Environment, builder.Configuration);

// Add HSTS options.
builder.Services.AddHsts(options =>
{
    options.IncludeSubDomains = true;
    options.MaxAge = TimeSpan.FromDays(365);
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);
app.UseHttpsRedirection();

app.UseAuthentication();

if (app.Environment.IsDevelopment())
{
    app.UseMiddleware<DevelopmentAuthenticationMiddleware>();
}

app.UseAuthorization();
app.UseAntiforgery();
app.UseMiddleware<IdentityContextMiddleware>();

app.UseHangfireDashboard("/hangfire", new DashboardOptions
{
    Authorization = [new HangfireDashboardAuthorizationFilter()]
});

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
