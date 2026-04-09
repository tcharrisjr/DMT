using DMT.Web.Application.Campaigns.Commands;
using DMT.Web.Application.Common.Results;
using DMT.Web.Domain.Campaigns;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OneOf;
using OneOf.Types;

namespace DMT.Web.Application.Campaigns.Services;

public sealed class LinkService(IDbContextFactory<AppDbContext> dbContextFactory, IConfiguration configuration, ILogger<LinkService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly ILogger<LinkService> _logger = logger;

    private readonly string _url = configuration["App:Url"]
        ?? throw new InvalidOperationException("Application URL is not configured");

    public async Task<OneOf<string, NotFound>> GetLinkUrlAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var link = await db.Links.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (link is null)
        {
            _logger.LogWarning("Link {LinkId} not found", id);
            return new NotFound();
        }

        return link.Url;
    }

    public async Task<OneOf<Success, Conflict, Error>> CreateLinkAsync(CreateLinkCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Links)
            .FirstOrDefaultAsync(c => c.Id == command.CampaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogError("Campaign {CampaignId} not found during link creation", command.CampaignId);
            return new Error();
        }

        if (campaign.Links.Any(l => l.Name == command.Name || l.Url == command.Url))
            return new Conflict();

        var link = command.Adapt<Link>();
        link.TrackingUrl = $"{_url}/redirect?campaignId={campaign.Id}&linkId={link.Id}";
        campaign.AddLink(link);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to add link to campaign {CampaignId}", command.CampaignId);
            return new Error();
        }
    }

    public async Task<OneOf<Success, NotFound, Conflict, Error>> UpdateLinkAsync(UpdateLinkCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Links)
            .FirstOrDefaultAsync(c => c.Id == command.CampaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogError("Campaign {CampaignId} not found during link update", command.CampaignId);
            return new Error();
        }

        if (campaign.Links.All(l => l.Id != command.Id))
        {
            _logger.LogWarning("Link {Id} not found during update", command.Id);
            return new NotFound();
        }

        if (campaign.Links.Any(l => l.Id != command.Id && (l.Name == command.Name || l.Url == command.Url)))
            return new Conflict();

        string trackingUrl = $"{_url}/redirect?campaignId={campaign.Id}&linkId={command.Id}";
        campaign.UpdateLink(command.Id, command.Name, command.Url, trackingUrl);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to update link {Id}", command.Id);
            return new Error();
        }
    }

    public async Task<OneOf<Success, NotFound, Error>> DeleteLinkAsync(Guid campaignId, Guid linkId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Links)
            .FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogError("Campaign {CampaignId} not found during link deletion", campaignId);
            return new Error();
        }

        var link = campaign.Links.FirstOrDefault(l => l.Id == linkId);

        if (link is null)
        {
            _logger.LogWarning("Link {LinkId} not found during deletion", linkId);
            return new NotFound();
        }

        campaign.RemoveLink(link);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to remove link {LinkId} from campaign {CampaignId}", linkId, campaignId);
            return new Error();
        }
    }
}
