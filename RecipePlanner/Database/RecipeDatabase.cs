using SQLite;
using RecipePlanner.Models;

namespace RecipePlanner.Database;

/// <summary>
/// Singleton SQLite database connection manager.
/// Applies the Singleton design pattern – one shared connection across the app.
/// </summary>
public class RecipeDatabase
{
    private SQLiteAsyncConnection? _database;

    private async Task<SQLiteAsyncConnection> GetDatabaseAsync()
    {
        if (_database is not null)
            return _database;

        var dbPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "RecipePlanner.db3");

        _database = new SQLiteAsyncConnection(dbPath,
            SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

        // Create tables if they don't exist (auto-migration)
        await _database.CreateTableAsync<Recipe>();
        await _database.CreateTableAsync<MealPlan>();
        await _database.CreateTableAsync<Favourite>();

        return _database;
    }

    // ── Recipe CRUD ─────────────────────────────────────────────────────────

    public async Task<List<Recipe>> GetRecipesAsync(string userId) =>
        await (await GetDatabaseAsync())
            .Table<Recipe>()
            .Where(r => r.UserId == userId)
            .ToListAsync();

    public async Task<Recipe?> GetRecipeAsync(int id) =>
        await (await GetDatabaseAsync())
            .Table<Recipe>()
            .Where(r => r.Id == id)
            .FirstOrDefaultAsync();

    public async Task<int> SaveRecipeAsync(Recipe recipe)
    {
        var db = await GetDatabaseAsync();
        return recipe.Id == 0
            ? await db.InsertAsync(recipe)
            : await db.UpdateAsync(recipe);
    }

    public async Task<int> DeleteRecipeAsync(Recipe recipe) =>
        await (await GetDatabaseAsync()).DeleteAsync(recipe);

    public async Task<List<Recipe>> SearchRecipesAsync(string userId, string query)
    {
        var db = await GetDatabaseAsync();
        var lower = query.ToLowerInvariant();
        return await db.Table<Recipe>()
            .Where(r => r.UserId == userId &&
                        (r.Title.ToLower().Contains(lower) ||
                         r.Category.ToLower().Contains(lower)))
            .ToListAsync();
    }

    // ── MealPlan CRUD ────────────────────────────────────────────────────────

    public async Task<List<MealPlan>> GetMealPlansAsync(string userId, DateTime weekStart)
    {
        var weekEnd = weekStart.AddDays(7);
        return await (await GetDatabaseAsync())
            .Table<MealPlan>()
            .Where(m => m.UserId == userId &&
                        m.PlannedDate >= weekStart &&
                        m.PlannedDate < weekEnd)
            .ToListAsync();
    }

    public async Task<List<MealPlan>> GetAllMealPlansAsync(string userId) =>
        await (await GetDatabaseAsync())
            .Table<MealPlan>()
            .Where(m => m.UserId == userId)
            .ToListAsync();

    public async Task<int> SaveMealPlanAsync(MealPlan plan)
    {
        var db = await GetDatabaseAsync();
        return plan.Id == 0
            ? await db.InsertAsync(plan)
            : await db.UpdateAsync(plan);
    }

    public async Task<int> DeleteMealPlanAsync(MealPlan plan) =>
        await (await GetDatabaseAsync()).DeleteAsync(plan);

    // ── Favourite CRUD ───────────────────────────────────────────────────────

    public async Task<List<Favourite>> GetFavouritesAsync(string userId) =>
        await (await GetDatabaseAsync())
            .Table<Favourite>()
            .Where(f => f.UserId == userId)
            .ToListAsync();

    public async Task<bool> IsFavouriteAsync(int recipeId, string userId)
    {
        var fav = await (await GetDatabaseAsync())
            .Table<Favourite>()
            .Where(f => f.RecipeId == recipeId && f.UserId == userId)
            .FirstOrDefaultAsync();
        return fav is not null;
    }

    public async Task<int> AddFavouriteAsync(Favourite favourite) =>
        await (await GetDatabaseAsync()).InsertAsync(favourite);

    public async Task<int> RemoveFavouriteAsync(int recipeId, string userId)
    {
        var db = await GetDatabaseAsync();
        var fav = await db.Table<Favourite>()
            .Where(f => f.RecipeId == recipeId && f.UserId == userId)
            .FirstOrDefaultAsync();
        return fav is null ? 0 : await db.DeleteAsync(fav);
    }
}
