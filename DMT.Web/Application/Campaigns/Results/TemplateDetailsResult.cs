using DMT.Web.Application.Accounts.Results;

namespace DMT.Web.Application.Campaigns.Results;

public sealed class TemplateDetailsResult
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public required Guid CampaignId { get; init; }

    public required DateTime CreatedOn { get; init; }
    public required AccountProfileResult CreatedBy { get; init; }

    public required DateTime ModifiedOn { get; init; }
    public required AccountProfileResult ModifiedBy { get; init; }

    public IReadOnlyList<AccountProfileResult> Recipients { get; init; } = [];
}
