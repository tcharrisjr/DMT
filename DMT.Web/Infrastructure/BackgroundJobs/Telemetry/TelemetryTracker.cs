using DMT.Web.Application.Telemetry.Services;
using DMT.Web.Infrastructure.Identity.Context;
using Hangfire;

namespace DMT.Web.Infrastructure.BackgroundJobs.Telemetry;

public sealed class TelemetryTracker(IBackgroundJobClient backgroundJobClient, IIdentityContext identityContext) : ITelemetryTracker
{
    private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient;
    private readonly IIdentityContext _identityContext = identityContext;

    private bool ShouldTrack()
        => !_identityContext.Roles.Any(r => r is "DASH" or "JDS");

    public void TrackClick(Guid campaignId, Guid linkId, DateTime timestamp, Guid? templateId = null)
    {
        if (ShouldTrack())
        {
            Guid accountId = _identityContext.AccountId.GetValueOrDefault();
            _backgroundJobClient.Enqueue<TrackClick>(job => job.ExecuteAsync(accountId, campaignId, linkId, timestamp, templateId));
        }
    }
}
