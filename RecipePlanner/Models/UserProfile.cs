namespace RecipePlanner.Models;

/// <summary>
/// Lightweight user profile – populated from Firebase auth response.
/// Not persisted in SQLite (held in memory / Preferences).
/// </summary>
public class UserProfile
{
    public string Uid { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string IdToken { get; set; } = string.Empty;
    public DateTime TokenExpiry { get; set; }

    public bool IsTokenValid => DateTime.UtcNow < TokenExpiry;
}
