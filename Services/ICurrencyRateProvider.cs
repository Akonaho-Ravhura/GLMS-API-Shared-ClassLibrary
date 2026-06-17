namespace GLMS_CORE_APP.Shared.Services;

/// <summary>
/// Abstracts the third-party currency rate API.
/// Swap the implementation without touching any other service.
/// </summary>
public interface ICurrencyRateProvider
{
    /// <summary>
    /// Fetches all exchange rates from the given base currency.
    /// Returns a dictionary of target currency code → rate.
    /// </summary>
    Task<CurrencyRateResult> FetchRatesAsync(string baseCurrency, CancellationToken ct = default);
}

/// <summary>Result returned by the currency rate provider.</summary>
public record CurrencyRateResult
{
    /// <summary>True if the fetch succeeded.</summary>
    public bool IsSuccess { get; init; }

    /// <summary>The base currency used for this fetch.</summary>
    public string BaseCurrency { get; init; } = string.Empty;

    /// <summary>Map of target currency code → exchange rate.</summary>
    public Dictionary<string, decimal> Rates { get; init; } = [];

    /// <summary>Error message when IsSuccess is false.</summary>
    public string? ErrorMessage { get; init; }

    public static CurrencyRateResult Success(string baseCurrency, Dictionary<string, decimal> rates) =>
        new() { IsSuccess = true, BaseCurrency = baseCurrency, Rates = rates };

    public static CurrencyRateResult Failure(string error) =>
        new() { IsSuccess = false, ErrorMessage = error };
}
