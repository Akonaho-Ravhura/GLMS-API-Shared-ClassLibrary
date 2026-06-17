using GLMS_CORE_APP.Shared.Models.Enums;

namespace GLMS_CORE_APP.Shared.Models;

/// <summary>
/// Represents a signed legal document associated with a contract.
/// A contract may have multiple legal agreements over its lifetime
/// (e.g. the original agreement plus subsequent amendments).
/// Status is automatically evaluated by the StatusTracker background service.
/// </summary>
public class LegalAgreement
{
    /// <summary>Primary key — database-generated GUID.</summary>
    public Guid AgreementId { get; set; } = Guid.NewGuid();

    /// <summary>Foreign key linking this agreement to its parent contract.</summary>
    public Guid ContractId { get; set; }

    /// <summary>Descriptive title of the legal document (e.g. "Master Service Agreement").</summary>
    public required string Title { get; set; }

    /// <summary>
    /// URL or file path to the stored legal document.
    /// Store in blob storage (e.g. Azure Blob) and reference the URI here.
    /// </summary>
    public required string DocumentUrl { get; set; }

    /// <summary>
    /// The version or amendment number of this agreement.
    /// Useful when a contract has multiple revisions (e.g. "v1.0", "Amendment 2").
    /// </summary>
    public string? Version { get; set; }

    /// <summary>
    /// The date all parties signed this agreement (UTC).
    /// Null if the agreement is still pending signature.
    /// </summary>
    public DateTime? SignedDate { get; set; }

    /// <summary>The date from which this agreement takes effect (UTC).</summary>
    public DateTime EffectiveDate { get; set; }

    /// <summary>The date on which this agreement expires (UTC).</summary>
    public DateTime ExpiryDate { get; set; }

    /// <summary>
    /// Current lifecycle status of the legal agreement.
    /// Automatically evaluated and updated by the StatusTracker background service.
    /// </summary>
    public AgreementStatus Status { get; set; } = AgreementStatus.PendingSignature;

    /// <summary>
    /// Number of days before <see cref="ExpiryDate"/> at which the agreement
    /// status transitions to <see cref="AgreementStatus.ExpiringSoon"/>.
    /// Defaults to 30 days.
    /// </summary>
    public int ExpiryWarningDays { get; set; } = 30;

    /// <summary>Free-text notes or remarks about this agreement.</summary>
    public string? Notes { get; set; }

    /// <summary>UTC timestamp when this agreement record was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>UTC timestamp of the most recent update to this agreement.</summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>UTC timestamp when the agreement status was last evaluated.</summary>
    public DateTime? LastStatusEvaluatedAt { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────

    /// <summary>The parent contract this agreement belongs to.</summary>
    public Contract Contract { get; set; } = null!;
}
