using DMT.Web.Application.Campaigns.Commands;
using DMT.Web.Application.Campaigns.Results;
using DMT.Web.Application.Common.Results;
using DMT.Web.Domain.Campaigns;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OneOf;
using OneOf.Types;

namespace DMT.Web.Application.Campaigns.Services;

public sealed class CampaignService(IDbContextFactory<AppDbContext> dbContextFactory, ILogger<CampaignService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly ILogger<CampaignService> _logger = logger;

    public async Task<IReadOnlyList<CampaignSummaryResult>> GetCampaignsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Campaigns
            .OrderBy(p => p.Name)
            .ProjectToType<CampaignSummaryResult>()
            .ToListAsync(cancellationToken);
    }

    public async Task<OneOf<CampaignDetailsResult, NotFound>> GetCampaignDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .AsSplitQuery()
            .ProjectToType<CampaignDetailsResult>()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {Id} not found", id);
            return new NotFound();
        }

        return campaign;
    }

    public async Task<OneOf<Guid, Conflict, Error>> CreateCampaignAsync(CreateCampaignCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        if (await db.Campaigns.AnyAsync(p => p.Name == command.Name, cancellationToken))
            return new Conflict();

        var campaign = command.Adapt<Campaign>();
        db.Campaigns.Add(campaign);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return campaign.Id;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to create campaign {Name}", command.Name);
            return new Error();
        }
    }

    public async Task<OneOf<Success, NotFound, Conflict, Error>> UpdateCampaignAsync(UpdateCampaignCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        if (await db.Campaigns.AnyAsync(p => p.Name == command.Name && p.Id != command.Id, cancellationToken))
            return new Conflict();

        var campaign = await db.Campaigns.FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {Id} not found during update", command.Id);
            return new NotFound();
        }

        command.Adapt(campaign);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to update campaign {Id}", command.Id);
            return new Error();
        }

        // TODO: refactor background task
        //_backgroundJobClient.Enqueue<CampaignJobs>(job => job.ExecuteCampaignAsync(id));
    }

    public async Task<OneOf<Success, NotFound, Error>> DeleteCampaignAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        var campaign = await db.Campaigns.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {Id} not found during deletion", id);
            return new NotFound();
        }

        db.Campaigns.Remove(campaign);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to delete campaign {Id}", id);
            return new Error();
        }
    }
}
