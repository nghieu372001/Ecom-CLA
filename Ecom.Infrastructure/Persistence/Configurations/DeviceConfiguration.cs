using Ecom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.Infrastructure.Persistence.Configurations
{
    public class DeviceConfiguration : IEntityTypeConfiguration<Device>
    {
        public void Configure(EntityTypeBuilder<Device> builder)
        {
            ConfigDeviceTable(builder);
            ConfigDeviceRelations(builder);
        }
        private void ConfigDeviceTable(EntityTypeBuilder<Device> builder)
        {
            builder.ToTable("Devices");
            builder.HasKey(d => d.Id);
            builder.Property(d => d.UserId).IsRequired();
            builder.Property(d => d.UserAgent).IsRequired().HasMaxLength(512);
            builder.Property(d => d.Ip).IsRequired().HasMaxLength(128);

            builder.Property(d => d.LastActive).IsRequired();
            builder.Property(d => d.IsActive).IsRequired();

            //Unique Constraint
            builder.HasIndex(d => new { d.UserId, d.UserAgent, d.Ip }).IsUnique();
        }

        private void ConfigDeviceRelations(EntityTypeBuilder<Device> builder)
        {
            builder.HasOne(d => d.User)
                   .WithMany(u => u.Devices)
                   .HasForeignKey(d => d.UserId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}