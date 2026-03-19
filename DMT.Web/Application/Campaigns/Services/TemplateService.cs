using DMT.Web.Application.Campaigns.Commands;
using DMT.Web.Application.Campaigns.Results;
using DMT.Web.Domain.Campaigns;
using DMT.Web.Infrastructure.Persistence;
using Mapster;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Application.Campaigns.Services;

public sealed class TemplateService(IDbContextFactory<AppDbContext> dbContextFactory)
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory = dbContextFactory;

    public async Task<TemplateDetailsResult> GetTemplateDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        return await db.Templates
            .ProjectToType<TemplateDetailsResult>()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken)
             ?? throw new KeyNotFoundException($"Template '{id}' not found.");
    }

    public async Task<Guid> AddTemplateAsync(AddTemplateCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Templates)
            .FirstOrDefaultAsync(c => c.Id == command.CampaignId, cancellationToken)
            ?? throw new KeyNotFoundException($"Campaign '{command.CampaignId}' not found.");

        var recipients = await db.Accounts
            .Where(a => command.RecipientIds.Contains(a.Id))
            .ToListAsync(cancellationToken);

        var template = command.Adapt<Template>();
        template.AddRecipients(recipients);
        campaign.AddTemplate(template);
        await db.SaveChangesAsync(cancellationToken);

        return template.Id;
    }

    public async Task UpdateTemplateAsync(UpdateTemplateCommand command, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var template = await db.Templates
            .Include(t => t.Recipients)
            .FirstOrDefaultAsync(t => t.Id == command.Id, cancellationToken)
            ?? throw new KeyNotFoundException($"Template '{command.Id}' not found.");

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
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task RemoveTemplateAsync(Guid campaignId, Guid templateId, CancellationToken cancellationToken = default)
    {
        await using var db = await _dbContextFactory.CreateDbContextAsync(cancellationToken);

        var campaign = await db.Campaigns
            .Include(c => c.Templates)
            .FirstOrDefaultAsync(c => c.Id == campaignId, cancellationToken)
            ?? throw new KeyNotFoundException($"Campaign '{campaignId}' not found.");

        var template = campaign.Templates.FirstOrDefault(t => t.Id == templateId)
            ?? throw new KeyNotFoundException($"Template '{templateId}' not found.");

        campaign.RemoveTemplate(template);
        await db.SaveChangesAsync(cancellationToken);
    }
}
