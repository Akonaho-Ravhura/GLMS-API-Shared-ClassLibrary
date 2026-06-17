using GLMS_CORE_APP.Shared.Data;
using GLMS_CORE_APP.Shared.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
namespace GLMS_CORE_APP.Shared.Services;

/// <summary>
/// Background service that fetches exchange rates from ExchangeRate-API on a schedule
/// and writes snapshots to the CurrencyRate table.
/// Runs on startup and then every CurrencyApi:FetchIntervalMinutes (default 60).
/// </summary>
public class CurrencyRateFetcherService(
    IServiceScopeFactory scopeFactory,
    ICurrencyRateProvider provider,
    IConfiguration config,
    ILogger<CurrencyRateFetcherService> logger) : BackgroundService
{
    private const string Source = "ExchangeRateAPI-v6";

    /// <summary>Currencies to fetch rates for on each run.</summary>
    private string[] BaseCurrencies =>
        config.GetSection("CurrencyApi:BaseCurrencies")
              .Get<string[]>() ?? ["USD", "ZAR", "EUR", "GBP"];

    /// <summary>How often to fetch. Default: every 60 minutes.</summary>
    private TimeSpan FetchInterval =>
        TimeSpan.FromMinutes(config.GetValue<double>("CurrencyApi:FetchIntervalMinutes", 60));

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("CurrencyRateFetcherService started. Interval: {Interval}", FetchInterval);

        // Run immediately on startup, then on schedule
        await FetchAndStoreAllAsync(stoppingToken);

        using var timer = new PeriodicTimer(FetchInterval);

        while (!stoppingToken.IsCancellationRequested &&
               await timer.WaitForNextTickAsync(stoppingToken))
        {
            await FetchAndStoreAllAsync(stoppingToken);
        }
    }

    // ── Fetch all base currencies ──────────────────────────────────────────

    private async Task FetchAndStoreAllAsync(CancellationToken ct)
    {
        foreach (var baseCurrency in BaseCurrencies)
        {
            if (ct.IsCancellationRequested) break;
            await FetchAndStoreAsync(baseCurrency, ct);
        }
    }

    private async Task FetchAndStoreAsync(string baseCurrency, CancellationToken ct)
    {
        logger.LogInformation("Fetching rates for base: {Base}", baseCurrency);

        var result = await provider.FetchRatesAsync(baseCurrency, ct);

        // Use a new scope for each DB write (background services outlive request scopes)
        using var scope   = scopeFactory.CreateScope();
        var context       = scope.ServiceProvider.GetRequiredService<GlmsDbContext>();
        var fetchedAt     = DateTime.UtcNow;

        if (!result.IsSuccess)
        {
            // Record the failure so there are no silent gaps
            context.CurrencyRates.Add(new CurrencyRate
            {
                FromCurrency = baseCurrency.ToUpper(),
                ToCurrency   = baseCurrency.ToUpper(),
                Rate         = 0,
                FetchedAt    = fetchedAt,
                Source       = Source,
                IsSuccessful = false,
                ErrorMessage = result.ErrorMessage
            });

            await context.SaveChangesAsync(ct);
            logger.LogWarning("Rate fetch failed for {Base}: {Error}",
                baseCurrency, result.ErrorMessage);
            return;
        }

        // Bulk insert all rates from the response
        var records = result.Rates.Select(kvp => new CurrencyRate
        {
            FromCurrency = baseCurrency.ToUpper(),
            ToCurrency   = kvp.Key.ToUpper(),
            Rate         = kvp.Value,
            FetchedAt    = fetchedAt,
            Source       = Source,
            IsSuccessful = true
        }).ToList();

        await context.CurrencyRates.AddRangeAsync(records, ct);
        await context.SaveChangesAsync(ct);

        logger.LogInformation("Stored {Count} rates for base {Base}", records.Count, baseCurrency);

        // Prune old records — keep only last 24 hours to avoid table bloat
        await PruneOldRatesAsync(context, baseCurrency, ct);
    }

    // ── Prune ──────────────────────────────────────────────────────────────

    private static async Task PruneOldRatesAsync(
        GlmsDbContext context, string baseCurrency, CancellationToken ct)
    {
        var cutoff = DateTime.UtcNow.AddHours(-24);

        var old = await context.CurrencyRates
            .Where(r => r.FromCurrency == baseCurrency.ToUpper() && r.FetchedAt < cutoff)
            .ToListAsync(ct);

        if (old.Count > 0)
        {
            context.CurrencyRates.RemoveRange(old);
            await context.SaveChangesAsync(ct);
        }
    }
}
