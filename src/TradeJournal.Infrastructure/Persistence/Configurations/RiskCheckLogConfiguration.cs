using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeJounal.Domain.Entities;

namespace TradeJounal.Infrastructure.Persistence.Configurations
{
    public class RiskCheckLogConfiguration : IEntityTypeConfiguration<RiskCheckLog>
    {
        public void Configure(EntityTypeBuilder<RiskCheckLog> builder)
        {
            builder.ToTable("RiskCheckLogs");

            builder.Property(r => r.RuleName).HasMaxLength(100);
            builder.Property(r => r.Message).HasMaxLength(500);

            builder.Property(r => r.Severity).HasConversion<string>().HasMaxLength(30);

            builder.HasOne<TradePlan>()
                .WithMany()
                .HasForeignKey(r => r.TradePlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(r => r.TradePlanId);

        }
    }
}
