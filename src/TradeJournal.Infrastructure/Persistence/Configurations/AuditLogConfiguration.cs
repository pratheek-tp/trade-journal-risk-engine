using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeJounal.Domain.Entities;

namespace TradeJounal.Infrastructure.Persistence.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.Property(a => a.Action).HasMaxLength(100);
            builder.Property(a => a.PerformedBy).HasMaxLength(256);
            builder.Property(a => a.CorrelationId).HasMaxLength(100);

            builder.Property(a => a.PreviousStatus).HasConversion<string>().HasMaxLength(30);
            builder.Property(a => a.NewStatus).HasConversion<string>().HasMaxLength(30);

            builder.HasOne<TradePlan>()
                .WithMany()
                .HasForeignKey(a => a.TradePlanId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(a => a.TradePlanId);
            builder.HasIndex(a => a.CorrelationId);
        }
    }
}
