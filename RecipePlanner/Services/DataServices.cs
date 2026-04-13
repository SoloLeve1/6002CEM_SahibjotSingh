using RecipePlanner.Database;
using RecipePlanner.Interfaces;
using RecipePlanner.Models;

namespace RecipePlanner.Services;

/// <summary>Local SQLite recipe service – implements ILocalRecipeService.</summary>
public class LocalRecipeService : ILocalRecipeService
{
    private readonly RecipeDatabase _db;
    public LocalRecipeService(RecipeDatabase db) => _db = db;

    public Task<List<Recipe>>  GetAllRecipesAsync(string userId)          => _db.GetRecipesAsync(userId);
    public Task<Recipe?>       GetRecipeByIdAsync(int id)                 => _db.GetRecipeAsync(id);
    public Task<int>           SaveRecipeAsync(Recipe recipe)             => _db.SaveRecipeAsync(recipe);
    public Task<int>           DeleteRecipeAsync(Recipe recipe)           => _db.DeleteRecipeAsync(recipe);
    public Task<List<Recipe>>  SearchLocalRecipesAsync(string userId, string query) =>
        _db.SearchRecipesAsync(userId, query);
}

/// <summary>Meal plan service – implements IMealPlanService.</summary>
public class MealPlanService : IMealPlanService
{
    private readonly RecipeDatabase _db;
    public MealPlanService(RecipeDatabase db) => _db = db;

    public Task<List<MealPlan>> GetMealPlansAsync(string userId, DateTime weekStart) =>
        _db.GetMealPlansAsync(userId, weekStart);

    public Task<List<MealPlan>> GetAllMealPlansAsync(string userId) =>
        _db.GetAllMealPlansAsync(userId);

    public Task<int> SaveMealPlanAsync(MealPlan plan)   => _db.SaveMealPlanAsync(plan);
    public Task<int> DeleteMealPlanAsync(MealPlan plan) => _db.DeleteMealPlanAsync(plan);
}

/// <summary>Favourites service – implements IFavouriteService.</summary>
public class FavouriteService : IFavouriteService
{
    private readonly RecipeDatabase _db;
    public FavouriteService(RecipeDatabase db) => _db = db;

    public Task<List<Favourite>> GetFavouritesAsync(string userId) => _db.GetFavouritesAsync(userId);
    public Task<bool>  IsFavouriteAsync(int recipeId, string userId) => _db.IsFavouriteAsync(recipeId, userId);
    public Task<int>   AddFavouriteAsync(Favourite favourite)        => _db.AddFavouriteAsync(favourite);
    public Task<int>   RemoveFavouriteAsync(int recipeId, string userId) =>
        _db.RemoveFavouriteAsync(recipeId, userId);
}
