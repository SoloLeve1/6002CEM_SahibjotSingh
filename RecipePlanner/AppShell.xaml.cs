using RecipePlanner.Views;

namespace RecipePlanner;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        // nameof() guarantees the route name matches exactly what GoToAsync uses
        Routing.RegisterRoute(nameof(RecipeDetailPage), typeof(RecipeDetailPage));
        Routing.RegisterRoute(nameof(AddEditRecipePage), typeof(AddEditRecipePage));
    }
}
