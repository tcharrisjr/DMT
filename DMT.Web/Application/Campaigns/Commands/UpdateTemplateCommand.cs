namespace DMT.Web.Application.Campaigns.Commands;

public sealed record UpdateTemplateCommand
{
    public Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public List<Guid> RecipientIds { get; init; } = [];
}
