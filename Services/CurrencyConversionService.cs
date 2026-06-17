using GLMS_CORE_APP.Shared.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
namespace GLMS_CORE_APP.Shared.Services;

/// <summary>
/// Reads cached exchange rates from the CurrencyRate table and performs conversions.
/// Uses a configurable staleness threshold — rates older than the threshold are rejected.
/// </summary>
public class CurrencyConversionService(
    GlmsDbContext context,
    IConfiguration config,
    ILogger<CurrencyConversionService> logger) : ICurrencyConversionService
{
    /// <summary>Maximum age of a cached rate before it is considered stale. Default: 2 hours.</summary>
    private TimeSpan StalenessThreshold =>
        TimeSpan.FromHours(config.GetValue<double>("CurrencyApi:StalenessHours", 2));

    // ── Public API ─────────────────────────────────────────────────────────

    public async Task<decimal?> ConvertAsync(
        decimal amount, string fromCurrency, string toCurrency)
    {
        if (fromCurrency.Equals(toCurrency, StringComparison.OrdinalIgnoreCase))
            return amount;

        var rate = await GetRateAsync(fromCurrency, toCurrency);
        if (rate is null)
        {
            logger.LogWarning("No valid rate found for {From} → {To}", fromCurrency, toCurrency);
            return null;
        }

        return Math.Round(amount * rate.Value, 4);
    }

    public async Task<decimal?> GetRateAsync(string fromCurrency, string toCurrency)
    {
        var cutoff = DateTime.UtcNow - StalenessThreshold;

        // Direct rate lookup
        var direct = await context.CurrencyRates
            .Where(r => r.FromCurrency == fromCurrency.ToUpper() &&
                        r.ToCurrency   == toCurrency.ToUpper()   &&
                        r.IsSuccessful &&
                        r.FetchedAt >= cutoff)
            .OrderByDescending(r => r.FetchedAt)
            .FirstOrDefaultAsync();

        if (direct is not null)
            return direct.Rate;

        // Cross-rate via USD if direct not available
        // from → USD → to
        var fromToUsd = await GetDirectRateAsync(fromCurrency, "USD", cutoff);
        var usdToTo   = await GetDirectRateAsync("USD", toCurrency, cutoff);

        if (fromToUsd is not null && usdToTo is not null)
            return Math.Round(fromToUsd.Value * usdToTo.Value, 6);

        return null;
    }

    public async Task<Dictionary<string, decimal>> GetAllRatesAsync(string baseCurrency)
    {
        var cutoff = DateTime.UtcNow - StalenessThreshold;

        var rates = await context.CurrencyRates
            .Where(r => r.FromCurrency == baseCurrency.ToUpper() &&
                        r.IsSuccessful &&
                        r.FetchedAt >= cutoff)
            .GroupBy(r => r.ToCurrency)
            .Select(g => g.OrderByDescending(r => r.FetchedAt).First())
            .ToListAsync();

        return rates.ToDictionary(r => r.ToCurrency, r => r.Rate);
    }

    // ── Private helpers ────────────────────────────────────────────────────

    private async Task<decimal?> GetDirectRateAsync(
        string from, string to, DateTime cutoff)
    {
        var rate = await context.CurrencyRates
            .Where(r => r.FromCurrency == from.ToUpper() &&
                        r.ToCurrency   == to.ToUpper()   &&
                        r.IsSuccessful &&
                        r.FetchedAt >= cutoff)
            .OrderByDescending(r => r.FetchedAt)
            .FirstOrDefaultAsync();

        return rate?.Rate;
    }
}
