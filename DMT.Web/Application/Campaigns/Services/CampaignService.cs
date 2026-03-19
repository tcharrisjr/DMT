using DMT.Web.Application.Campaigns.Commands;
using DMT.Web.Application.Campaigns.Results;
using DMT.Web.Domain.Campaigns;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Application.Campaigns.Services;

public sealed class CampaignService(IDbContextFactory<AppDbContext> dbContextFactory)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;

    public async Task<IReadOnlyList<CampaignSummaryResult>> GetCampaignsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Campaigns
            .OrderBy(p => p.Name)
            .ProjectToType<CampaignSummaryResult>()
            .ToListAsync(cancellationToken);
    }

    public async Task<CampaignDetailsResult> GetCampaignDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Campaigns
            .AsSplitQuery()
            .ProjectToType<CampaignDetailsResult>()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException($"Campaign '{id}' not found.");
    }

    public async Task<Guid> CreateCampaignAsync(CreateCampaignCommand command, CancellationToken cancellationToken = default)
    {
        var campaign = command.Adapt<Campaign>();
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);
        db.Campaigns.Add(campaign);
        await db.SaveChangesAsync(cancellationToken);

        return campaign.Id;
    }

    public async Task UpdateCampaignAsync(UpdateCampaignCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns.FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Campaign '{command.Id}' not found.");

        command.Adapt(campaign);
        await db.SaveChangesAsync(cancellationToken);

        // TODO: refactor background task
        //_backgroundJobClient.Enqueue<CampaignJobs>(job => job.ExecuteCampaignAsync(id));
    }

    public async Task DeleteCampaignAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns.FirstOrDefaultAsync(p => p.Id == id, cancellationToken)
            ?? throw new KeyNotFoundException($"Campaign '{id}' not found.");

        db.Campaigns.Remove(campaign);
        await db.SaveChangesAsync(cancellationToken);
    }
}
