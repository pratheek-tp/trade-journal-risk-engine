using Microsoft.EntityFrameworkCore;
using TradeJounal.Domain.Entities;
using TradeJounal.Domain.Enums;

namespace TradeJounal.Infrastructure.Persistence;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext context, CancellationToken cancellationToken = default)
    {
        // Idempotent guard: if data already exists, do nothing!
        if (await context.AppUsers.AnyAsync(cancellationToken))
        {
            return;
        }

        // 1. Seed 3 demo users (real password hashing comes in our JWT Auth step!)
        var trader = AppUser.Create(
            "trader@demo.local", "Pratheek Demo Trader", "DEMO_PLACEHOLDER_HASH",
            UserRole.Trader, maxRiskPercentPerTrade: 1.0m, accountCapital: 100000m, maxDailyLoss: 3000m);

        var mentor = AppUser.Create(
            "mentor@demo.local", "Demo Risk Mentor", "DEMO_PLACEHOLDER_HASH",
            UserRole.Mentor, maxRiskPercentPerTrade: 1.0m, accountCapital: 100000m, maxDailyLoss: 3000m);

        var admin = AppUser.Create(
            "admin@demo.local", "Demo Admin", "DEMO_PLACEHOLDER_HASH",
            UserRole.Admin, maxRiskPercentPerTrade: 1.0m, accountCapital: 100000m, maxDailyLoss: 3000m);

        context.AppUsers.AddRange(trader, mentor, admin);

        // 2. Seed stock symbols (mix of US & NSE-style!)
        var aapl = StockSymbol.Create("AAPL", "Apple Inc.", "NASDAQ", "USD");
        var msft = StockSymbol.Create("MSFT", "Microsoft Corp.", "NASDAQ", "USD");
        var nvda = StockSymbol.Create("NVDA", "NVIDIA Corp.", "NASDAQ", "USD");
        var reliance = StockSymbol.Create("RELIANCE.NS", "Reliance Ind.", "NSE", "INR");
        var tcs = StockSymbol.Create("TCS.NS", "TCS Ltd.", "NSE", "INR");

        context.StockSymbols.AddRange(aapl, msft, nvda, reliance, tcs);

        // 3. Seed realistic trades across every status
        var now = DateTimeOffset.UtcNow;

        // Planned trade
        var t1 = TradePlan.Create("SEED-001", trader.Id, aapl.Id, TradeDirection.Long, 20, 180m, 175m, 190m, "Breakout", "Waiting for volume");

        // Open trade
        var t2 = TradePlan.Create("SEED-002", trader.Id, nvda.Id, TradeDirection.Long, 10, 120m, 115m, 130m, "ORB", "Clean 15m breakout");
        t2.Open(120.50m, now.AddHours(-2));

        // Closed Winner (Long +2R)
        var t3 = TradePlan.Create("SEED-003", trader.Id, msft.Id, TradeDirection.Long, 10, 400m, 395m, 410m, "Pullback", "Textbook bounce");
        t3.Open(400m, now.AddDays(-2));
        t3.Close(410m, now.AddDays(-1));

        // Closed Loser (Short -1R)
        var t4 = TradePlan.Create("SEED-004", trader.Id, reliance.Id, TradeDirection.Short, 15, 2900m, 2940m, 2820m, "Reversal", "Stopped out cleanly");
        t4.Open(2900m, now.AddDays(-3));
        t4.Close(2940m, now.AddDays(-3).AddHours(3));

        // Cancelled trade
        var t5 = TradePlan.Create("SEED-005", trader.Id, tcs.Id, TradeDirection.Long, 5, 3800m, 3750m, 3900m, "Breakout");
        t5.Cancel("Setup invalidated before entry");

        context.TradePlans.AddRange(t1, t2, t3, t4, t5);

        // 4. Sample Risk Check + Immutable Audit Log
        context.RiskChecks.Add(RiskCheckLog.Create(t1.Id, "MaxRiskPerTrade", true, RiskSeverity.Info, "Risk $100 is within $1,000 limit.", now));
        context.AuditLogs.Add(AuditLog.Create(t3.Id, "TradeClosed", TradeStatus.Opened, TradeStatus.Closed, trader.Email, "seed-corr-003", now.AddDays(-1)));

        await context.SaveChangesAsync(cancellationToken);
    }
}