using DMT.Web.Domain.Accounts;
using DMT.Web.Domain.Campaigns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMT.Web.Infrastructure.Persistence.Configurations.Campaigns;

public sealed class TemplateEntityTypeConfiguration : IEntityTypeConfiguration<Template>
{
    public void Configure(EntityTypeBuilder<Template> builder)
    {
        // Properties
        builder.Property<int>("RowId")
            .UseIdentityColumn();

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.Name)
           .HasMaxLength(256)
           .IsRequired();

        builder.Property(x => x.Description)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Subject)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Body)
           .HasMaxLength(4000)
           .IsRequired();

        builder.Property(x => x.CampaignId)
            .IsRequired();

        builder.Property(x => x.CreatedOn)
            .IsRequired();

        builder.Property(x => x.CreatedById)
            .IsRequired();

        builder.Property(x => x.ModifiedOn)
            .IsRequired();

        builder.Property(x => x.ModifiedById)
            .IsRequired();

        // Keys
        builder.HasKey("RowId");

        builder.HasAlternateKey(x => x.Id);

        // Indexes
        builder.HasIndex(x => x.CampaignId);

        builder.HasIndex(x => x.CreatedById);

        builder.HasIndex(x => x.ModifiedById);

        builder.HasIndex(x => new { x.CampaignId, x.Name })
            .IsUnique();

        // Relationships
        builder.HasOne(x => x.CreatedBy)
            .WithMany()
            .HasForeignKey(x => x.CreatedById)
            .HasPrincipalKey(x => x.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(x => x.ModifiedBy)
            .WithMany()
            .HasForeignKey(x => x.ModifiedById)
            .HasPrincipalKey(x => x.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne<Campaign>()
            .WithMany(x => x.Templates)
            .HasForeignKey(x => x.CampaignId)
            .HasPrincipalKey(x => x.Id)
            .IsRequired();

        builder.HasMany(x => x.Recipients)
            .WithMany()
            .UsingEntity<Dictionary<string, object>>(
                "AccountTemplates",
                x => x.HasOne<Account>()
                    .WithMany()
                    .HasForeignKey("AccountId")
                    .HasPrincipalKey(x => x.Id),
                x => x.HasOne<Template>()
                    .WithMany()
                    .HasForeignKey("TemplateId")
                    .HasPrincipalKey(x => x.Id)
            );
    }
}
