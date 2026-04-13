using SQLite;

namespace RecipePlanner.Models;

/// <summary>
/// Represents a user's favourite recipe.
/// </summary>
[Table("Favourites")]
public class Favourite
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int RecipeId { get; set; }

    public string RecipeTitle { get; set; } = string.Empty;

    public string RecipeImageUrl { get; set; } = string.Empty;

    public string RecipeCategory { get; set; } = string.Empty;

    public string UserId { get; set; } = string.Empty;

    public DateTime SavedAt { get; set; } = DateTime.UtcNow;
}
