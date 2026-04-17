using DMT.Web.Domain.Accounts;
using DMT.Web.Domain.Common.Abstractions;

namespace DMT.Web.Domain.Campaigns;

public sealed class Template : IAudited
{
    private readonly List<Recipient> _recipients = [];

    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Subject { get; set; }
    public required string Body { get; set; }
    public required Guid CampaignId { get; set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public Guid CreatedById { get; set; }
    public Account CreatedBy { get; private set; } = default!;

    public DateTime ModifiedOn { get; set; } = DateTime.UtcNow;
    public Guid ModifiedById { get; set; }
    public Account ModifiedBy { get; private set; } = default!;

    public IReadOnlyCollection<Recipient> Recipients => _recipients.AsReadOnly();

    public void AddRecipients(IEnumerable<Recipient> recipients)
    {
        bool added = false;

        foreach (var recipient in recipients)
        {
            if (!_recipients.Contains(recipient))
            {
                _recipients.Add(recipient);
                added = true;
            }
        }

        if (added)
        {
            ModifiedOn = DateTime.UtcNow;
        }
    }

    public void RemoveRecipients(IEnumerable<Recipient> recipients)
    {
        bool removed = false;

        foreach (var recipient in recipients)
        {
            if (_recipients.Remove(recipient))
            {
                removed = true;
            }
        }

        if (removed)
        {
            ModifiedOn = DateTime.UtcNow;
        }
    }
}
