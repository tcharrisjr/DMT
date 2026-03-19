namespace DMT.Web.Application.Campaigns.Commands;

public sealed record AddTemplateCommand
{
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public Guid CampaignId { get; init; }
    public List<Guid> RecipientIds { get; init; } = [];
}
