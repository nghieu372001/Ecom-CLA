using Ecom.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Ecom.Infrastructure.Persistence.Configurations
{
    public class RefreshTokenConfiguration : IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            ConfigRefreshTokenTable(builder);
            ConfigRefreshTokenRelations(builder);
        }

        private void ConfigRefreshTokenTable(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.ToTable("RefreshTokens");
            builder.HasKey(rt => rt.Id);
            builder.Property(rt => rt.Token).IsRequired().HasMaxLength(512);
            builder.Property(rt => rt.IsRevoked).HasColumnType("bit");
            builder.Property(rt => rt.RevokedAt).HasColumnType("datetime2");
            builder.Property(rt => rt.ReplacedByToken).HasMaxLength(512);
            builder.Property(rt => rt.CreatedAt).HasColumnType("datetime2");
            builder.Property(rt => rt.ExpiresAt).IsRequired();


            builder.HasIndex(rt => rt.Token).IsUnique();
        }

        private void ConfigRefreshTokenRelations(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasOne(rt => rt.User)
                   .WithMany(u => u.RefreshTokens)
                   .HasForeignKey(rt => rt.UserId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.NoAction);

            builder.HasOne(rt => rt.Device)
                   .WithMany(d => d.RefreshTokens)
                   .HasForeignKey(rt => rt.DeviceId)
                   .IsRequired(true)
                   .OnDelete(DeleteBehavior.NoAction);
        }
    }
}