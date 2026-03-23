using DMT.Web.Domain.Telemetry;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMT.Web.Infrastructure.Persistence.Configurations.Telemetry;

public sealed class ClickEntityTypeConfiguration : IEntityTypeConfiguration<Click>
{
    public void Configure(EntityTypeBuilder<Click> builder)
    {
        // Properties
        builder.Property<int>("RowId")
            .UseIdentityColumn();

        builder.Property(x => x.AccountId)
            .IsRequired();

        builder.Property(x => x.CampaignId)
            .IsRequired();

        builder.Property(x => x.LinkId)
            .IsRequired();

        builder.Property(x => x.TemplateId);

        builder.Property(x => x.Timestamp)
            .IsRequired();

        // Keys
        builder.HasKey("RowId");

        // Indexes
        builder.HasIndex(x => x.AccountId);

        builder.HasIndex(x => x.CampaignId);

        builder.HasIndex(x => x.LinkId);

        builder.HasIndex(x => x.TemplateId);

        // Relationships
        builder.HasOne(x => x.Account)
            .WithMany()
            .HasForeignKey(x => x.AccountId)
            .HasPrincipalKey(x => x.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Campaign)
            .WithMany()
            .HasForeignKey(x => x.CampaignId)
            .HasPrincipalKey(x => x.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Link)
            .WithMany()
            .HasForeignKey(x => x.LinkId)
            .HasPrincipalKey(x => x.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.Template)
            .WithMany()
            .HasForeignKey(x => x.TemplateId)
            .HasPrincipalKey(x => x.Id)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
