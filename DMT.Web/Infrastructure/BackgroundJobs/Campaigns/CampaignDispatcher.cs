using DMT.Web.Application.Campaigns.Services;
using Hangfire;

namespace DMT.Web.Infrastructure.BackgroundJobs.Campaigns;

public sealed class CampaignDispatcher(IBackgroundJobClient backgroundJobClient) : ICampaignDispatcher
{
    private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient;

    public void Dispatch(Guid campaignId) =>
        _backgroundJobClient.Enqueue<SendCampaignEmails>(job => job.ExecuteAsync(campaignId));
}
