namespace DMT.Web.Application.Campaigns.Commands;

public sealed record UpdateLinkCommand
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Url { get; init; }
}
