using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner.Interfaces;
using RecipePlanner.Models;

namespace RecipePlanner.ViewModels;

[QueryProperty(nameof(RecipeToEdit), "Recipe")]
public partial class AddEditRecipeViewModel : BaseViewModel
{
    private readonly ILocalRecipeService _localService;
    private readonly IAuthService        _authService;

    public AddEditRecipeViewModel(ILocalRecipeService localService, IAuthService authService)
    {
        _localService = localService;
        _authService  = authService;
        Title = "Add Recipe";
    }

    // ── Bound fields ─────────────────────────────────────────────────────────
    [ObservableProperty] private string _recipeTitle       = string.Empty;
    [ObservableProperty] private string _description       = string.Empty;
    [ObservableProperty] private string _ingredients       = string.Empty;
    [ObservableProperty] private string _instructions      = string.Empty;
    [ObservableProperty] private string _category          = string.Empty;
    [ObservableProperty] private string _imageUrl          = string.Empty;
    [ObservableProperty] private int    _prepTime;
    [ObservableProperty] private int    _cookTime;
    [ObservableProperty] private int    _servings = 2;
    [ObservableProperty] private bool   _isEditing;

    private Recipe? _editingRecipe;

    // QueryProperty – populates when navigating with an existing recipe
    public Recipe? RecipeToEdit
    {
        get => _editingRecipe;
        set
        {
            _editingRecipe = value;
            if (value is not null)
                PopulateFields(value);
        }
    }

    private void PopulateFields(Recipe r)
    {
        Title        = "Edit Recipe";
        IsEditing    = true;
        RecipeTitle  = r.Title;
        Description  = r.Description;
        // Show ingredients newline-separated for easy editing
        Ingredients  = string.Join("\n", r.IngredientList);
        Instructions = r.Instructions;
        Category     = r.Category;
        ImageUrl     = r.ImageUrl;
        PrepTime     = r.PrepTimeMinutes;
        CookTime     = r.CookTimeMinutes;
        Servings     = r.Servings;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(RecipeTitle))
        {
            ShowError("Recipe title is required.");
            return;
        }

        await ExecuteAsync(async () =>
        {
            var uid    = _authService.CurrentUser?.Uid ?? string.Empty;
            var recipe = _editingRecipe ?? new Recipe { UserId = uid };

            recipe.Title          = RecipeTitle;
            recipe.Description    = Description;
            // Store pipe-separated
            recipe.Ingredients    = string.Join("|",
                Ingredients.Split('\n', StringSplitOptions.RemoveEmptyEntries));
            recipe.Instructions   = Instructions;
            recipe.Category       = Category;
            recipe.ImageUrl       = ImageUrl;
            recipe.PrepTimeMinutes = PrepTime;
            recipe.CookTimeMinutes = CookTime;
            recipe.Servings       = Servings;

            await _localService.SaveRecipeAsync(recipe);
            await Shell.Current.GoToAsync("..");
        });
    }

    [RelayCommand]
    private async Task CancelAsync() =>
        await Shell.Current.GoToAsync("..");
}
