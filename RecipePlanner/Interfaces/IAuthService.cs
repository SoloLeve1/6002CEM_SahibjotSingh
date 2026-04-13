using RecipePlanner.Models;

namespace RecipePlanner.Interfaces;

/// <summary>
/// Contract for Firebase authentication service.
/// Follows the Interface Segregation Principle (ISP).
/// </summary>
public interface IAuthService
{
    Task<(bool Success, string Message)> RegisterAsync(string email, string password, string displayName);
    Task<(bool Success, string Message)> LoginAsync(string email, string password);
    Task LogoutAsync();
    Task<bool> IsLoggedInAsync();
    UserProfile? CurrentUser { get; }
}
