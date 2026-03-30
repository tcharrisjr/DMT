using DMT.Web.Application.Campaigns.Commands;
using DMT.Web.Application.Common.Results;
using DMT.Web.Domain.Campaigns;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OneOf;

namespace DMT.Web.Application.Campaigns.Services;

public sealed class LinkService(IDbContextFactory<AppDbContext> dbContextFactory, IConfiguration configuration, ILogger<LinkService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly ILogger<LinkService> _logger = logger;

    private readonly string _url = configuration["App:Url"]
        ?? throw new InvalidOperationException("Application URL is not configured.");

    public async Task<OneOf<string, NotFound>> GetLinkUrlAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var link = await db.Links.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        if (link is null)
            return new NotFound("Link not found.");

        return link.Url;
    }

    public async Task<OneOf<Success, Error>> AddLinkAsync(AddLinkCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Links)
            .FirstOrDefaultAsync(c => c.Id == command.CampaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {CampaignId} not found during link addition", command.CampaignId);
            return new Error("Campaign not found.");
        }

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

    public async Task<OneOf<Success, Error>> UpdateLinkAsync(UpdateLinkCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var link = await db.Links.FirstOrDefaultAsync(l => l.Id == command.Id, cancellationToken);

        if (link is null)
        {
            _logger.LogWarning("Link {LinkId} not found during update", command.Id);
            return new Error("Link not found.");
        }

        command.Adapt(link);
        link.TrackingUrl = $"{_url}/redirect?campaignId={link.CampaignId}&linkId={link.Id}";

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to update link with ID '{LinkId}'", command.Id);
            return new Error();
        }
    }

    public async Task<OneOf<Success, Error>> RemoveLinkAsync(Guid campaignId, Guid linkId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Links)
            .FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {CampaignId} not found during link deletion", campaignId);
            return new Error("Campaign not found.");
        }

        var link = campaign.Links.FirstOrDefault(l => l.Id == linkId);

        if (link is null)
        {
            _logger.LogWarning("Link {LinkId} not found during deletion", linkId);
            return new Error("Link not found.");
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
