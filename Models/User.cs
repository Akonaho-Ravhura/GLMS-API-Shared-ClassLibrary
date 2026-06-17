using GLMS_CORE_APP.Shared.Models.Enums;

namespace GLMS_CORE_APP.Shared.Models;

/// <summary>
/// Represents an internal GLMS system user.
/// Role-based access is controlled via the <see cref="Role"/> enum.
/// Authentication is handled externally (e.g. ASP.NET Core Identity / JWT).
/// </summary>
public class User
{
    /// <summary>Primary key — database-generated GUID.</summary>
    public Guid UserId { get; set; } = Guid.NewGuid();

    /// <summary>Full display name of the user.</summary>
    public required string FullName { get; set; }

    /// <summary>Unique email address used for login and system notifications.</summary>
    public required string Email { get; set; }

    /// <summary>
    /// Hashed password. Never store plain text.
    /// Use ASP.NET Core Identity's PasswordHasher or BCrypt.
    /// </summary>
    public required string PasswordHash { get; set; }

    /// <summary>The user's assigned system role.</summary>
    public Role Role { get; set; } = Role.Viewer;

    /// <summary>
    /// Soft-delete / deactivation flag.
    /// Inactive users cannot log in or raise service requests.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>UTC timestamp when the user account was created.</summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>UTC timestamp of the most recent profile update.</summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>UTC timestamp of the user's last successful login.</summary>
    public DateTime? LastLoginAt { get; set; }

    // ── Navigation properties ──────────────────────────────────────────────

    /// <summary>Service requests raised by this user.</summary>
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = [];
}
