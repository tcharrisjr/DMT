namespace DMT.Web.Application.Campaigns.Commands;

public sealed class UpdateLinkCommand
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Url { get; init; }
    public required Guid CampaignId { get; init; }
}
