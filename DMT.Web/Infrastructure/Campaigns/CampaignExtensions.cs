using DMT.Web.Application.Campaigns.Services;

namespace DMT.Web.Infrastructure.Campaigns;

public static class CampaignExtensions
{
    public static IServiceCollection AddCampaignInfrastructure(this IServiceCollection services)
    {
        services.AddScoped<ICampaignDispatcher, CampaignDispatcher>();
        services.AddScoped<SendCampaignEmails>();

        return services;
    }
}
