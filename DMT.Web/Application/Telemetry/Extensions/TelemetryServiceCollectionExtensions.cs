using DMT.Web.Application.Telemetry.Services;
using DMT.Web.Infrastructure.BackgroundJobs.Telemetry;

namespace DMT.Web.Application.Telemetry.Extensions;

public static class TelemetryServiceCollectionExtensions
{
    public static IServiceCollection AddTelemetryServices(this IServiceCollection services)
    {
        services.AddScoped<TelemetryReader>();
        services.AddScoped<ITelemetryTracker, TelemetryTracker>();
        services.AddScoped<TrackClick>();

        return services;
    }
}
