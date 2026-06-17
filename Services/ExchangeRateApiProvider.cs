using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
namespace GLMS_CORE_APP.Shared.Services;

/// <summary>
/// Fetches exchange rates from exchangerate-api.com v6.
/// Standard endpoint: GET https://v6.exchangerate-api.com/v6/{key}/latest/{base}
/// Returns all rates from the base currency in a single call.
/// Uses IHttpClientFactory so this class is safe at singleton lifetime.
/// </summary>
public class ExchangeRateApiProvider(
    IHttpClientFactory httpClientFactory,
    IConfiguration config,
    ILogger<ExchangeRateApiProvider> logger) : ICurrencyRateProvider
{
    private const string Source = "ExchangeRateAPI-v6";

    public async Task<CurrencyRateResult> FetchRatesAsync(
        string baseCurrency, CancellationToken ct = default)
    {
        var apiKey = config["CurrencyApi:ApiKey"];

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            logger.LogError("CurrencyApi:ApiKey is not configured in appsettings.");
            return CurrencyRateResult.Failure("API key is not configured.");
        }

        var url = $"https://v6.exchangerate-api.com/v6/{apiKey}/latest/{baseCurrency.ToUpper()}";

        try
        {
            logger.LogInformation("Fetching exchange rates for base currency {Base}", baseCurrency);

            // Create a fresh client from the factory — safe at singleton lifetime
            var httpClient = httpClientFactory.CreateClient(nameof(ExchangeRateApiProvider));
            var response   = await httpClient.GetAsync(url, ct);
            var json       = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                logger.LogWarning("ExchangeRate API returned {StatusCode}: {Body}",
                    response.StatusCode, json);
                return CurrencyRateResult.Failure(
                    $"HTTP {(int)response.StatusCode}: {response.ReasonPhrase}");
            }

            using var doc = JsonDocument.Parse(json);
            var root      = doc.RootElement;
            var result    = root.GetProperty("result").GetString();

            if (result != "success")
            {
                var errorType = root.TryGetProperty("error-type", out var e)
                    ? e.GetString() : "unknown";
                logger.LogWarning("ExchangeRate API error: {Error}", errorType);
                return CurrencyRateResult.Failure($"API error: {errorType}");
            }

            var conversionRates = root.GetProperty("conversion_rates");
            var rates = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

            foreach (var prop in conversionRates.EnumerateObject())
                rates[prop.Name] = prop.Value.GetDecimal();

            logger.LogInformation("Fetched {Count} rates for {Base}", rates.Count, baseCurrency);
            return CurrencyRateResult.Success(baseCurrency.ToUpper(), rates);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to fetch exchange rates for {Base}", baseCurrency);
            return CurrencyRateResult.Failure(ex.Message);
        }
    }
}
