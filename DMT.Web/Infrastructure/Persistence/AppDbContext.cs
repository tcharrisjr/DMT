using DMT.Web.Domain.Accounts;
using DMT.Web.Domain.Campaigns;
using DMT.Web.Domain.Roles;
using DMT.Web.Domain.Telemetry;
using Microsoft.EntityFrameworkCore;

namespace DMT.Web.Infrastructure.Persistence;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    // Accounts
    public DbSet<Account> Accounts => Set<Account>();

    // Campaigns
    public DbSet<Campaign> Campaigns => Set<Campaign>();
    public DbSet<Link> Links => Set<Link>();
    public DbSet<Template> Templates => Set<Template>();

    // Permissions
    public DbSet<Role> Roles => Set<Role>();

    // Telemetry
    public DbSet<Click> Clicks => Set<Click>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);
        builder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
