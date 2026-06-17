namespace GLMS_CORE_APP.Shared.Models;

/// <summary>
/// Represents an external client company that holds contracts with GLMS.
/// A client is the root owner of all contracts, legal agreements, and SLAs.
/// </summary>
public class Client
{
    /// <summary>Primary key — database-generated GUID.</summary>
    public Guid ClientId { get; set; } = Guid.NewGuid();

    /// <summary>Legal or trading name of the client company.</summary>
    public required string Name { get; set; }

    /// <summary>
    /// Primary contact email for the client.
    /// Used for system-generated notifications (e.g. contract expiry alerts).
    /// </summary>
    public required string ContactEmail { get; set; }

    /// <summary>Optional phone number for the primary contact.</summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// ISO 3166-1 alpha-2 country code (e.g. "ZA", "US", "GB").
    /// Used to determine jurisdiction and applicable regulations.
    /// </summary>
    public required string CountryCode { get; set; }

    /// <summary>
    /// ISO 4217 currency code representing the client's preferred billing currency
    /// (e.g. "USD", "ZAR", "EUR").
    /// </summary>
    public required string PreferredCurrency { get; set; }

    /// <summary>Physical or registered address of the client.</summary>
    public string? Address { get; set; }

    /// <summary>
    /// Soft-delete / deactivation flag.
    /// Inactive clients cannot have new contracts or service requests raised against them.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>UTC timestamp when the client record was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>UTC timestamp of the most recent update to the client record.</summary>
    public DateTime? UpdatedAt { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────

    /// <summary>All contracts associated with this client.</summary>
    public ICollection<Contract> Contracts { get; set; } = [];
}
