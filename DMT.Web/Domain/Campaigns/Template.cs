using DMT.Web.Domain.Accounts;
using DMT.Web.Domain.Common.Abstractions;

namespace DMT.Web.Domain.Campaigns;

public sealed class Template : IAudited
{
    private readonly List<Account> _recipients = [];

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

    public IReadOnlyCollection<Account> Recipients => _recipients.AsReadOnly();

    public void AddRecipients(IEnumerable<Account> accounts)
    {
        bool added = false;

        foreach (var account in accounts)
        {
            if (!_recipients.Contains(account))
            {
                _recipients.Add(account);
                added = true;
            }
        }

        if (added)
        {
            ModifiedOn = DateTime.UtcNow;
        }
    }

    public void RemoveRecipients(IEnumerable<Account> accounts)
    {
        bool removed = false;

        foreach (var account in accounts)
        {
            if (_recipients.Remove(account))
            {
                ModifiedOn = DateTime.UtcNow;
                removed = true;
            }
        }

        if (removed)
        {
            ModifiedOn = DateTime.UtcNow;
        }
    }
}
