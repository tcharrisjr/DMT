namespace DMT.Web.Application.Campaigns.Commands;

public sealed record AddRecipientsCommand(Guid TemplateId, IEnumerable<Guid> AccountIds)
{
    public AddRecipientsCommand(Guid templateId, Guid accountId)
        : this(templateId, [accountId]) { }
}
