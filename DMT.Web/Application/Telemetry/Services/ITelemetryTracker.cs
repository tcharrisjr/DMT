namespace DMT.Web.Application.Telemetry.Services;

public interface ITelemetryTracker
{
    void TrackClick(Guid accountId, Guid linkId, DateTime timestamp, Guid? templateId = null);
}
