namespace DMT.Web.Application.Campaigns.Results;

public sealed class TemplateSummaryResult
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public required DateTime CreatedOn { get; init; }
    public required DateTime ModifiedOn { get; set; }
}
