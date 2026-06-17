namespace GLMS_CORE_APP.Shared.Models.Enums;

/// <summary>
/// Represents the lifecycle status of a LegalAgreement.
/// Tracks whether a legal document is pending signature, active, or expired.
/// </summary>
public enum AgreementStatus
{
    /// <summary>Agreement has been issued but not yet signed by all parties.</summary>
    PendingSignature = 0,

    /// <summary>Agreement is fully signed and currently in force.</summary>
    Active = 1,

    /// <summary>Agreement is approaching its expiry date (within configurable threshold).</summary>
    ExpiringSoon = 2,

    /// <summary>Agreement has passed its expiry date.</summary>
    Expired = 3,

    /// <summary>Agreement has been voided and is no longer legally binding.</summary>
    Voided = 4
}
