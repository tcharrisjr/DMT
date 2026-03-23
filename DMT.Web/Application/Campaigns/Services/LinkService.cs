using DMT.Web.Application.Campaigns.Commands;
using DMT.Web.Domain.Campaigns;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Application.Campaigns.Services;

public sealed class LinkService(IDbContextFactory<AppDbContext> dbContextFactory, IConfiguration configuration)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;

    private readonly string _url = configuration["App:Url"]
        ?? throw new InvalidOperationException("Application URL is not configured.");

    public async Task<string?> GetLinkUrlAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var link = await db.Links.FirstOrDefaultAsync(l => l.Id == id, cancellationToken);

        return link?.Url;
    }

    public async Task AddLinkAsync(AddLinkCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Links)
            .FirstOrDefaultAsync(c => c.Id == command.CampaignId, cancellationToken)
            ?? throw new KeyNotFoundException($"Campaign '{command.CampaignId}' not found.");

        var link = command.Adapt<Link>();
        link.TrackingUrl = $"{_url}/redirect?campaignId={campaign.Id}&linkId={link.Id}";

        campaign.AddLink(link);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateLinkAsync(UpdateLinkCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var link = await db.Links.FirstOrDefaultAsync(l => l.Id == command.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Link '{command.Id}' not found.");

        command.Adapt(link);
        link.TrackingUrl = $"{_url}/redirect?campaignId={link.CampaignId}&linkId={link.Id}";

        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveLinkAsync(Guid campaignId, Guid linkId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Links)
            .FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken)
            ?? throw new KeyNotFoundException($"Campaign '{campaignId}' not found.");

        var link = campaign.Links.FirstOrDefault(l => l.Id == linkId)
            ?? throw new KeyNotFoundException($"Link '{linkId}' not found.");

        campaign.RemoveLink(link);
        await db.SaveChangesAsync(cancellationToken);
    }
}
