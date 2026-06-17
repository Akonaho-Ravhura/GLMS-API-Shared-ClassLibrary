namespace GLMS_CORE_APP.Shared.Models.Enums;

/// <summary>
/// Represents the lifecycle status of a Contract.
/// StatusTracker evaluates and transitions these automatically on a schedule.
/// </summary>
public enum ContractStatus
{
    /// <summary>Contract has been created but not yet activated.</summary>
    Draft = 0,

    /// <summary>Contract is within its start and end date and is fully operational.</summary>
    Active = 1,

    /// <summary>Contract is approaching its end date (within configurable threshold, e.g. 30 days).</summary>
    ExpiringSoon = 2,

    /// <summary>Contract has passed its end date.</summary>
    Expired = 3,

    /// <summary>Contract has been manually terminated before its end date.</summary>
    Terminated = 4,

    /// <summary>Contract is under review and temporarily suspended.</summary>
    Suspended = 5
}
