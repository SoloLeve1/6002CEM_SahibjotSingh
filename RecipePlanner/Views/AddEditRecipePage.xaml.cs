using RecipePlanner.ViewModels;

namespace RecipePlanner.Views;

public partial class AddEditRecipePage : ContentPage
{
    public AddEditRecipePage(AddEditRecipeViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
