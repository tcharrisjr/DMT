using DMT.Web.Domain.Accounts;
using DMT.Web.Domain.Common.Abstractions;

namespace DMT.Web.Domain.Campaigns;

public sealed class Campaign : IAudited
{
    private readonly List<Link> _links = [];
    private readonly List<Template> _templates = [];

    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public required string Description { get; set; }
    public required string Audience { get; set; }
    public required string Type { get; set; }
    public bool IsActive { get; private set; }

    public DateTime CreatedOn { get; set; } = DateTime.UtcNow;
    public Guid CreatedById { get; set; }
    public Account CreatedBy { get; private set; } = default!;

    public DateTime ModifiedOn { get; set; } = DateTime.UtcNow;
    public Guid ModifiedById { get; set; }
    public Account ModifiedBy { get; private set; } = default!;

    public IReadOnlyCollection<Link> Links => _links.AsReadOnly();
    public IReadOnlyCollection<Template> Templates => _templates.AsReadOnly();

    public void Activate()
    {
        IsActive = true;
        ModifiedOn = DateTime.UtcNow;
    }

    public void Deactivate()
    {
        IsActive = false;
        ModifiedOn = DateTime.UtcNow;
    }

    public void AddLink(Link link)
    {
        if (_links.Any(l => l.Name == link.Name || l.Url == link.Url))
            return;

        _links.Add(link);
        ModifiedOn = DateTime.UtcNow;
    }

    public void UpdateLink(Guid Id, string name, string url, string trackingUrl)
    {
        var link = _links.FirstOrDefault(l => l.Id == Id);

        if (link is null)
            return;

        link.Name = name;
        link.Url = url;
        link.TrackingUrl = trackingUrl;
        ModifiedOn = DateTime.UtcNow;
    }

    public void RemoveLink(Link link)
    {
        if (_links.Remove(link))
        {
            ModifiedOn = DateTime.UtcNow;
        }
    }

    public void AddTemplate(Template template)
    {
        if (_templates.Any(t => t.Name == template.Name))
            return;

        _templates.Add(template);
        ModifiedOn = DateTime.UtcNow;
    }

    public void UpdateTemplate(Guid Id, string name, string description, string subject, string body)
    {
        var template = _templates.FirstOrDefault(t => t.Id == Id);

        if (template is null)
            return;

        template.Name = name;
        template.Description = description;
        template.Subject = subject;
        template.Body = body;
        ModifiedOn = DateTime.UtcNow;
    }

    public void RemoveTemplate(Template template)
    {
        if (_templates.Remove(template))
        {
            ModifiedOn = DateTime.UtcNow;
        }
    }

    public void RemoveAllTemplates()
    {
        if (_templates.Count > 0)
        {
            _templates.Clear();
            ModifiedOn = DateTime.UtcNow;
        }
    }
}
