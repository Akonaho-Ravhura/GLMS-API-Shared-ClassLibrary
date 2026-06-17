namespace GLMS_CORE_APP.Shared.Models;

/// <summary>
/// Represents a cached exchange rate snapshot fetched from a third-party currency API.
/// Rates are fetched on a schedule by a background service and stored here to avoid
/// live API calls on every request. The most recent successful record per currency
/// pair is used at display and invoicing time.
/// </summary>
public class CurrencyRate
{
    /// <summary>Primary key — database-generated GUID.</summary>
    public Guid RateId { get; set; } = Guid.NewGuid();

    /// <summary>ISO 4217 source currency code (e.g. "USD", "ZAR", "EUR").</summary>
    public required string FromCurrency { get; set; }

    /// <summary>ISO 4217 target currency code (e.g. "USD", "ZAR", "EUR").</summary>
    public required string ToCurrency { get; set; }

    /// <summary>
    /// The exchange rate: 1 unit of <see cref="FromCurrency"/> equals
    /// this many units of <see cref="ToCurrency"/>.
    /// </summary>
    public decimal Rate { get; set; }

    /// <summary>UTC timestamp when this rate was fetched from the external API.</summary>
    public DateTime FetchedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Identifier of the external data source that provided this rate
    /// (e.g. "ExchangeRatesAPI", "OpenExchangeRates", "Fixer.io").
    /// </summary>
    public required string Source { get; set; }

    /// <summary>Indicates whether this rate fetch was successful.</summary>
    public bool IsSuccessful { get; set; } = true;

    /// <summary>Error message populated when <see cref="IsSuccessful"/> is false.</summary>
    public string? ErrorMessage { get; set; }
}
