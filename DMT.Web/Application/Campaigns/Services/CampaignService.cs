using DMT.Web.Application.Campaigns.Commands;
using DMT.Web.Application.Campaigns.Results;
using DMT.Web.Application.Common.Results;
using DMT.Web.Domain.Campaigns;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OneOf;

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
            _logger.LogWarning("Campaign {CampaignId} not found", id);
            return new NotFound("Campaign not found.");
        }

        return campaign;
    }

    public async Task<OneOf<Guid, Error>> CreateCampaignAsync(CreateCampaignCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        if (await db.Campaigns.AnyAsync(p => p.Name == command.Name, cancellationToken))
            return new Error($"Campaign with name '{command.Name}' already exists.");

        var campaign = command.Adapt<Campaign>();
        db.Campaigns.Add(campaign);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return campaign.Id;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to create campaign {CampaignName}", command.Name);
            return new Error("An error occurred while creating the campaign.");
        }
    }

    public async Task<OneOf<Success, Error>> UpdateCampaignAsync(UpdateCampaignCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        if (await db.Campaigns.AnyAsync(p => p.Name == command.Name && p.Id != command.Id, cancellationToken))
            return new Error($"A campaign named {command.Name} already exists.");

        var campaign = await db.Campaigns.FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {CampaignId} not found during update", command.Id);
            return new Error("Campaign not found.");
        }

        command.Adapt(campaign);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to update campaign {CampaignId}", command.Id);
            return new Error();
        }

        // TODO: refactor background task
        //_backgroundJobClient.Enqueue<CampaignJobs>(job => job.ExecuteCampaignAsync(id));
    }

    public async Task<OneOf<Success, Error>> DeleteCampaignAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {CampaignId} not found during deletion", id);
            return new Error("Campaign not found.");
        }

        db.Campaigns.Remove(campaign);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to delete campaign {CampaignId}", id);
            return new Error("An error occurred while deleting the campaign.");
        }
    }
}
