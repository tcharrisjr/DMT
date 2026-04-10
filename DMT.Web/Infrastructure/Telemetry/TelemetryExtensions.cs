using DMT.Web.Application.Telemetry.Services;

namespace DMT.Web.Infrastructure.Telemetry;

public static class TelemetryExtensions
{
    public static IServiceCollection AddTelemetryInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ITelemetryTracker, TelemetryTracker>();
        services.AddScoped<TrackClick>();

        return services;
    }
}
