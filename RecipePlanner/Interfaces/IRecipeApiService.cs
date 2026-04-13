using RecipePlanner.Models;

namespace RecipePlanner.Interfaces;

/// <summary>
/// Contract for external recipe API (TheMealDB).
/// </summary>
public interface IRecipeApiService
{
    Task<List<Recipe>> SearchRecipesAsync(string query);
    Task<Recipe?> GetRecipeByIdAsync(string apiId);
    Task<List<Recipe>> GetRecipesByCategoryAsync(string category);
    Task<List<string>> GetCategoriesAsync();
}
