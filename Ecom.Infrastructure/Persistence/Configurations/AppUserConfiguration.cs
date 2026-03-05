
using Ecom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.Infrastructure.Persistence.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {
            ConfigAppUserTable(builder);
            ConfigAppUserRelations(builder);
        }

        private void ConfigAppUserTable(EntityTypeBuilder<AppUser> builder)
        {
            //builder.ToTable("AppUsers");
            builder.Property(u => u.AvatarUrl).HasMaxLength(255);
            builder.Property(u => u.Status).HasConversion<int>().IsRequired();
            builder.Property(p => p.CreatedAt).IsRequired();
            builder.Property(p => p.UpdatedAt);
            builder.Property(p => p.DeletedAt);
        }

        private void ConfigAppUserRelations(EntityTypeBuilder<AppUser> builder)
        {
            builder.HasOne(u => u.CreatedBy)
                   .WithMany(u => u.CreatedUsers)
                   .HasForeignKey(u => u.CreatedById)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(u => u.UpdatedBy)
                   .WithMany(u => u.UpdatedUsers)
                   .HasForeignKey(u => u.UpdatedById)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(u => u.DeletedBy)
                   .WithMany(u => u.DeletedUsers)
                   .HasForeignKey(u => u.DeletedById)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}