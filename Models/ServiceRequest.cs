using GLMS_CORE_APP.Shared.Models.Enums;

namespace GLMS_CORE_APP.Shared.Models;

/// <summary>
/// Represents a service request raised by a Logistics Manager against an active contract.
/// The system validates that a request can only be raised when the linked contract
/// has a status of <see cref="ContractStatus.Active"/> at the time of submission.
/// </summary>
public class ServiceRequest
{
    /// <summary>Primary key — database-generated GUID.</summary>
    public Guid RequestId { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Foreign key linking this request to its parent contract.
    /// The contract must have a status of <see cref="ContractStatus.Active"/>
    /// at the time this request is submitted.
    /// </summary>
    public Guid ContractId { get; set; }

    /// <summary>
    /// Foreign key identifying the user who raised this request.
    /// Must be a user with the <see cref="Role.LogisticsManager"/> role.
    /// </summary>
    public Guid RaisedByUserId { get; set; }

    /// <summary>Short title summarising the nature of the request.</summary>
    public required string Title { get; set; }

    /// <summary>Detailed description of the service request.</summary>
    public required string Description { get; set; }

    /// <summary>
    /// Priority level of the request.
    /// Suggested values: "Low", "Medium", "High", "Critical".
    /// </summary>
    public required string Priority { get; set; }

    /// <summary>Current lifecycle status of the service request.</summary>
    public RequestStatus Status { get; set; } = RequestStatus.Submitted;

    /// <summary>UTC timestamp when this request was submitted.</summary>
    public DateTime RaisedAt { get; set; } = DateTime.UtcNow;

    /// <summary>UTC timestamp when this request was resolved or closed.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Foreign key of the user assigned to action this request.</summary>
    public Guid? AssignedToUserId { get; set; }

    /// <summary>
    /// The reason this request was rejected, if applicable.
    /// Populated when <see cref="Status"/> transitions to <see cref="RequestStatus.Rejected"/>.
    /// </summary>
    public string? RejectionReason { get; set; }

    /// <summary>Any additional notes or updates added during the request lifecycle.</summary>
    public string? Notes { get; set; }

    /// <summary>UTC timestamp when this request record was last updated.</summary>
    public DateTime? UpdatedAt { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────

    /// <summary>The parent contract this request is raised against.</summary>
    public Contract Contract { get; set; } = null!;

    /// <summary>The user who raised this request.</summary>
    public User RaisedBy { get; set; } = null!;

    /// <summary>The user assigned to action this request. Null until assigned.</summary>
    public User? AssignedTo { get; set; }
}
