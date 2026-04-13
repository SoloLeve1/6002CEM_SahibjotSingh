using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner.Interfaces;
using RecipePlanner.Models;
using RecipePlanner.Views;

namespace RecipePlanner.ViewModels;

public partial class HomeViewModel : BaseViewModel
{
    private readonly IRecipeApiService _apiService;
    private readonly IAuthService      _authService;

    public HomeViewModel(IRecipeApiService apiService, IAuthService authService)
    {
        _apiService  = apiService;
        _authService = authService;
        Title = "Home";
    }

    [ObservableProperty] private string _welcomeMessage = string.Empty;
    [ObservableProperty] private string _quickSearch    = string.Empty;

    public ObservableCollection<Recipe> FeaturedRecipes { get; } = new();
    public ObservableCollection<string> Categories      { get; } = new();

    [RelayCommand]
    private async Task LoadAsync()
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            WelcomeMessage = $"Hello, {_authService.CurrentUser?.DisplayName ?? "Chef"}! 👋";
            var cats     = await _apiService.GetCategoriesAsync();
            var featured = await _apiService.SearchRecipesAsync("chicken");
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Categories.Clear();
                foreach (var c in cats.Take(8)) Categories.Add(c);
                FeaturedRecipes.Clear();
                foreach (var r in featured.Take(6)) FeaturedRecipes.Add(r);
            });
        }
        catch { }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (string.IsNullOrWhiteSpace(QuickSearch)) return;
        var q = Uri.EscapeDataString(QuickSearch);
        QuickSearch = string.Empty;
        await Shell.Current.GoToAsync($"//SearchPage?query={q}");
    }

    [RelayCommand]
    private async Task SelectCategoryAsync(string category) =>
        await Shell.Current.GoToAsync($"//SearchPage?category={Uri.EscapeDataString(category)}");

    [RelayCommand]
    private async Task ViewRecipeAsync(Recipe recipe) =>
        await Shell.Current.GoToAsync(nameof(RecipeDetailPage),
            new Dictionary<string, object> { ["Recipe"] = recipe });
}
