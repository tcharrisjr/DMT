namespace DMT.Web.Domain.Campaigns;

public sealed class Link
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Url { get; set; }
    public string TrackingUrl { get; set; } = string.Empty;
    public required Guid CampaignId { get; set; }
}
