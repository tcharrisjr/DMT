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

public sealed class CampaignService(IDbContextFactory<AppDbContext> dbContextFactory, ICampaignDispatcher campaignDispatcher, ILogger<CampaignService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly ICampaignDispatcher _campaignDispatcher = campaignDispatcher;
    private readonly ILogger<CampaignService> _logger = logger;

    public async Task<IReadOnlyList<CampaignSummaryResult>> GetCampaignsAsync(CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Campaigns
            .OrderBy(p => p.Name)
            .ProjectToType<CampaignSummaryResult>()
            .ToListAsync(cancellationToken);
    }

    public async Task<OneOf<CampaignDetailsResult, NotFound>> GetCampaignAsync(Guid id, CancellationToken cancellationToken = default)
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

        var campaign = await db.Campaigns
            .Include(c => c.Templates)
            .FirstOrDefaultAsync(p => p.Id == command.Id, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {Id} not found during update", command.Id);
            return new NotFound();
        }

        if (await db.Campaigns.AnyAsync(p => p.Id != command.Id && p.Name == command.Name, cancellationToken))
            return new Conflict();

        if (command.Type != CampaignTypes.Email && campaign.Templates.Count != 0)
        {
            campaign.RemoveAllTemplates();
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

    public async Task<OneOf<Guid, Error>> CopyCampaignAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Links)
            .Include(c => c.Templates)
                .ThenInclude(t => t.Recipients)
            .AsSplitQuery()
            .AsNoTracking()
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (campaign is null)
        {
            _logger.LogError("Campaign {Id} not found during copy", id);
            return new Error();
        }

        var newCampaign = new Campaign
        {
            Name = $"{campaign.Name} - Copy",
            Description = campaign.Description,
            Audience = campaign.Audience,
            Type = campaign.Type
        };

        foreach (var link in campaign.Links)
        {
            newCampaign.AddLink(new Link
            {
                Name = link.Name,
                Url = link.Url,
                TrackingUrl = link.TrackingUrl,
                CampaignId = newCampaign.Id,
            });
        }

        foreach (var template in campaign.Templates)
        {
            var newTemplate = new Template
            {
                Name = template.Name,
                Description = template.Description,
                Subject = template.Subject,
                Body = template.Body,
                CampaignId = newCampaign.Id
            };

            newTemplate.AddRecipients(template.Recipients);
            newCampaign.AddTemplate(newTemplate);
        }

        db.Campaigns.Add(newCampaign);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return newCampaign.Id;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to copy campaign {Id}", id);
            return new Error();
        }
    }

    public async Task<OneOf<Success, ValidationError, Error>> ExecuteCampaignAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Templates)
            .FirstOrDefaultAsync(p => p.Id == id, cancellationToken);

        if (campaign is null)
        {
            _logger.LogError("Campaign {Id} not found during execution", id);
            return new Error();
        }

        if (campaign.Type == CampaignTypes.Email && campaign.Templates.Count == 0)
        {
            _logger.LogWarning("Email campaign {Id} has no template and cannot be executed", id);
            return new ValidationError("Email campaign has no template and cannot be executed.");
        }

        campaign.Activate();

        try
        {
            await db.SaveChangesAsync(cancellationToken);

            if (campaign.Templates.Count > 0)
            {
                _campaignDispatcher.Dispatch(id);
            }

            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to execute campaign {Id}", id);
            return new Error();
        }
    }
}
