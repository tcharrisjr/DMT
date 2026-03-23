namespace DMT.Web.Application.Telemetry.Services;

public interface ITelemetryTracker
{
    void TrackClick(Guid campaignId, Guid linkId, DateTime timestamp, Guid? templateId = null);
}
