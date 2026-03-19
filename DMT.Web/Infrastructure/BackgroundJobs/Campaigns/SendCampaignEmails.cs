using DMT.Web.Infrastructure.Persistence;
using DMT.Web.Application.Campaigns.Services;
using DMT.Web.Application.Common.Email;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Infrastructure.BackgroundJobs.Campaigns;

public sealed class SendCampaignEmails(IDbContextFactory<AppDbContext> dbContextFactory, IEmailSender emailSender, TemplateRenderer templateRenderer)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly IEmailSender _emailSender = emailSender;
    private readonly TemplateRenderer _templateRenderer = templateRenderer;
    private const int MaxConcurrentEmails = 3;

    public async Task ExecuteAsync(Guid campaignId)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync();

        var campaign = await db.Campaigns
            .Include(c => c.Links)
            .Include(c => c.Templates)
                .ThenInclude(t => t.Recipients)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == campaignId)
            ?? throw new KeyNotFoundException($"Campaign '{campaignId}' not found.");

        using var throttle = new SemaphoreSlim(MaxConcurrentEmails);

        var sendTasks = campaign.Templates.SelectMany(template =>
        {
            var templateHtml = _templateRenderer.ReplaceLinkTokens(template.Body, campaign.Links, template.Id);

            return template.Recipients.Select(recipient =>
            {
                var body = TemplateRenderer.ReplaceNameToken(templateHtml, recipient.FullName);
                return SendWithThrottleAsync(recipient.EmailAddress, template.Subject, body, throttle);
            });
        });

        await Task.WhenAll(sendTasks);
    }

    private async Task SendWithThrottleAsync(string to, string subject, string body, SemaphoreSlim throttle)
    {
        await throttle.WaitAsync();

        try
        {
            await _emailSender.SendAsync(to, subject, body);
        }
        finally
        {
            throttle.Release();
        }
    }
}
