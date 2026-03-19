using DMT.Web.Application.Campaigns.Services;

namespace DMT.Web.Application.Campaigns.Extensions;

public static class CampaignServiceCollectionExtensions
{
    public static IServiceCollection AddCampaignServices(this IServiceCollection services)
    {
        services.AddScoped<CampaignService>();
        services.AddScoped<LinkService>();
        services.AddScoped<TemplateService>();
        services.AddScoped<TemplateRenderer>();

        return services;
    }
}
