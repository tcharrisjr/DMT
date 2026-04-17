namespace DMT.Web.Application.Campaigns.Commands;

public sealed class UpdateTemplateCommand
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required string Description { get; init; }
    public required string Subject { get; init; }
    public required string Body { get; init; }
    public required Guid CampaignId { get; init; }
    public IReadOnlyList<RecipientCommand> Recipients { get; init; } = [];
}
