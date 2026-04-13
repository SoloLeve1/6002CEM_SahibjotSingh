using Newtonsoft.Json;

namespace RecipePlanner.Models;

public class MealDbMeal
{
    [JsonProperty("idMeal")]        public string IdMeal        { get; set; } = string.Empty;
    [JsonProperty("strMeal")]       public string StrMeal       { get; set; } = string.Empty;
    [JsonProperty("strCategory")]   public string StrCategory   { get; set; } = string.Empty;
    [JsonProperty("strArea")]       public string StrArea       { get; set; } = string.Empty;
    [JsonProperty("strInstructions")] public string StrInstructions { get; set; } = string.Empty;
    [JsonProperty("strMealThumb")]  public string StrMealThumb  { get; set; } = string.Empty;

    // All 20 ingredient slots
    [JsonProperty("strIngredient1")]  public string? I1  { get; set; }
    [JsonProperty("strIngredient2")]  public string? I2  { get; set; }
    [JsonProperty("strIngredient3")]  public string? I3  { get; set; }
    [JsonProperty("strIngredient4")]  public string? I4  { get; set; }
    [JsonProperty("strIngredient5")]  public string? I5  { get; set; }
    [JsonProperty("strIngredient6")]  public string? I6  { get; set; }
    [JsonProperty("strIngredient7")]  public string? I7  { get; set; }
    [JsonProperty("strIngredient8")]  public string? I8  { get; set; }
    [JsonProperty("strIngredient9")]  public string? I9  { get; set; }
    [JsonProperty("strIngredient10")] public string? I10 { get; set; }
    [JsonProperty("strIngredient11")] public string? I11 { get; set; }
    [JsonProperty("strIngredient12")] public string? I12 { get; set; }
    [JsonProperty("strIngredient13")] public string? I13 { get; set; }
    [JsonProperty("strIngredient14")] public string? I14 { get; set; }
    [JsonProperty("strIngredient15")] public string? I15 { get; set; }
    [JsonProperty("strIngredient16")] public string? I16 { get; set; }
    [JsonProperty("strIngredient17")] public string? I17 { get; set; }
    [JsonProperty("strIngredient18")] public string? I18 { get; set; }
    [JsonProperty("strIngredient19")] public string? I19 { get; set; }
    [JsonProperty("strIngredient20")] public string? I20 { get; set; }

    // All 20 measure slots
    [JsonProperty("strMeasure1")]  public string? M1  { get; set; }
    [JsonProperty("strMeasure2")]  public string? M2  { get; set; }
    [JsonProperty("strMeasure3")]  public string? M3  { get; set; }
    [JsonProperty("strMeasure4")]  public string? M4  { get; set; }
    [JsonProperty("strMeasure5")]  public string? M5  { get; set; }
    [JsonProperty("strMeasure6")]  public string? M6  { get; set; }
    [JsonProperty("strMeasure7")]  public string? M7  { get; set; }
    [JsonProperty("strMeasure8")]  public string? M8  { get; set; }
    [JsonProperty("strMeasure9")]  public string? M9  { get; set; }
    [JsonProperty("strMeasure10")] public string? M10 { get; set; }
    [JsonProperty("strMeasure11")] public string? M11 { get; set; }
    [JsonProperty("strMeasure12")] public string? M12 { get; set; }
    [JsonProperty("strMeasure13")] public string? M13 { get; set; }
    [JsonProperty("strMeasure14")] public string? M14 { get; set; }
    [JsonProperty("strMeasure15")] public string? M15 { get; set; }
    [JsonProperty("strMeasure16")] public string? M16 { get; set; }
    [JsonProperty("strMeasure17")] public string? M17 { get; set; }
    [JsonProperty("strMeasure18")] public string? M18 { get; set; }
    [JsonProperty("strMeasure19")] public string? M19 { get; set; }
    [JsonProperty("strMeasure20")] public string? M20 { get; set; }

    public Recipe ToRecipe()
    {
        var pairs = new[]
        {
            (M1,  I1),  (M2,  I2),  (M3,  I3),  (M4,  I4),  (M5,  I5),
            (M6,  I6),  (M7,  I7),  (M8,  I8),  (M9,  I9),  (M10, I10),
            (M11, I11), (M12, I12), (M13, I13), (M14, I14), (M15, I15),
            (M16, I16), (M17, I17), (M18, I18), (M19, I19), (M20, I20),
        };

        var ingredients = pairs
            .Where(p => !string.IsNullOrWhiteSpace(p.Item2))
            .Select(p => $"{p.Item1?.Trim()} {p.Item2!.Trim()}".Trim())
            .Where(s => !string.IsNullOrWhiteSpace(s))
            .ToList();

        return new Recipe
        {
            Title        = StrMeal,
            Category     = StrCategory,
            Instructions = StrInstructions,
            ImageUrl     = StrMealThumb,
            Ingredients  = string.Join("|", ingredients),
            IsFromApi    = true,
            ApiId        = IdMeal,
            Description  = $"{StrArea} cuisine – {StrCategory}",
        };
    }
}

public class MealDbSearchResponse
{
    [JsonProperty("meals")]
    public List<MealDbMeal>? Meals { get; set; }
}
