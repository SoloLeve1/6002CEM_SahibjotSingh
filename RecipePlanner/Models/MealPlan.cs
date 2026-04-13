using SQLite;

namespace RecipePlanner.Models;

/// <summary>
/// Represents a meal plan entry linking a recipe to a day and meal time.
/// </summary>
[Table("MealPlans")]
public class MealPlan
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public int RecipeId { get; set; }

    public string RecipeTitle { get; set; } = string.Empty;

    public string RecipeImageUrl { get; set; } = string.Empty;

    public DateTime PlannedDate { get; set; }

    public string MealType { get; set; } = "Dinner";  // Breakfast / Lunch / Dinner / Snack

    public string UserId { get; set; } = string.Empty;

    // Display helper
    [Ignore]
    public string DayLabel => PlannedDate.ToString("ddd, dd MMM");
}
