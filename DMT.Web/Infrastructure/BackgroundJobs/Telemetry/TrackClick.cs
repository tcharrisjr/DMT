using DMT.Web.Domain.Telemetry;
using DMT.Web.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Infrastructure.BackgroundJobs.Telemetry;

public sealed class TrackClick(IDbContextFactory<AppDbContext> dbContextFactory, ILogger<TrackClick> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly ILogger<TrackClick> _logger = logger;

    public async Task ExecuteAsync(Guid accountId, Guid campaignId, Guid linkId, DateTime timestamp, Guid? templateId = null)
    {
        var click = new Click
        {
            AccountId = accountId,
            CampaignId = campaignId,
            LinkId = linkId,
            TemplateId = templateId,
            Timestamp = timestamp,
        };

        await using var db = await _dbContextFactory.CreateDbContextAsync();
        db.Clicks.Add(click);

        try
        {
            await db.SaveChangesAsync();
        }
        catch (Exception ex)
        {
            if (templateId is null)
            {
                _logger.LogError(ex, "Error tracking click for account {AccountId}, link {LinkId}", accountId, linkId);
            }
            else
            {
                _logger.LogError(ex, "Error tracking click for account {AccountId}, link {LinkId}, template {TemplateId}", accountId, linkId, templateId);
            }
        }
    }
}
