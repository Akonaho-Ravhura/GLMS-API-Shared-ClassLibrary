using GLMS_CORE_APP.Shared.Models;
using GLMS_CORE_APP.Shared.Models.Enums;

namespace GLMS_CORE_APP.Shared.Models;

/// <summary>
/// Represents a Service Level Agreement tied to a contract.
/// Defines a measurable performance target that GLMS must meet for the client.
/// The StatusTracker background service evaluates each SLA on a schedule,
/// updating its status and firing alerts when thresholds are breached.
/// </summary>
public class SLA
{
    /// <summary>Primary key — database-generated GUID.</summary>
    public Guid SLAId { get; set; } = Guid.NewGuid();

    /// <summary>Foreign key linking this SLA to its parent contract.</summary>
    public Guid ContractId { get; set; }

    /// <summary>
    /// Human-readable name of the performance metric being tracked
    /// (e.g. "On-Time Delivery Rate", "Incident Response Time", "Shipment Accuracy").
    /// </summary>
    public required string MetricName { get; set; }

    /// <summary>Optional description clarifying how the metric is measured.</summary>
    public string? MetricDescription { get; set; }

    /// <summary>
    /// The target value that must be met or exceeded.
    /// Interpretation depends on <see cref="Unit"/> (e.g. 99.5 for 99.5%, 4 for 4 hours).
    /// </summary>
    public decimal TargetValue { get; set; }

    /// <summary>
    /// Unit of measurement for <see cref="TargetValue"/>
    /// (e.g. "%", "hours", "days", "count").
    /// </summary>
    public required string Unit { get; set; }

    /// <summary>
    /// The date on which this SLA is scheduled for its next formal review (UTC).
    /// StatusTracker transitions status to <see cref="SLAStatus.DueForReview"/>
    /// when this date falls within <see cref="ReviewWarningDays"/>.
    /// </summary>
    public DateTime ReviewDate { get; set; }

    /// <summary>
    /// Number of days before <see cref="ReviewDate"/> at which the SLA
    /// status transitions to <see cref="SLAStatus.DueForReview"/>.
    /// Defaults to 14 days.
    /// </summary>
    public int ReviewWarningDays { get; set; } = 14;

    /// <summary>
    /// The date and time at which a breach was detected (UTC).
    /// Null if the SLA has not been breached.
    /// </summary>
    public DateTime? BreachedAt { get; set; }

    /// <summary>Free-text description of the breach for reporting and audit purposes.</summary>
    public string? BreachNotes { get; set; }

    /// <summary>
    /// Current lifecycle status of the SLA.
    /// Automatically evaluated and updated by the StatusTracker background service.
    /// </summary>
    public SLAStatus Status { get; set; } = SLAStatus.Pending;

    /// <summary>
    /// UTC timestamp when the breach alert notification was last sent.
    /// Used by the StatusTracker to prevent duplicate alert delivery.
    /// </summary>
    public DateTime? AlertSentAt { get; set; }

    /// <summary>UTC timestamp when this SLA record was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>UTC timestamp of the most recent update to this SLA.</summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>UTC timestamp when this SLA's status was last evaluated.</summary>
    public DateTime? LastStatusEvaluatedAt { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────

    /// <summary>The parent contract this SLA belongs to.</summary>
    public Contract Contract { get; set; } = null!;
}