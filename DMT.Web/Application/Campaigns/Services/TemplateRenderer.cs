using DMT.Web.Domain.Campaigns;

namespace DMT.Web.Application.Campaigns.Services;

public sealed class TemplateRenderer(IConfiguration configuration)
{
    private readonly string _url = configuration["App:Url"]
        ?? throw new InvalidOperationException("Application URL is not configured.");

    public string RenderPreviewHtml(Template template, IEnumerable<Link> links)
    {
        var html = ReplaceLinkTokens(template.Body, links, template.Id);
        return ReplaceNameToken(html, "Firstname Lastname");
    }

    public string ReplaceLinkTokens(string html, IEnumerable<Link> links, Guid templateId)
    {
        foreach (var link in links)
        {
            var token = "{{{" + link.Id + "}}}";
            var anchor = $"<a href='{_url}?guid={link.Id}&template={templateId}'>{link.Name}</a>";

            html = html.Replace(token, anchor);
        }

        return html;
    }

    public static string ReplaceNameToken(string html, string name)
    {
        const string token = "{{{Name}}}";
        return html.Replace(token, name);
    }
}
