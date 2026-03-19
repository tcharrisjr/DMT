using DMT.Web.Domain.Roles;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DMT.Web.Infrastructure.Persistence.Configurations.Permissions;

public sealed class RoleEntityTypeConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        // Properties
        builder.Property<int>("RowId")
            .UseIdentityColumn();

        builder.Property(x => x.Id)
            .IsRequired();

        builder.Property(x => x.Name)
            .HasMaxLength(256)
            .IsRequired();

        // Keys
        builder.HasKey("RowId");

        builder.HasAlternateKey(x => x.Id);

        // Indexes
        builder.HasIndex(x => x.Name)
            .IsUnique();
    }
}
