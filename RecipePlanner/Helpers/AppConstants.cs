namespace RecipePlanner.Helpers;

/// <summary>
/// Application-wide constants.
/// </summary>
public static class AppConstants
{
    // TheMealDB – free public API, no key required
    public const string MealDbBaseUrl = "https://www.themealdb.com/api/json/v1/1";

    // Preferences keys
    public const string PrefUserId    = "auth_uid";
    public const string PrefUserEmail = "auth_email";
    public const string PrefUserName  = "auth_name";

    // Meal types
    public static readonly string[] MealTypes =
        { "Breakfast", "Lunch", "Dinner", "Snack" };
}
