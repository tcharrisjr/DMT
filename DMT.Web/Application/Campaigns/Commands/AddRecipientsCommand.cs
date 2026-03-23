namespace DMT.Web.Application.Campaigns.Commands;

public sealed class AddRecipientsCommand(Guid templateId, IEnumerable<Guid> accountIds)
{
    public Guid TemplateId { get; } = templateId;
    public IEnumerable<Guid> AccountIds { get; } = accountIds;

    public AddRecipientsCommand(Guid templateId, Guid accountId)
        : this(templateId, [accountId]) { }
}
