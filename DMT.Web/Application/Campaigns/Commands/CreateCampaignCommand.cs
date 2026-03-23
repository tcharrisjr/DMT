namespace DMT.Web.Application.Campaigns.Commands;

public sealed class CreateCampaignCommand
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Audience { get; init; }
    public required string Type { get; init; }
}
