using DMT.Web.Domain.Accounts;
using DMT.Web.Domain.Campaigns;

namespace DMT.Web.Domain.Telemetry;

public sealed class Click
{
    public required Guid AccountId { get; init; }
    public Account Account { get; private set; } = default!;

    public required Guid CampaignId { get; init; }
    public Campaign Campaign { get; private set; } = default!;

    public required Guid LinkId { get; init; }
    public Link Link { get; private set; } = default!;

    public Guid? TemplateId { get; init; }
    public Template? Template { get; private set; }

    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}
