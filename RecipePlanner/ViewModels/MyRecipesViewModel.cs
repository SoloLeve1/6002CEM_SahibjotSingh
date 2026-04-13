using RecipePlanner.Views;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner.Interfaces;
using RecipePlanner.Models;

namespace RecipePlanner.ViewModels;

public partial class MyRecipesViewModel : BaseViewModel
{
    private readonly ILocalRecipeService _localService;
    private readonly IAuthService        _authService;

    public MyRecipesViewModel(ILocalRecipeService localService, IAuthService authService)
    {
        _localService = localService;
        _authService  = authService;
        Title = "My Recipes";
    }

    [ObservableProperty] private string _searchQuery = string.Empty;
    public ObservableCollection<Recipe> Recipes { get; } = new();

    [RelayCommand]
    private async Task LoadAsync()
    {
        await ExecuteAsync(async () =>
        {
            var uid     = _authService.CurrentUser?.Uid ?? string.Empty;
            var recipes = string.IsNullOrWhiteSpace(SearchQuery)
                ? await _localService.GetAllRecipesAsync(uid)
                : await _localService.SearchLocalRecipesAsync(uid, SearchQuery);
            Recipes.Clear();
            foreach (var r in recipes) Recipes.Add(r);
        });
    }

    [RelayCommand]
    private async Task AddRecipeAsync() =>
        await Shell.Current.GoToAsync(nameof(RecipePlanner.Views.AddEditRecipePage));

    [RelayCommand]
    private async Task EditRecipeAsync(Recipe recipe) =>
        await Shell.Current.GoToAsync(nameof(RecipePlanner.Views.AddEditRecipePage),
            new Dictionary<string, object> { ["Recipe"] = recipe });

    [RelayCommand]
    private async Task DeleteRecipeAsync(Recipe recipe)
    {
        var confirm = await Shell.Current.DisplayAlert("Delete", $"Delete '{recipe.Title}'?", "Yes", "No");
        if (!confirm) return;
        await _localService.DeleteRecipeAsync(recipe);
        Recipes.Remove(recipe);
    }

    [RelayCommand]
    private async Task ViewRecipeAsync(Recipe recipe) =>
        await Shell.Current.GoToAsync(nameof(RecipePlanner.Views.RecipeDetailPage),
            new Dictionary<string, object> { ["Recipe"] = recipe });
}
