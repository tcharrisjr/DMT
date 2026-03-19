namespace DMT.Web.Application.Campaigns.Results;

public sealed record LinkResult
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Url { get; init; }
}
