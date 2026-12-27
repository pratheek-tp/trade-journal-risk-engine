using TradeJounal.Domain.Common;

namespace TradeJounal.Domain.Entities
{
    public class StockSymbol : BaseEntity
    {
        public string Ticker { get; private set; } = string.Empty;
        public string CompanyName { get; private set; } = string.Empty;
        public string Exchange { get; private set; } = string.Empty;
        public string Currency { get; private set; } = string.Empty;
        public bool IsActive { get; private set; } = true;

        private StockSymbol() { }

        public static StockSymbol Create(string ticker, string companyName, string exchange, string currency, bool isActive=true)
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(ticker);
            ArgumentException.ThrowIfNullOrWhiteSpace(companyName);
            ArgumentException.ThrowIfNullOrWhiteSpace(exchange);
            ArgumentException.ThrowIfNullOrWhiteSpace(currency);

            return new StockSymbol()
            {
                Ticker = ticker.Trim().ToUpperInvariant(),
                CompanyName = companyName.Trim(),
                Exchange = exchange.Trim().ToUpperInvariant(),
                Currency = currency.Trim().ToUpperInvariant(),
                IsActive = isActive
            };
        }

        public void Activate() => IsActive = true;
        public void Deactivate() => IsActive = false;
        
    }
}
