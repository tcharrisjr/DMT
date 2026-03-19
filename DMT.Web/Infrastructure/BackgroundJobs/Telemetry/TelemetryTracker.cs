using DMT.Web.Infrastructure.Identity.Context;
using Hangfire;
using DMT.Web.Application.Telemetry.Services;

namespace DMT.Web.Infrastructure.BackgroundJobs.Telemetry;

public sealed class TelemetryTracker(IBackgroundJobClient backgroundJobClient, IIdentityContext identityContext) : ITelemetryTracker
{
    private readonly IBackgroundJobClient _backgroundJobClient = backgroundJobClient;
    private readonly IIdentityContext _identityContext = identityContext;

    private bool ShouldTrack()
        => !_identityContext.Roles.Any(r => r is "DASH" or "JDS");

    public void TrackClick(Guid accountId, Guid linkId, DateTime timestamp, Guid? templateId = null)
    {
        if (ShouldTrack())
        {
            _backgroundJobClient.Enqueue<TrackClick>(job => job.ExecuteAsync(accountId, linkId, timestamp, templateId));
        }
    }
}
