using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner.Interfaces;
using RecipePlanner.Models;
using RecipePlanner.Views;

namespace RecipePlanner.ViewModels;

[QueryProperty(nameof(QueryText),      "query")]
[QueryProperty(nameof(CategoryFilter), "category")]
public partial class SearchViewModel : BaseViewModel
{
    private readonly IRecipeApiService _apiService;

    public SearchViewModel(IRecipeApiService apiService)
    {
        _apiService = apiService;
        Title = "Search Recipes";
    }

    [ObservableProperty] private string _queryText      = string.Empty;
    [ObservableProperty] private string _categoryFilter = string.Empty;
    [ObservableProperty] private bool   _noResults;

    public ObservableCollection<Recipe> Results { get; } = new();

    partial void OnQueryTextChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value)) _ = DoSearchAsync(value, null);
    }

    partial void OnCategoryFilterChanged(string value)
    {
        if (!string.IsNullOrWhiteSpace(value)) _ = DoSearchAsync(null, value);
    }

    [RelayCommand]
    private async Task SearchAsync()
    {
        if (!string.IsNullOrWhiteSpace(QueryText))
            await DoSearchAsync(QueryText, null);
    }

    [RelayCommand]
    private async Task SearchByCategoryAsync(string category) =>
        await DoSearchAsync(null, category);

    private async Task DoSearchAsync(string? query, string? category)
    {
        if (IsBusy) return;
        IsBusy = true;
        try
        {
            List<Recipe> recipes;
            if (!string.IsNullOrWhiteSpace(category))
            {
                Title   = category;
                recipes = await _apiService.GetRecipesByCategoryAsync(category);
            }
            else if (!string.IsNullOrWhiteSpace(query))
            {
                recipes = await _apiService.SearchRecipesAsync(query);
            }
            else return;

            MainThread.BeginInvokeOnMainThread(() =>
            {
                Results.Clear();
                foreach (var r in recipes) Results.Add(r);
                NoResults = Results.Count == 0;
            });
        }
        catch { }
        finally { IsBusy = false; }
    }

    [RelayCommand]
    public async Task SelectRecipeAsync(Recipe recipe) =>
        await Shell.Current.GoToAsync(nameof(RecipeDetailPage),
            new Dictionary<string, object> { ["Recipe"] = recipe });
}
