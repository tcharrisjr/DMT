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

        builder.Property<Guid>("CampaignId")
            .IsRequired();

        // Keys
        builder.HasKey("RowId");

        builder.HasAlternateKey(x => x.Id);

        // Indexes
        builder.HasIndex("CampaignId");

        // Relationships
        builder.HasOne<Campaign>()
            .WithMany(x => x.Links)
            .HasForeignKey("CampaignId")
            .HasPrincipalKey(x => x.Id)
            .IsRequired();
    }
}
