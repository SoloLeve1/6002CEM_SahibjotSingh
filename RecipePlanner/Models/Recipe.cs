using SQLite;

namespace RecipePlanner.Models;

/// <summary>
/// Represents a recipe stored locally in SQLite.
/// </summary>
[Table("Recipes")]
public class Recipe
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    [NotNull]
    public string Title { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public string Ingredients { get; set; } = string.Empty;   // pipe-separated list

    public string Instructions { get; set; } = string.Empty;

    public string Category { get; set; } = string.Empty;

    public string ImageUrl { get; set; } = string.Empty;

    public int PrepTimeMinutes { get; set; }

    public int CookTimeMinutes { get; set; }

    public int Servings { get; set; }

    public string UserId { get; set; } = string.Empty;        // owner (Firebase UID)

    public bool IsFromApi { get; set; }                        // true = fetched from MealDB

    public string ApiId { get; set; } = string.Empty;         // MealDB meal ID if applicable

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Helper – returns ingredients as a list
    [Ignore]
    public List<string> IngredientList =>
        string.IsNullOrWhiteSpace(Ingredients)
            ? new List<string>()
            : Ingredients.Split('|', StringSplitOptions.RemoveEmptyEntries).ToList();
}
