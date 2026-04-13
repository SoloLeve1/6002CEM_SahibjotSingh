using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner.Interfaces;
using RecipePlanner.Models;

namespace RecipePlanner.ViewModels;

[QueryProperty(nameof(Recipe), "Recipe")]
public partial class RecipeDetailViewModel : BaseViewModel
{
    private readonly ILocalRecipeService _localService;
    private readonly IFavouriteService   _favouriteService;
    private readonly IAuthService        _authService;
    private readonly IMealPlanService    _mealPlanService;
    private readonly IRecipeApiService   _apiService;

    public RecipeDetailViewModel(
        ILocalRecipeService localService,
        IFavouriteService favouriteService,
        IAuthService authService,
        IMealPlanService mealPlanService,
        IRecipeApiService apiService)
    {
        _localService     = localService;
        _favouriteService = favouriteService;
        _authService      = authService;
        _mealPlanService  = mealPlanService;
        _apiService       = apiService;
    }

    [ObservableProperty] private Recipe?  _recipe;
    [ObservableProperty] private bool     _isFavourite;
    [ObservableProperty] private string   _favouriteIcon   = "♡ Fav";
    [ObservableProperty] private bool     _isLoadingDetail = true;
    [ObservableProperty] private string   _instructionsText = string.Empty;

    // Simple observable list - populated on UI thread
    public ObservableCollection<string> Ingredients { get; } = new();

    partial void OnRecipeChanged(Recipe? value)
    {
        if (value is null) return;
        Title = value.Title;
        IsLoadingDetail = true;

        // Always fetch full details from the API for API recipes
        // because search & filter endpoints never include ingredients/instructions
        if (value.IsFromApi && !string.IsNullOrWhiteSpace(value.ApiId))
        {
            _ = LoadFullRecipeAsync(value.ApiId);
        }
        else
        {
            // Local recipe - populate directly on UI thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                SetIngredients(value);
                InstructionsText = value.Instructions;
                IsLoadingDetail  = false;
            });
        }

        _ = CheckFavouriteAsync();
    }

    private async Task LoadFullRecipeAsync(string apiId)
    {
        try
        {
            var full = await _apiService.GetRecipeByIdAsync(apiId);

            // MUST update UI on main thread
            MainThread.BeginInvokeOnMainThread(() =>
            {
                if (full is not null)
                {
                    _recipe = full;
                    OnPropertyChanged(nameof(Recipe));
                    Title            = full.Title;
                    InstructionsText = full.Instructions;
                    SetIngredients(full);
                }
                IsLoadingDetail = false;
            });
        }
        catch (Exception)
        {
            MainThread.BeginInvokeOnMainThread(() => IsLoadingDetail = false);
        }
    }

    private void SetIngredients(Recipe r)
    {
        Ingredients.Clear();
        foreach (var ing in r.IngredientList)
            if (!string.IsNullOrWhiteSpace(ing))
                Ingredients.Add(ing);
    }

    private async Task CheckFavouriteAsync()
    {
        if (Recipe is null) return;
        var uid = _authService.CurrentUser?.Uid ?? string.Empty;
        var isFav = await _favouriteService.IsFavouriteAsync(Recipe.Id, uid);
        MainThread.BeginInvokeOnMainThread(() =>
        {
            IsFavourite   = isFav;
            FavouriteIcon = isFav ? "❤️ Saved" : "♡ Fav";
        });
    }

    [RelayCommand]
    private async Task ToggleFavouriteAsync()
    {
        if (Recipe is null) return;
        var uid = _authService.CurrentUser?.Uid ?? string.Empty;
        if (Recipe.Id == 0) { Recipe.UserId = uid; await _localService.SaveRecipeAsync(Recipe); }
        if (IsFavourite)
            await _favouriteService.RemoveFavouriteAsync(Recipe.Id, uid);
        else
            await _favouriteService.AddFavouriteAsync(new Favourite
            {
                RecipeId = Recipe.Id, RecipeTitle = Recipe.Title,
                RecipeImageUrl = Recipe.ImageUrl, RecipeCategory = Recipe.Category, UserId = uid,
            });
        await CheckFavouriteAsync();
    }

    [RelayCommand]
    private async Task AddToMealPlanAsync()
    {
        if (Recipe is null) return;
        var uid = _authService.CurrentUser?.Uid ?? string.Empty;
        if (Recipe.Id == 0) { Recipe.UserId = uid; await _localService.SaveRecipeAsync(Recipe); }
        await _mealPlanService.SaveMealPlanAsync(new MealPlan
        {
            RecipeId = Recipe.Id, RecipeTitle = Recipe.Title,
            RecipeImageUrl = Recipe.ImageUrl, PlannedDate = DateTime.Today.AddDays(1),
            MealType = "Dinner", UserId = uid,
        });
        await Shell.Current.DisplayAlert("Added!", $"{Recipe.Title} added to tomorrow's dinner.", "OK");
    }

    [RelayCommand]
    private async Task SaveLocallyAsync()
    {
        if (Recipe is null) return;
        Recipe.UserId    = _authService.CurrentUser?.Uid ?? string.Empty;
        Recipe.IsFromApi = false;
        await _localService.SaveRecipeAsync(Recipe);
        await Shell.Current.DisplayAlert("Saved", "Recipe saved to My Recipes.", "OK");
    }
}
