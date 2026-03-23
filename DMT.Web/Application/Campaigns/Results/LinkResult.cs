namespace DMT.Web.Application.Campaigns.Results;

public sealed class LinkResult
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Url { get; init; }
    public required string TrackingUrl { get; init; }
    public required Guid CampaignId { get; init; }
}
