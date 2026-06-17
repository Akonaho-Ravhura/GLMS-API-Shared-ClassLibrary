namespace GLMS_CORE_APP.Shared.Services;

/// <summary>
/// Converts monetary values using cached exchange rates from the database.
/// </summary>
public interface ICurrencyConversionService
{
    /// <summary>
    /// Converts an amount from one currency to another using the latest cached rate.
    /// Returns null if no valid rate is found within the staleness threshold.
    /// </summary>
    Task<decimal?> ConvertAsync(decimal amount, string fromCurrency, string toCurrency);

    /// <summary>
    /// Returns the latest cached rate for a currency pair.
    /// Returns null if no valid rate is available.
    /// </summary>
    Task<decimal?> GetRateAsync(string fromCurrency, string toCurrency);

    /// <summary>
    /// Returns all latest cached rates for a given base currency.
    /// </summary>
    Task<Dictionary<string, decimal>> GetAllRatesAsync(string baseCurrency);
}
