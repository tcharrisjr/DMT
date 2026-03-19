using DMT.Web.Application.Accounts.Results;

namespace DMT.Web.Application.Campaigns.Results;

public sealed record TemplateDetailsResult
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }

    public DateTime CreatedOn { get; init; } = DateTime.UtcNow;
    public required AccountProfileResult CreatedBy { get; init; }

    public DateTime ModifiedOn { get; set; } = DateTime.UtcNow;
    public required AccountProfileResult ModifiedBy { get; init; }

    public IReadOnlyList<AccountProfileResult> Recipients { get; init; } = [];
}
