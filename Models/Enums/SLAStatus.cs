namespace GLMS_CORE_APP.Shared.Models.Enums;

/// <summary>
/// Represents the lifecycle status of a Service Level Agreement.
/// Automatically evaluated by the StatusTracker background service.
/// </summary>
public enum SLAStatus
{
    /// <summary>SLA is defined but monitoring has not yet started.</summary>
    Pending = 0,

    /// <summary>SLA is active and currently being monitored.</summary>
    Active = 1,

    /// <summary>SLA review date is approaching (within configurable threshold).</summary>
    DueForReview = 2,

    /// <summary>SLA target has been breached — alert has been or will be issued.</summary>
    Breached = 3,

    /// <summary>SLA has been resolved following a breach.</summary>
    Resolved = 4,

    /// <summary>SLA is no longer applicable (e.g. parent contract expired or terminated).</summary>
    Inactive = 5
}
