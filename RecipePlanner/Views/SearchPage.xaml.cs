using RecipePlanner.Models;
using RecipePlanner.ViewModels;

namespace RecipePlanner.Views;

public partial class SearchPage : ContentPage
{
    private readonly SearchViewModel _vm;

    public SearchPage(SearchViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    private async void OnRecipeTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is Recipe recipe)
            await _vm.SelectRecipeCommand.ExecuteAsync(recipe);
    }
}
