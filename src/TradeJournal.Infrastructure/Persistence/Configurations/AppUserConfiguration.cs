using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeJounal.Domain.Entities;

namespace TradeJounal.Infrastructure.Persistence.Configurations
{
    public class AppUserConfiguration : IEntityTypeConfiguration<AppUser>
    {
        public void Configure(EntityTypeBuilder<AppUser> builder)
        {

            builder.ToTable("AppUsers");
            builder.Property(a => a.Email).IsRequired().HasMaxLength(256);
            builder.HasIndex(a => a.Email).IsUnique();

            builder.Property(a => a.FullName).IsRequired().HasMaxLength(150);
            builder.Property(a => a.PasswordHash).IsRequired().HasMaxLength(500);

            builder.Property(a => a.Role).HasConversion<string>().HasMaxLength(30);

            builder.Property(a => a.MaxDailyLoss).HasPrecision(18, 4);
            builder.Property(a => a.AccountCapital).HasPrecision(18, 4);
            builder.Property(a => a.MaxRiskPercentPerTrade).HasPrecision(5, 2);


        }
    }
}
