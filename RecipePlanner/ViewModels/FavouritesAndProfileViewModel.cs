using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RecipePlanner.Interfaces;
using RecipePlanner.Models;
using RecipePlanner.Views;

namespace RecipePlanner.ViewModels;

// ═══════════════════════════════════════════════════════════════
// FavouritesViewModel
// ═══════════════════════════════════════════════════════════════
public partial class FavouritesViewModel : BaseViewModel
{
    private readonly IFavouriteService   _favouriteService;
    private readonly ILocalRecipeService _localService;
    private readonly IAuthService        _authService;

    public FavouritesViewModel(
        IFavouriteService favouriteService,
        ILocalRecipeService localService,
        IAuthService authService)
    {
        _favouriteService = favouriteService;
        _localService     = localService;
        _authService      = authService;
        Title = "Favourites";
    }

    public ObservableCollection<Favourite> Favourites { get; } = new();

    [RelayCommand]
    private async Task LoadAsync()
    {
        await ExecuteAsync(async () =>
        {
            var uid  = _authService.CurrentUser?.Uid ?? string.Empty;
            var favs = await _favouriteService.GetFavouritesAsync(uid);
            Favourites.Clear();
            foreach (var f in favs) Favourites.Add(f);
        });
    }

    [RelayCommand]
    private async Task RemoveFavouriteAsync(Favourite fav)
    {
        var uid = _authService.CurrentUser?.Uid ?? string.Empty;
        await _favouriteService.RemoveFavouriteAsync(fav.RecipeId, uid);
        Favourites.Remove(fav);
    }

    [RelayCommand]
    private async Task ViewRecipeAsync(Favourite fav)
    {
        var recipe = await _localService.GetRecipeByIdAsync(fav.RecipeId);
        if (recipe is not null)
            await Shell.Current.GoToAsync(
                nameof(RecipePlanner.Views.RecipeDetailPage),
                new Dictionary<string, object> { ["Recipe"] = recipe });
    }
}

// ═══════════════════════════════════════════════════════════════
// ProfileViewModel
// ═══════════════════════════════════════════════════════════════
public partial class ProfileViewModel : BaseViewModel
{
    private readonly IAuthService        _authService;
    private readonly ILocalRecipeService _localService;
    private readonly IFavouriteService   _favouriteService;
    private readonly IServiceProvider    _services;

    public ProfileViewModel(
        IAuthService authService,
        ILocalRecipeService localService,
        IFavouriteService favouriteService,
        IServiceProvider services)
    {
        _authService      = authService;
        _localService     = localService;
        _favouriteService = favouriteService;
        _services         = services;
        Title = "Profile";
    }

    [ObservableProperty] private string _displayName   = string.Empty;
    [ObservableProperty] private string _email         = string.Empty;
    [ObservableProperty] private int    _recipeCount;
    [ObservableProperty] private int    _favouriteCount;

    [RelayCommand]
    private async Task LoadAsync()
    {
        var user = _authService.CurrentUser;
        if (user is null) return;

        DisplayName    = user.DisplayName;
        Email          = user.Email;
        var recipes    = await _localService.GetAllRecipesAsync(user.Uid);
        var favs       = await _favouriteService.GetFavouritesAsync(user.Uid);
        RecipeCount    = recipes.Count;
        FavouriteCount = favs.Count;
    }

    [RelayCommand]
    private async Task LogoutAsync()
    {
        var confirm = await Shell.Current.DisplayAlert(
            "Logout", "Are you sure you want to log out?", "Yes", "No");
        if (!confirm) return;

        await _authService.LogoutAsync();
        var vm   = _services.GetRequiredService<LoginViewModel>();
        Application.Current!.Windows[0].Page = new NavigationPage(new LoginPage(vm));
    }
}
