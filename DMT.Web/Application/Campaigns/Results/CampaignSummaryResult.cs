namespace DMT.Web.Application.Campaigns.Results;

public sealed record CampaignSummaryResult
{
    public Guid Id { get; init; }
    public required string Description { get; init; }
    public required string Name { get; init; }
    public required string Audience { get; init; }
    public required string Type { get; init; }
    public bool IsActive { get; init; }
    public DateTime CreatedOn { get; init; }
    public DateTime ModifiedOn { get; init; }
}
