using DMT.Web.Application.Accounts.Results;
using DMT.Web.Application.Campaigns.Results;

namespace DMT.Web.Application.Telemetry.Events;

public sealed class ClickEvent
{
    public required AccountProfileResult Account { get; init; }
    public required LinkResult Link { get; init; }
    public required DateTime Timestamp { get; init; }
    public TemplateSummaryResult? Template { get; init; }
}
