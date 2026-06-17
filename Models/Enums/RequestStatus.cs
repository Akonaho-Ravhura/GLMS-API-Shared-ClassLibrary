namespace GLMS_CORE_APP.Shared.Models.Enums;

/// <summary>
/// Represents the lifecycle status of a ServiceRequest.
/// Transitions are driven by Logistics Managers and system validation.
/// </summary>
public enum RequestStatus
{
    /// <summary>Request has been submitted and is awaiting review.</summary>
    Submitted = 0,

    /// <summary>Request is currently being reviewed by the assigned manager.</summary>
    UnderReview = 1,

    /// <summary>Request has been approved and is being actioned.</summary>
    Approved = 2,

    /// <summary>Request is actively being worked on.</summary>
    InProgress = 3,

    /// <summary>Request has been completed and closed.</summary>
    Resolved = 4,

    /// <summary>Request was rejected — reason captured in RejectionReason.</summary>
    Rejected = 5,

    /// <summary>Request was cancelled by the raising user before resolution.</summary>
    Cancelled = 6
}
