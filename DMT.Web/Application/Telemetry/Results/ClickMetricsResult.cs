using DMT.Web.Application.Telemetry.Events;

namespace DMT.Web.Application.Telemetry.Results;

public sealed class ClickMetricsResult
{
    public IReadOnlyList<ClickEvent> Clicks { get; init; } = [];
    public double Range { get; init; }
    public int CurrentClickCount => Clicks.Count;
    public int PreviousClickCount { get; init; }
    public MetricComparison ClicksComparison => new(CurrentClickCount, PreviousClickCount, Range);
}
