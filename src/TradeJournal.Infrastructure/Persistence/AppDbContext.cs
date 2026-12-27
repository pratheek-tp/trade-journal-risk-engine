using Microsoft.EntityFrameworkCore;
using TradeJounal.Domain.Entities;

namespace TradeJounal.Infrastructure.Persistence
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<AppUser> AppUsers => Set<AppUser>(); 
        public DbSet<TradePlan> TradePlans => Set<TradePlan>();
        public DbSet<RiskCheckLog> RiskChecks => Set<RiskCheckLog>();
        public DbSet<StockSymbol> StockSymbols => Set<StockSymbol>();
        public DbSet<AuditLog> AuditLogs => Set<AuditLog>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }

    }
}
