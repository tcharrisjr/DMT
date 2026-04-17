using DMT.Web.Domain.Campaigns;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMT.Web.Infrastructure.Persistence.Configurations.Campaigns;

public class RecipientEntityTypeConfiguration : IEntityTypeConfiguration<Recipient>
{
    public void Configure(EntityTypeBuilder<Recipient> builder)
    {
        // Properties
        builder.Property<int>("RowId")
            .UseIdentityColumn();

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.Uid)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.FirstName)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.LastName)
            .HasMaxLength(64)
            .IsRequired();

        builder.Property(x => x.PersonaType)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.Rank)
            .HasMaxLength(64);

        builder.Property(x => x.Service)
            .HasMaxLength(1024);

        builder.Property(x => x.Organization)
            .HasMaxLength(1024)
            .IsRequired();

        builder.Property(x => x.Suborganization)
            .HasMaxLength(1024);

        builder.Property(x => x.Division)
            .HasMaxLength(1024);

        builder.Property(x => x.JobTitle)
            .HasMaxLength(1024);

        builder.Property(x => x.EmailAddress)
            .HasMaxLength(256)
            .IsRequired();

        builder.Property(x => x.PhoneNumber)
            .HasMaxLength(64);

        // Keys
        builder.HasKey("RowId");

        builder.HasAlternateKey(x => x.Id);

        // Indexes
        builder.HasIndex("TemplateId");

        builder.HasIndex(x => x.Uid);

        builder.HasIndex("TemplateId", nameof(Recipient.EmailAddress))
            .IsUnique();

        // Relationships
        builder.HasOne<Template>()
            .WithMany(x => x.Recipients)
            .HasForeignKey("TemplateId")
            .HasPrincipalKey(x => x.Id)
            .IsRequired()
            .OnDelete(DeleteBehavior.Cascade);
    }
}
