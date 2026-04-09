using DMT.Web.Domain.Accounts;
using DMT.Web.Domain.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMT.Web.Infrastructure.Persistence.Configurations.Accounts;

public sealed class AccountEntityTypeConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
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

        builder.Property(x => x.IsActive)
            .IsRequired();

        builder.Property(x => x.CreatedOn)
            .IsRequired();

        builder.Property(x => x.ModifiedOn)
            .IsRequired();

        // Keys
        builder.HasKey("RowId");

        builder.HasAlternateKey(x => x.Id);

        // Indexes
        builder.HasIndex(x => x.Uid)
            .IsUnique();

        builder.HasIndex(x => x.EmailAddress)
            .IsUnique();

        // Relationships
        builder.HasMany(x => x.Roles)
            .WithMany(x => x.Accounts)
            .UsingEntity<Dictionary<string, object>>(
                "AccountRoles",
                x => x.HasOne<Role>()
                    .WithMany()
                    .HasForeignKey("RoleId")
                    .HasPrincipalKey(x => x.Id),
                x => x.HasOne<Account>()
                    .WithMany()
                    .HasForeignKey("AccountId")
                    .HasPrincipalKey(x => x.Id)
            );
    }
}
