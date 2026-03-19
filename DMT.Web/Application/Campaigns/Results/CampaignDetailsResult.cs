using DMT.Web.Application.Accounts.Results;

namespace DMT.Web.Application.Campaigns.Results;

public sealed record CampaignDetailsResult
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Audience { get; init; }
    public required string Type { get; init; }
    public bool IsActive { get; init; }

    public DateTime CreatedOn { get; init; }
    public required AccountProfileResult CreatedBy { get; init; }

    public DateTime ModifiedOn { get; init; }
    public required AccountProfileResult ModifiedBy { get; init; }

    public IReadOnlyList<LinkResult> Links { get; init; } = [];
    public IReadOnlyList<TemplateSummaryResult> Templates { get; init; } = [];
}
