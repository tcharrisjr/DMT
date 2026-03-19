using DMT.Web.Application.Accounts.Results;
using DMT.Web.Application.Campaigns.Results;

namespace DMT.Web.Application.Telemetry.Events;

public sealed record ClickEvent(AccountProfileResult Account, LinkResult Link, DateTime Timestamp, TemplateSummaryResult? Template = null);
