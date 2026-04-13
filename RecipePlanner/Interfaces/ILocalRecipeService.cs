using RecipePlanner.Models;

namespace RecipePlanner.Interfaces;

/// <summary>
/// Contract for local SQLite recipe CRUD operations.
/// </summary>
public interface ILocalRecipeService
{
    Task<List<Recipe>> GetAllRecipesAsync(string userId);
    Task<Recipe?> GetRecipeByIdAsync(int id);
    Task<int> SaveRecipeAsync(Recipe recipe);
    Task<int> DeleteRecipeAsync(Recipe recipe);
    Task<List<Recipe>> SearchLocalRecipesAsync(string userId, string query);
}
