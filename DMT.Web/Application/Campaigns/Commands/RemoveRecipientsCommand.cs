namespace DMT.Web.Application.Campaigns.Commands;

public sealed record RemoveRecipientsCommand(Guid TemplateId, IEnumerable<Guid> AccountIds)
{
    public RemoveRecipientsCommand(Guid templateId, Guid accountId)
        : this(templateId, [accountId]) { }
}
