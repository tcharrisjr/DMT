namespace DMT.Web.Application.Campaigns.Commands;

public sealed class AddLinkCommand
{
    public required string Name { get; init; }
    public required string Url { get; init; }
    public required Guid CampaignId { get; init; }
}
