namespace DMT.Web.Application.Campaigns.Commands;

public sealed record AddLinkCommand
{
    public required string Name { get; init; }
    public required string Url { get; init; }
    public Guid CampaignId { get; init; }
}
