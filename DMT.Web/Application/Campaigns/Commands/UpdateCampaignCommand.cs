namespace DMT.Web.Application.Campaigns.Commands;

public sealed record UpdateCampaignCommand
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Audience { get; init; }
    public required string Type { get; init; }
    public required string Description { get; init; }
    public bool IsActive { get; init; }
}
