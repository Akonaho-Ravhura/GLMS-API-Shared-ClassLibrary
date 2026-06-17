using GLMS_CORE_APP.Shared.Models.Enums;

namespace GLMS_CORE_APP.Shared.Models;

/// <summary>
/// Represents a commercial contract between GLMS and a client.
/// The Contract is the central aggregate — SLAs, LegalAgreements,
/// and ServiceRequests all anchor to a Contract.
/// Service requests can only be raised against contracts with
/// a status of <see cref="ContractStatus.Active"/>.
/// </summary>
public class Contract
{
    /// <summary>Primary key — database-generated GUID.</summary>
    public Guid ContractId { get; set; } = Guid.NewGuid();

    /// <summary>Foreign key linking this contract to its owning client.</summary>
    public Guid ClientId { get; set; }

    /// <summary>Short descriptive title for the contract.</summary>
    public required string Title { get; set; }

    /// <summary>Optional detailed description of the contract scope.</summary>
    public string? Description { get; set; }

    /// <summary>The date from which this contract is effective (UTC).</summary>
    public DateTime StartDate { get; set; }

    /// <summary>The date on which this contract expires (UTC).</summary>
    public DateTime EndDate { get; set; }

    /// <summary>
    /// Current lifecycle status of the contract.
    /// Automatically evaluated and updated by the StatusTracker background service.
    /// </summary>
    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    /// <summary>
    /// Total monetary value of the contract.
    /// Stored in <see cref="BaseCurrency"/> and converted at display time
    /// using the latest <see cref="CurrencyRate"/> snapshot.
    /// </summary>
    public decimal Value { get; set; }

    /// <summary>
    /// ISO 4217 currency code in which the contract value is denominated
    /// (e.g. "USD", "ZAR", "EUR").
    /// </summary>
    public required string BaseCurrency { get; set; }

    /// <summary>
    /// Number of days before <see cref="EndDate"/> at which the contract
    /// status transitions to <see cref="ContractStatus.ExpiringSoon"/>.
    /// Defaults to 30 days; can be overridden per contract.
    /// </summary>
    public int ExpiryWarningDays { get; set; } = 30;

    /// <summary>UTC timestamp when this contract record was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>UTC timestamp of the most recent update to this contract.</summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>UTC timestamp when the contract status was last evaluated.</summary>
    public DateTime? LastStatusEvaluatedAt { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────

    /// <summary>The client that owns this contract.</summary>
    public Client Client { get; set; } = null!;

    /// <summary>Legal agreements associated with this contract.</summary>
    public ICollection<LegalAgreement> LegalAgreements { get; set; } = [];

    /// <summary>Service level agreements for this contract.</summary>
    public ICollection<SLA> SLAs { get; set; } = [];

    /// <summary>Service requests raised against this contract.</summary>
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = [];
}
