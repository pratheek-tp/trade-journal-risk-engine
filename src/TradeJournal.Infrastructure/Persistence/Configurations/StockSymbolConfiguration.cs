using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TradeJounal.Domain.Entities;

namespace TradeJounal.Infrastructure.Persistence.Configurations
{
    public class StockSymbolConfiguration : IEntityTypeConfiguration<StockSymbol>
    {
        public void Configure(EntityTypeBuilder<StockSymbol> builder)
        {
            builder.ToTable("StockSymbols");

            builder.Property(b => b.Ticker).IsRequired().HasMaxLength(20);
            builder.HasIndex(b => b.Ticker).IsUnique();

            builder.Property(b => b.CompanyName).HasMaxLength(200);
            builder.Property(b => b.Exchange).HasMaxLength(20);
            builder.Property(b => b.Currency).HasMaxLength(10);

        }
    }
}
