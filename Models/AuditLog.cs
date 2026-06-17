namespace GLMS_CORE_APP.Shared.Models;

/// <summary>
/// Represents an immutable audit trail entry recording a state-changing action
/// performed on any entity within the GLMS system.
/// AuditLog records are never updated or deleted — they are append-only.
/// </summary>
public class AuditLog
{
    /// <summary>Primary key — database-generated GUID.</summary>
    public Guid LogId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// The name of the entity type that was acted upon
    /// (e.g. "Contract", "SLA", "ServiceRequest", "Client", "User").
    /// </summary>
    public required string EntityName { get; set; }

    /// <summary>The primary key (GUID) of the specific entity record that was acted upon.</summary>
    public Guid EntityId { get; set; }

    /// <summary>
    /// The action that was performed
    /// (e.g. "Created", "Updated", "StatusChanged", "SLABreached", "ServiceRequestRaised").
    /// </summary>
    public required string Action { get; set; }

    /// <summary>
    /// JSON snapshot of the entity state before the action was applied.
    /// Null for creation actions where no prior state exists.
    /// </summary>
    public string? PreviousState { get; set; }

    /// <summary>
    /// JSON snapshot of the entity state after the action was applied.
    /// Null for deletion actions.
    /// </summary>
    public string? NewState { get; set; }

    /// <summary>
    /// The ID of the user who performed the action.
    /// Null for system-initiated actions (e.g. StatusTracker background service).
    /// Stored as a raw Guid — no FK constraint so audit logs survive user deactivation.
    /// </summary>
    public Guid? PerformedByUserId { get; set; }

    /// <summary>
    /// Identifies the actor when the action was system-initiated
    /// (e.g. "StatusTracker", "CurrencyRateFetcher").
    /// Null when <see cref="PerformedByUserId"/> is populated.
    /// </summary>
    public string? SystemActor { get; set; }

    /// <summary>UTC timestamp when this action occurred.</summary>
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;

    /// <summary>Optional free-text description providing additional context about the action.</summary>
    public string? Notes { get; set; }

    /// <summary>
    /// The IP address of the client that initiated the action, if applicable.
    /// Null for system-initiated actions. Supports IPv6 (max 45 chars).
    /// </summary>
    public string? IpAddress { get; set; }
}
