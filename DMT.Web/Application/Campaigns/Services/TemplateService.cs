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

public sealed class TemplateService(IDbContextFactory<AppDbContext> dbContextFactory, ILogger<TemplateService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly ILogger<TemplateService> _logger = logger;

    public async Task<OneOf<TemplateDetailsResult, NotFound>> GetTemplateAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var template = await db.Templates
            .ProjectToType<TemplateDetailsResult>()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (template is null)
        {
            _logger.LogWarning("Template {Id} not found", id);
            return new NotFound();
        }

        return template;
    }

    public async Task<OneOf<Guid, Conflict, Error>> CreateTemplateAsync(CreateTemplateCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Templates)
            .FirstOrDefaultAsync(c => c.Id == command.CampaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogError("Campaign {CampaignId} not found during template creation", command.CampaignId);
            return new Error();
        }

        if (campaign.Templates.Any(t => t.Name == command.Name))
            return new Conflict();

        var recipients = await db.Accounts
            .Where(a => command.RecipientIds.Contains(a.Id))
            .ToListAsync(cancellationToken);

        var template = command.Adapt<Template>();
        template.AddRecipients(recipients);
        campaign.AddTemplate(template);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return template.Id;
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to add template {TemplateId} to campaign {CampaignId}", template.Id, command.CampaignId);
            return new Error();
        }
    }

    public async Task<OneOf<Success, NotFound, Conflict, Error>> UpdateTemplateAsync(UpdateTemplateCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Templates)
                .ThenInclude(t => t.Recipients)
            .AsSplitQuery()
            .FirstOrDefaultAsync(c => c.Id == command.CampaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogError("Campaign {CampaignId} not found during template update", command.CampaignId);
            return new Error();
        }

        var template = campaign.Templates.FirstOrDefault(t => t.Id == command.Id);

        if (template is null)
        {
            _logger.LogWarning("Template {Id} not found during update", command.Id);
            return new NotFound();
        }

        if (campaign.Templates.Any(t => t.Id != command.Id && t.Name == command.Name))
            return new Conflict();

        var recipientsToRemove = template.Recipients
            .Where(r => !command.RecipientIds.Contains(r.Id))
            .ToList();

        template.RemoveRecipients(recipientsToRemove);

        var recipients = await db.Accounts
            .Where(a => command.RecipientIds.Contains(a.Id))
            .ToListAsync(cancellationToken);

        template.AddRecipients(recipients);
        campaign.UpdateTemplate(command.Id, command.Name, command.Description, command.Subject, command.Body);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to update template {Id}", command.Id);
            return new Error();
        }
    }

    public async Task<OneOf<Success, NotFound, Error>> DeleteTemplateAsync(Guid campaignId, Guid templateId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Templates)
            .FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogError("Campaign {CampaignId} not found during template deletion", campaignId);
            return new Error();
        }

        var template = campaign.Templates.FirstOrDefault(t => t.Id == templateId);

        if (template is null)
        {
            _logger.LogWarning("Template {TemplateId} not found during removal", templateId);
            return new NotFound();
        }

        campaign.RemoveTemplate(template);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to remove template {TemplateId} from campaign {CampaignId}", templateId, campaignId);
            return new Error();
        }
    }
}
