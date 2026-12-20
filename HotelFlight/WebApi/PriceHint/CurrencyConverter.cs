using Microsoft.Data.SqlClient;
using System.Collections.Concurrent;

namespace WebApi.PriceHint
{
    public sealed class CurrencyConverter : ICurrencyConverter
    {
        private readonly string _connectionString;

        private readonly ConcurrentDictionary<string, decimal> _rates =
            new(StringComparer.OrdinalIgnoreCase);

        private DateTime _lastReload = DateTime.MinValue;
        private static readonly TimeSpan CacheTTL = TimeSpan.FromMinutes(30);
        private readonly object _lock = new();

        public CurrencyConverter(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("ConnStr")!;
        }

        public decimal ToINR(string currency, decimal amount)
        {
            if (string.IsNullOrWhiteSpace(currency))
                throw new ArgumentException("Currency is required");

            currency = currency.ToUpperInvariant();

            if (currency == "INR")
                return amount;

            EnsureRatesLoaded();

            if (!_rates.TryGetValue(currency, out var rate))
                throw new InvalidOperationException($"Currency rate not found: {currency}");

            return Math.Round(amount * rate, 2);
        }

        private void EnsureRatesLoaded()
        {
            if (DateTime.UtcNow - _lastReload < CacheTTL)
                return;

            lock (_lock)
            {
                if (DateTime.UtcNow - _lastReload < CacheTTL)
                    return;

                LoadRatesFromDatabase();
                _lastReload = DateTime.UtcNow;
            }
        }

        private void LoadRatesFromDatabase()
        {
            _rates.Clear();

            using var conn = new SqlConnection(_connectionString);
            using var cmd = new SqlCommand(
                "SELECT Currency, RateToINR FROM HMS.CurrencyRates", conn);

            conn.Open();

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                _rates[reader.GetString(0)] = reader.GetDecimal(1);
            }
        }
    }

}
