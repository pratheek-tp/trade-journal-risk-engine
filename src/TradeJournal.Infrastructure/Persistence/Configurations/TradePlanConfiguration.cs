using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeJounal.Domain.Entities;

namespace TradeJounal.Infrastructure.Persistence.Configurations
{
    public class TradePlanConfiguration : IEntityTypeConfiguration<TradePlan>
    {
        public void Configure(EntityTypeBuilder<TradePlan> builder)
        {
            builder.ToTable("TradePlans");
            builder.HasKey(x =>  x.Id);

            builder.Property(x => x.ExternalTradeRef).IsRequired().HasMaxLength(100);
            builder.HasIndex(x => x.ExternalTradeRef).IsUnique();

            builder.Property(x => x.StrategyTag).IsRequired().HasMaxLength(100);
            builder.Property(x => x.Notes).HasMaxLength(1000);

            builder.Property(x => x.PlannedEntryPrice).HasPrecision(18, 4);
            builder.Property(x => x.StopLossPrice).HasPrecision(18, 4);
            builder.Property(x => x.TargetPrice).HasPrecision(18, 4);
            builder.Property(x => x.ActualEntryPrice).HasPrecision(18, 4);
            builder.Property(x => x.ActualExitPrice).HasPrecision(18, 4);
            builder.Property(x => x.RealizedPnL).HasPrecision(18, 4);
            builder.Property(x => x.RMultiple).HasPrecision(18, 4);

            builder.Property(x => x.Status).HasConversion<string>().HasMaxLength(50);
            builder.Property(x => x.Direction).HasConversion<string>().HasMaxLength(50);

            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasIndex(x => new { x.AppUserId, x.Status });
            builder.HasIndex(x => x.CreatedAtUtc);

            builder.HasOne<AppUser>()
                .WithMany()
                .HasForeignKey(x => x.AppUserId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasOne<StockSymbol>()
                .WithMany()
                .HasForeignKey(x => x.StockSymbolId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
