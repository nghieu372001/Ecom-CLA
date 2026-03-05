

using Ecom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.Infrastructure.Persistence.Configurations
{
    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            ConfigPermissionTable(builder);
            ConfigPermissionRelations(builder);

        }

        private void ConfigPermissionTable(EntityTypeBuilder<Permission> builder)
        {
            builder.ToTable("Permissions");
            builder.HasKey(p => p.Id);
            builder.Property(p => p.Name).IsRequired().HasMaxLength(256);
            builder.Property(p => p.Description).HasMaxLength(512);
            builder.Property(p => p.Path).IsRequired().HasMaxLength(512);
            builder.Property(p => p.Module).HasMaxLength(256);
            builder.Property(p => p.Method).HasConversion<int>();
            builder.Property(p => p.CreatedAt).IsRequired();
            builder.Property(p => p.UpdatedAt);
            builder.Property(p => p.DeletedAt);
        }

        private void ConfigPermissionRelations(EntityTypeBuilder<Permission> builder)
        {
            builder.HasMany(p => p.Roles)
                .WithMany(r => r.Permissions)
                .UsingEntity(j => j.ToTable("AppRolePermissions"));

            builder.HasOne(p => p.CreatedBy)
                .WithMany(u => u.CreatedPermissions)
                .HasForeignKey(p => p.CreatedById)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.UpdatedBy)
                .WithMany(u => u.UpdatedPermissions)
                .HasForeignKey(p => p.UpdatedById)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(p => p.DeletedBy)
                .WithMany(u => u.DeletedPermissions)
                .HasForeignKey(p => p.DeletedById)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}