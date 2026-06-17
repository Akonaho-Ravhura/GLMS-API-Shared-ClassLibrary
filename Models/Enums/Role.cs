namespace GLMS_CORE_APP.Shared.Models.Enums;

/// <summary>
/// Defines the access roles available within the GLMS system.
/// Designed for extensibility — new roles can be added without schema changes.
/// </summary>
public enum Role
{
    /// <summary>Standard read-only access across the system.</summary>
    Viewer = 0,

    /// <summary>Can raise and manage service requests linked to active contracts.</summary>
    LogisticsManager = 1,

    /// <summary>Full system access including user management and configuration.</summary>
    Admin = 2
}
