using Newtonsoft.Json;
using RecipePlanner.Interfaces;
using RecipePlanner.Models;

namespace RecipePlanner.Services;

/// <summary>
/// Integrates with TheMealDB free public API (https://www.themealdb.com/api.php).
/// Cloud Integration #2 – Public Recipe API.
///
/// Endpoints used (4 working endpoints):
///   GET /api/json/v1/1/search.php?s={name}       – search by name
///   GET /api/json/v1/1/lookup.php?i={id}         – lookup by meal ID
///   GET /api/json/v1/1/filter.php?c={category}   – filter by category
///   GET /api/json/v1/1/categories.php            – list all categories
/// </summary>
public class MealDbApiService : IRecipeApiService
{
    private const string BaseUrl = "https://www.themealdb.com/api/json/v1/1";
    private readonly HttpClient _httpClient;

    public MealDbApiService()
    {
        _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
    }

    // Endpoint 1 – Search by name
    public async Task<List<Recipe>> SearchRecipesAsync(string query)
    {
        try
        {
            var url = $"{BaseUrl}/search.php?s={Uri.EscapeDataString(query)}";
            var json = await _httpClient.GetStringAsync(url);
            var response = JsonConvert.DeserializeObject<MealDbSearchResponse>(json);
            return response?.Meals?.Select(m => m.ToRecipe()).ToList() ?? new List<Recipe>();
        }
        catch
        {
            return new List<Recipe>();
        }
    }

    // Endpoint 2 – Lookup full detail by ID
    public async Task<Recipe?> GetRecipeByIdAsync(string apiId)
    {
        try
        {
            var url = $"{BaseUrl}/lookup.php?i={apiId}";
            var json = await _httpClient.GetStringAsync(url);
            var response = JsonConvert.DeserializeObject<MealDbSearchResponse>(json);
            return response?.Meals?.FirstOrDefault()?.ToRecipe();
        }
        catch
        {
            return null;
        }
    }

    // Endpoint 3 – Filter by category
    public async Task<List<Recipe>> GetRecipesByCategoryAsync(string category)
    {
        try
        {
            var url = $"{BaseUrl}/filter.php?c={Uri.EscapeDataString(category)}";
            var json = await _httpClient.GetStringAsync(url);
            var response = JsonConvert.DeserializeObject<MealDbSearchResponse>(json);
            return response?.Meals?.Select(m => m.ToRecipe()).ToList() ?? new List<Recipe>();
        }
        catch
        {
            return new List<Recipe>();
        }
    }

    // Endpoint 4 – List all categories
    public async Task<List<string>> GetCategoriesAsync()
    {
        try
        {
            var url = $"{BaseUrl}/categories.php";
            var json = await _httpClient.GetStringAsync(url);
            var response = JsonConvert.DeserializeObject<CategoryResponse>(json);
            return response?.Categories?.Select(c => c.StrCategory).ToList() ?? new List<string>();
        }
        catch
        {
            return new List<string>();
        }
    }

    // ── Category DTO ─────────────────────────────────────────────────────────
    private class CategoryResponse
    {
        [JsonProperty("categories")] public List<CategoryItem>? Categories { get; set; }
    }

    private class CategoryItem
    {
        [JsonProperty("strCategory")] public string StrCategory { get; set; } = string.Empty;
    }
}
