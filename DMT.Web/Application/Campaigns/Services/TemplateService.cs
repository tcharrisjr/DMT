using DMT.Web.Application.Campaigns.Commands;
using DMT.Web.Application.Campaigns.Results;
using DMT.Web.Application.Common.Results;
using DMT.Web.Domain.Campaigns;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;
using OneOf;

namespace DMT.Web.Application.Campaigns.Services;

public sealed class TemplateService(IDbContextFactory<AppDbContext> dbContextFactory, ILogger<TemplateService> logger)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;
    private readonly ILogger<TemplateService> _logger = logger;

    public async Task<OneOf<TemplateDetailsResult, NotFound>> GetTemplateDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var template = await db.Templates
            .ProjectToType<TemplateDetailsResult>()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (template is null)
            return new NotFound("Template not found.");

        return template;
    }

    public async Task<OneOf<Guid, Error>> AddTemplateAsync(AddTemplateCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Templates)
            .FirstOrDefaultAsync(c => c.Id == command.CampaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {CampaignId} not found during template creation", command.CampaignId);
            return new Error("Campaign not found.");
        }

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

    public async Task<OneOf<Success, Error>> UpdateTemplateAsync(UpdateTemplateCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var template = await db.Templates
            .Include(t => t.Recipients)
            .FirstOrDefaultAsync(t => t.Id == command.Id, cancellationToken);

        if (template is null)
        {
            _logger.LogWarning("Template {TemplateId} not found during update", command.Id);
            return new Error("Template not found.");
        }

        var recipients = await db.Accounts
            .Where(a => command.RecipientIds.Contains(a.Id))
            .ToListAsync(cancellationToken);

        var toRemove = template.Recipients
            .Where(r => !command.RecipientIds.Contains(r.Id))
            .ToList();

        template.RemoveRecipients(toRemove);

        var toAdd = recipients
            .Where(r => template.Recipients.All(existing => existing.Id != r.Id))
            .ToList();

        template.AddRecipients(toAdd);
        command.Adapt(template);

        try
        {
            await db.SaveChangesAsync(cancellationToken);
            return new Success();
        }
        catch (DbUpdateException ex)
        {
            _logger.LogError(ex, "Failed to update template {TemplateId}", command.Id);
            return new Error();
        }
    }

    public async Task<OneOf<Success, Error>> RemoveTemplateAsync(Guid campaignId, Guid templateId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Templates)
            .FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken);

        if (campaign is null)
        {
            _logger.LogWarning("Campaign {CampaignId} not found during template deletion", campaignId);
            return new Error("Campaign not found.");
        }

        var template = campaign.Templates.FirstOrDefault(t => t.Id == templateId);

        if (template is null)
        {
            _logger.LogWarning("Template {TemplateId} not found during removal", templateId);
            return new Error("Template not found.");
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
