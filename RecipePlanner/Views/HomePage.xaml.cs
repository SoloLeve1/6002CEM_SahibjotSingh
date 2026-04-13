using RecipePlanner.Models;
using RecipePlanner.ViewModels;

namespace RecipePlanner.Views;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _vm;

    public HomePage(HomeViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadCommand.Execute(null);
    }

    private async void OnRecipeTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is Recipe recipe)
            await _vm.ViewRecipeCommand.ExecuteAsync(recipe);
    }

    private async void OnCategoryTapped(object sender, TappedEventArgs e)
    {
        if (sender is BindableObject bo && bo.BindingContext is string cat)
            await _vm.SelectCategoryCommand.ExecuteAsync(cat);
    }
}
