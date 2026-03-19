namespace DMT.Web.Application.Campaigns.Results;

public sealed record TemplateSummaryResult
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public DateTime CreatedOn { get; init; } = DateTime.UtcNow;
    public DateTime ModifiedOn { get; set; } = DateTime.UtcNow;
}
