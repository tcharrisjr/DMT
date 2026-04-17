using DMT.Web.Infrastructure.Persistence.Interceptors;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Infrastructure.Persistence.Extensions;

public static class PersistenceExtensions
{
    public static IServiceCollection AddDatabaseInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<TimeStampedInterceptor>();
        services.AddSingleton<AuditedInterceptor>();

        services.AddDbContextFactory<AppDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration["ConnectionStrings:AppDb"])
                .AddInterceptors(
                    serviceProvider.GetRequiredService<TimeStampedInterceptor>(),
                    serviceProvider.GetRequiredService<AuditedInterceptor>());
        });

        services.AddDbContextFactory<JdsDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration["ConnectionStrings:JdsDb"]);
        });

        services.AddDbContextFactory<AwgDbContext>((serviceProvider, options) =>
        {
            options.UseSqlServer(configuration["ConnectionStrings:AwgDb"]);
        });

        return services;
    }
}
