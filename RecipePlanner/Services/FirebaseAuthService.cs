using RecipePlanner.Interfaces;
using RecipePlanner.Models;
using SQLite;

namespace RecipePlanner.Services;

/// <summary>
/// Local authentication service – stores users in SQLite.
/// No external API or account required. Passwords are hashed with SHA-256.
/// Simulates what would be Firebase Auth in a production app.
/// </summary>
public class FirebaseAuthService : IAuthService
{
    private SQLiteAsyncConnection? _db;
    public UserProfile? CurrentUser { get; private set; }

    private async Task<SQLiteAsyncConnection> GetDb()
    {
        if (_db is not null) return _db;
        var path = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RecipePlanner_auth.db3");
        _db = new SQLiteAsyncConnection(path,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);
        await _db.CreateTableAsync<LocalUser>();
        return _db;
    }

    public async Task<(bool Success, string Message)> RegisterAsync(
        string email, string password, string displayName)
    {
        try
        {
            var db = await GetDb();
            var existing = await db.Table<LocalUser>()
                .Where(u => u.Email == email.ToLower()).FirstOrDefaultAsync();
            if (existing is not null)
                return (false, "An account with this email already exists.");

            var user = new LocalUser
            {
                Id           = Guid.NewGuid().ToString(),
                Email        = email.ToLower().Trim(),
                DisplayName  = displayName.Trim(),
                PasswordHash = HashPassword(password),
            };
            await db.InsertAsync(user);
            CurrentUser = ToProfile(user);
            PersistSession(CurrentUser);
            return (true, "Registration successful.");
        }
        catch (Exception ex)
        {
            return (false, $"Error: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> LoginAsync(string email, string password)
    {
        try
        {
            var db = await GetDb();
            var user = await db.Table<LocalUser>()
                .Where(u => u.Email == email.ToLower().Trim()).FirstOrDefaultAsync();

            if (user is null || user.PasswordHash != HashPassword(password))
                return (false, "Incorrect email or password.");

            CurrentUser = ToProfile(user);
            PersistSession(CurrentUser);
            return (true, "Login successful.");
        }
        catch (Exception ex)
        {
            return (false, $"Error: {ex.Message}");
        }
    }

    public Task LogoutAsync()
    {
        CurrentUser = null;
        Preferences.Remove("auth_uid");
        Preferences.Remove("auth_email");
        Preferences.Remove("auth_name");
        return Task.CompletedTask;
    }

    public async Task<bool> IsLoggedInAsync()
    {
        var uid = Preferences.Get("auth_uid", string.Empty);
        if (string.IsNullOrEmpty(uid)) return false;
        var db = await GetDb();
        var user = await db.Table<LocalUser>().Where(u => u.Id == uid).FirstOrDefaultAsync();
        if (user is null) return false;
        CurrentUser = ToProfile(user);
        return true;
    }

    private static string HashPassword(string password)
    {
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = System.Text.Encoding.UTF8.GetBytes(password + "RecipePlannerSalt2025");
        return Convert.ToHexString(sha.ComputeHash(bytes));
    }

    private static UserProfile ToProfile(LocalUser u) => new()
    {
        Uid         = u.Id,
        Email       = u.Email,
        DisplayName = u.DisplayName,
        IdToken     = u.Id,
        TokenExpiry = DateTime.UtcNow.AddDays(30),
    };

    private static void PersistSession(UserProfile p)
    {
        Preferences.Set("auth_uid",   p.Uid);
        Preferences.Set("auth_email", p.Email);
        Preferences.Set("auth_name",  p.DisplayName);
    }

    [Table("Users")]
    private class LocalUser
    {
        [PrimaryKey] public string Id           { get; set; } = string.Empty;
        [Unique]     public string Email        { get; set; } = string.Empty;
        public string DisplayName  { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
    }
}
