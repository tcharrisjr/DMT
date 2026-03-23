namespace DMT.Web.Application.Campaigns.Results;

public sealed class CampaignSummaryResult
{
    public required Guid Id { get; init; }
    public required string Description { get; init; }
    public required string Name { get; init; }
    public required string Audience { get; init; }
    public required string Type { get; init; }
    public required bool IsActive { get; init; }
    public required DateTime CreatedOn { get; init; }
    public required DateTime ModifiedOn { get; init; }
}
