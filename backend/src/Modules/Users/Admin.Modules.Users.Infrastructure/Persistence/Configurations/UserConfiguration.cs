using Admin.Modules.Users.Domain.Tenants;
using Admin.Modules.Users.Domain.Users;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Admin.Modules.Users.Infrastructure.Persistence.Configurations;

internal sealed class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Ignore(u => u.DomainEvents);
        builder.Ignore(u => u.FullName);

        builder.Property(u => u.FirstName).HasMaxLength(100).IsRequired();
        builder.Property(u => u.LastName).HasMaxLength(100).IsRequired();

        builder.HasOne<Tenant>().WithMany().HasForeignKey(u => u.TenantId).OnDelete(DeleteBehavior.Restrict);

        // Identity makes UserName/Email unique globally; with multi-tenancy they are unique per tenant.
        var globalIndexes = builder.Metadata.GetIndexes()
            .Where(i => i.Properties.Count == 1
                && i.Properties[0].Name is nameof(User.NormalizedUserName) or nameof(User.NormalizedEmail))
            .ToList();

        foreach (var index in globalIndexes)
        {
            builder.Metadata.RemoveIndex(index);
        }

        builder.HasIndex(u => new { u.TenantId, u.NormalizedUserName }).HasDatabaseName("UserNameIndex").IsUnique();
        builder.HasIndex(u => new { u.TenantId, u.NormalizedEmail }).HasDatabaseName("EmailIndex").IsUnique();
    }
}
