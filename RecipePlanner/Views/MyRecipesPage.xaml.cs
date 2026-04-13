using RecipePlanner.Models;
using RecipePlanner.ViewModels;

namespace RecipePlanner.Views;

public partial class MyRecipesPage : ContentPage
{
    private readonly MyRecipesViewModel _vm;

    public MyRecipesPage(MyRecipesViewModel vm)
    {
        InitializeComponent();
        BindingContext = _vm = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        _vm.LoadCommand.Execute(null);
    }

    private void OnRecipeSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is Recipe recipe)
        {
            ((CollectionView)sender).SelectedItem = null;
            _vm.ViewRecipeCommand.Execute(recipe);
        }
    }

    private void OnDeleteSwiped(object sender, EventArgs e)
    {
        if (sender is SwipeItem si && si.BindingContext is Recipe recipe)
            _vm.DeleteRecipeCommand.Execute(recipe);
    }

    private void OnEditSwiped(object sender, EventArgs e)
    {
        if (sender is SwipeItem si && si.BindingContext is Recipe recipe)
            _vm.EditRecipeCommand.Execute(recipe);
    }
}
