using RecipePlanner.Models;
using RecipePlanner.ViewModels;

namespace RecipePlanner.Views;

public partial class FavouritesPage : ContentPage
{
    private readonly FavouritesViewModel _vm;

    public FavouritesPage(FavouritesViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadCommand.Execute(null);
    }

    private void OnFavouriteSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Favourite fav)
        {
            ((CollectionView)sender).SelectedItem = null;
            _vm.ViewRecipeCommand.Execute(fav);
        }
    }

    private void OnRemoveSwiped(object sender, EventArgs e)
    {
        if (sender is SwipeItem si && si.BindingContext is Favourite fav)
            _vm.RemoveFavouriteCommand.Execute(fav);
    }
}
