using DMT.Web.Domain.Campaigns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMT.Web.Infrastructure.Persistence.Configurations.Campaigns;

public sealed class LinkEntityTypeConfiguration : IEntityTypeConfiguration<Link>
{
    public void Configure(EntityTypeBuilder<Link> builder)
    {
        // Properties
        builder.Property<int>("RowId")
            .UseIdentityColumn();

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Url)
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(x => x.TrackingUrl)
            .HasMaxLength(2048)
            .IsRequired();

        builder.Property(x => x.CampaignId)
            .IsRequired();

        // Keys
        builder.HasKey("RowId");

        builder.HasAlternateKey(x => x.Id);

        // Indexes
        builder.HasIndex(x => x.CampaignId);

        builder.HasIndex(x => new { x.CampaignId, x.Name })
            .IsUnique();

        builder.HasIndex(x => new { x.CampaignId, x.Url })
            .IsUnique();

        // Relationships
        builder.HasOne<Campaign>()
            .WithMany(x => x.Links)
            .HasForeignKey(x => x.CampaignId)
            .HasPrincipalKey(x => x.Id)
            .IsRequired();
    }
}
